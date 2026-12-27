# PathAdapter resolution and spatial normalization

NewLib now offers independently owned output-space geometry through
`PathAdapter.Resolve()`, `PathAdapter.Join(...)`, and `PathAdapter.Split(extent)`.
The existing primitive block and legacy directed distance and circle semantics
are retained. Finite splitting requires expanded geometry; null keeps all
geometry together. CrystalImageLab Typeset uses finite influence regions
to avoid unnecessary empty distance-field computation.

[Contracts, examples and diagnostic](docs/PathAdapterSpatial.md) ·
[Typography and benchmarks](DotNet/Apps/CrystalImageLab/Typography.md)

No supporting repository, manifest or native dependency changes are needed.
After this change is merged, synchronize NewLib and run its managed build:
`newage_refresh.sh`, `newage_build_managed.sh NewLib Debug`, and
`newage_test.sh managed NewLib Debug`.
