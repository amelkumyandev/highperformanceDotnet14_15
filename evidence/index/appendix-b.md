# Appendix B evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../READ-ARTIFACTS.md)

## SQL Diagnostic Table B-1

OrderLines operators and I/O in the Chapter 18 replay.

Read estimates, actual rows and executions at the OrderLines operator. Sum the regular logical reads for the total. [Exhibit or displayed values](../tables/diagnostic-b-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/27026478179f2ef39c25d90ac39ca9b23f5189b4/READ-ARTIFACTS.md)

Archived inputs

- [EntityGraph.sqlplan](../artifacts/18/EntityGraph.sqlplan)
- [EntityGraph.io.txt](../artifacts/18/EntityGraph.io.txt)
- [ProjectedTotals.sqlplan](../artifacts/18/ProjectedTotals.sqlplan)
- [ProjectedTotals.io.txt](../artifacts/18/ProjectedTotals.io.txt)
- [EntityGraph.sqlplan](../artifacts/b/EntityGraph.sqlplan)
- [ProjectedTotals.sqlplan](../artifacts/b/ProjectedTotals.sqlplan)
- [EntityGraph.io.txt](../artifacts/b/EntityGraph.io.txt)
- [ProjectedTotals.io.txt](../artifacts/b/ProjectedTotals.io.txt)

## Figure B-1

Suspension intervals from capture 09306018e8ab.

Graph positions and widths use the archived suspension start and end timestamps. [Exhibit or displayed values](../artifacts/figures/figure-b-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/27026478179f2ef39c25d90ac39ca9b23f5189b4/READ-ARTIFACTS.md)

Archived inputs

- [timeline.csv](../artifacts/b/timeline.csv)
- [gc-read.txt](../artifacts/b/gc-read.txt)

Capture SHA-256

- `ceiling64.nettrace` `09306018e8ab099cb40a1c65fe519f311f594c994a648c03d4be28f2f7cb2bad`

## Figure B-2

SOS statistics and root path from heap a395e58c2400.

SOS shows the filtered shallow-size sum and root of one body array. [Exhibit or displayed values](../artifacts/figures/figure-b-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/27026478179f2ef39c25d90ac39ca9b23f5189b4/READ-ARTIFACTS.md)

Archived inputs

- [heap-stat.txt](../artifacts/b/heap-stat.txt)
- [heap-root.txt](../artifacts/b/heap-root.txt)
- [heap-array.txt](../artifacts/b/heap-array.txt)

Capture SHA-256

- `sample.dmp` `a395e58c2400a3f136897a35500f7a2bf633701c3f4d56dd59c7038b7cb93833`

## Figure B-3

Sampled BuildIndex stacks from request capture d5a75a6f55a1.

Stack paths are grouped under BuildIndex across threads and weighted by sampled thread time. [Exhibit or displayed values](../artifacts/figures/figure-b-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/27026478179f2ef39c25d90ac39ca9b23f5189b4/READ-ARTIFACTS.md)

Archived inputs

- [facts.json](../artifacts/b/facts.json)
- [request-inclusive.txt](../artifacts/b/request-inclusive.txt)

Capture SHA-256

- `request.nettrace` `d5a75a6f55a15465d032a65571477e4e05d2b9311717354e0f4b5bab92d8bbbb`
- `request.speedscope.json` `233adcd18a34a96a1387d033e7edc4f13c12da680c223c2a6b24d7b57f83a1b7`

## Figure B-4

Client-span duration buckets from capture d5a75a6f55a1.

Bucket counts use the eight verified client spans only. [Exhibit or displayed values](../artifacts/figures/figure-b-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/27026478179f2ef39c25d90ac39ca9b23f5189b4/READ-ARTIFACTS.md)

Archived inputs

- [span-triplets.json](../artifacts/b/span-triplets.json)
- [facts.json](../artifacts/b/facts.json)

Capture SHA-256

- `request.nettrace` `d5a75a6f55a15465d032a65571477e4e05d2b9311717354e0f4b5bab92d8bbbb`
