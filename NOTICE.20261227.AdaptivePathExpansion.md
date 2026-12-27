# Adaptive PathAdapter expansion and Typeset geometric detail

NewLib preserves historical `PathAdapter.Expand(detail)` and adds
`Expand(detail, maxSegmentLength)`, where null removes the independent
chord-length constraint. CrystalImageLab now defaults to adaptive
expansion with an artist-controlled 0.8 source-pixel tolerance and
completed field diagnostics. Existing geometry layouts, manifests and
native dependencies are unchanged.

[Contract, benchmark and artwork](docs/PathAdapterDetail.md) ·
[Typeset guide](DotNet/Apps/CrystalImageLab/Typography.md)

After merging synchronize NewLib and run:
`newage_refresh.sh`, `newage_build_managed.sh NewLib Debug`, and
`newage_test.sh managed NewLib Debug`. Try the Typography detail field
and slider, then recolor to observe a cache hit.
