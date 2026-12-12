import csv
from collections import Counter, defaultdict, deque
from pathlib import Path
import json, math, sys

p = Path(sys.argv[1])
def table(name):
    with (p / name).open(encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))
def pct(values, q):
    data=sorted(values)
    return data[math.ceil(len(data)*q)-1]
def key(w):
    return tuple(str(w[k]) for k in ("Connections", "Workload", "Case", "Round"))
flagged={key(w):w for w in table("workflows.csv") if w["ControlStable"] == "False"}
controls=[]
driver_requests=[]
command_starts={}
gc_start=None
gc_pauses=[]
block=None
session=None
runtime=[]
counts=Counter()

with (p / "client.jsonl").open(encoding="utf-8") as f:
    for line in f:
        e=json.loads(line); d=e["payload"]
        if e["provider"] == "HPNet-Ch18-Control":
            if e["name"] == "Session":
                assert session is None
                session=d
            elif e["name"] == "Block":
                block=(*tuple(str(d[k]) for k in ("connections","workload","library","round")), d["phase"])
            elif e["name"] == "Request":
                assert session and block and d["completed"] >= d["started"]
                elapsed=int((d["completed"]-d["started"])*(10_000_000.0/session["frequency"]))/10
                controls.append(dict(block=block,index=d["index"], relativeMs=e["relativeMs"], utcTicks=e["utcTicks"],
                                     thread=e["thread"], clientUs=elapsed, startQpc=d["started"], stopQpc=d["completed"], markerQpc=e["qpc"]))
        else:
            counts[e["provider"],e["name"]]+=1
            if e["provider"] == "Microsoft.Data.SqlClient.EventSource":
                if e["name"] == "BeginExecute/Start" and d.get("commandText") == "SELECT 1" and session and session["connectionId"] in d["message"].casefold():
                    command_starts[d["objectId"]]=e
                if e["name"] == "EndExecute/Stop" and d.get("objectId") in command_starts:
                    driver_requests.append((command_starts.pop(d["objectId"]),e))
            else:
                runtime.append(e)
                if e["name"] == "GC/SuspendEEStart":
                    gc_start=e["qpc"]
                if e["name"] == "GC/RestartEEStop" and gc_start is not None:
                    gc_pauses.append((gc_start,e["qpc"]))
                    gc_start=None
rows=table("server.csv")
assert len(controls)==24*(len(table("calibration.csv"))+2*len(table("workflows.csv")))
assert len({int(r["SessionId"]) for r in rows})==1 and int(rows[0]["SessionId"])==session["sessionId"]
assert {r["ConnectionId"].casefold() for r in rows}=={session["connectionId"].casefold()}, (session,rows[:2])
pairs=[]; opening=None; waits=[]
for row in rows:
    if row["Event"].endswith("_starting"):
        assert not opening
        opening=row
        waits=[]
    elif row["Event"].endswith("_completed"):
        assert opening and opening["Event"].replace("_starting","_completed") == row["Event"]
        pairs.append((opening,row,waits)); opening=None
    elif opening:
        waits.append(row)
assert not opening and len(controls)==len(pairs)
assert len(driver_requests)==len(controls), (len(driver_requests),len(controls))
# Match the fixed-fixture encrypted request and response by sequence and acknowledgement.
if (p/"network.csv").exists():
    tcp_port=session["clientPort"]
    network=table("network.csv")
    requests=[r for r in network if int(r["SourcePort"])==tcp_port and int(r["DestinationPort"])==1433
              and int(r["PayloadBytes"])==101]
    responses=defaultdict(list)
    for r in network:
        if int(r["SourcePort"])==1433 and int(r["DestinationPort"])==tcp_port and int(r["PayloadBytes"])==68:
            responses[int(r["Ack"])].append(int(r["UnixNs"]))
    packet_pairs=[]
    for request in requests:
        sent=int(request["UnixNs"])
        ack=(int(request["Sequence"])+int(request["PayloadBytes"]))%(2**32)
        later=[r for r in responses[ack] if r>=sent]
        if later:
            packet_pairs.append((sent,later[0]))
    packet_pairs=sorted(set(packet_pairs))
    assert len(packet_pairs) == len(controls), (len(requests), len(packet_pairs), len(controls))
else:
    packet_pairs=[None]*len(controls)
grouped=defaultdict(list)
for index,(c,(begin,end,waits)) in enumerate(zip(controls,pairs),1):
    c["ordinal"]=index
    c["serverStart"]=begin["Utc"]
    c["serverEnd"]=end["Utc"]
    c["serverUs"]=int(end["Duration"])
    c["waits"]=waits
    driver_begin,driver_end=driver_requests[index-1]
    assert c["startQpc"] <= driver_begin["qpc"] <= driver_end["qpc"] <= c["stopQpc"] <= c["markerQpc"]
    c["driverUs"]=1_000_000*(driver_end["qpc"]-driver_begin["qpc"])/session["frequency"]
    c["gcOverlapUs"]=1_000_000*sum(max(0,min(c["stopQpc"],e)-max(c["startQpc"],s)) for s,e in gc_pauses)/session["frequency"]
    packet = packet_pairs[index-1]
    if packet:
        c["linuxUs"]=(packet[1]-packet[0])/1000
        c["tcpIngressNs"],c["tcpEgressNs"]=packet
    grouped[c["block"]].append(c)
window_rows={key(w):w for w in table("workflows.csv")}
for b, rs in grouped.items():
    assert [x["index"] for x in rs]==list(range(1,25)), b
    case=b[:4]
    if case in window_rows:
        w=window_rows[case]
        prefix="Control"+b[4]
        client=[r["clientUs"] for r in rs]
        server=[r["serverUs"] for r in rs]
        assert abs(pct(client,.5)-float(w[prefix+"MedianUs"]))<1e-6
        assert abs(pct(client,.95)-float(w[prefix+"P95Us"]))<1e-6
        if case not in flagged:
            continue
        print("DRIVER",pct([r["driverUs"] for r in rs],.5),"gc overlapped",sum(r["gcOverlapUs"]>0 for r in rs),
              "gc max overlap us",max(r["gcOverlapUs"] for r in rs))
        if "linuxUs" in rs[0]:
            linux=[r["linuxUs"] for r in rs]
            print("LINUX median,p95",pct(linux,.5),pct(linux,.95),
                  "client minus Linux median",pct([r["clientUs"]-r["linuxUs"] for r in rs],.5))
        print(b, "client median,p95",pct(client,.5),pct(client,.95),"server median,p95",pct(server,.5),pct(server,.95),
              "residual median",pct([r["clientUs"]-r["serverUs"] for r in rs],.5),
              "overlap candidates", [(r["ordinal"], round(r["relativeMs"],3), round(r["clientUs"],1), r["serverUs"]) for r in rs[:4]],
              "waits",Counter(j["WaitType"] for r in rs for j in r["waits"]))
if controls and "linuxUs" in controls[0]:
    seq = [r["tcpIngressNs"] for r in controls]
    assert seq==sorted(set(seq))
print("Matched",len(controls), "Session",session)
print("Client provider counts",counts)
(p/"joined.json").write_text(json.dumps(controls),encoding="utf-8")
(p/"runtime-events.json").write_text(json.dumps(runtime),encoding="utf-8")
