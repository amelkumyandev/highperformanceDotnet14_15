#!/bin/sh
set -eu
out=$1
p=/sys/kernel/tracing
mount -t tracefs tracefs "$p"
i="$p/instances/hpnet_ch18_vsock_$$"
mkdir "$i"
cleanup() {
    echo 0 > "$i/tracing_on"
    echo nop > "$i/current_tracer"
    rmdir "$i"
}
trap cleanup EXIT
echo 0 > "$i/tracing_on"
echo mono > "$i/trace_clock"
echo 12288 > "$i/buffer_size_kb"
printf '%s\n' hvs_stream_dequeue hvs_stream_enqueue > "$i/set_ftrace_filter"
echo function > "$i/current_tracer"
{
  uname -r
  cat "$i/trace_clock"
  cat "$i/current_tracer"
  p=$(pidof vm-switch)
  test -n "$p"
  echo "vm-switch namespace pid=$p"
  readlink /proc/"$p"/exe
  cat /proc/"$p"/fdinfo/7
} > "$out/guest-trace-config.txt"
echo 1 > "$i/tracing_on"
touch "$out/guest-ready"
limit=$(( $(date +%s) + 360 ))
while [ ! -f "$out/guest-stop" ] && [ "$(date +%s)" -lt "$limit" ]; do sleep 0.25; done
echo 0 > "$i/tracing_on"
{ head -12 "$i/trace"; grep 'vm-switch-' "$i/trace"; } > "$out/guest-trace.txt"
for stats in "$i"/per_cpu/cpu*/stats; do printf '%s\n' "$stats"; cat "$stats"; done > "$out/guest-trace-stats.txt"
touch "$out/guest-finished"

