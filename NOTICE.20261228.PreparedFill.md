# Prepared fill classification — December 28, 2026

NewLib_Crystal now offers `NewLib_Skia.PreparedFill` for conservative
scanline-assisted native Skia containment. CrystalImageLab Path Art uses it
for Silhouette, including typography and independently filled SVG elements.
Centerline bypasses it. No semantic parameter, manifest, native requirement
or dependency change.

After synchronizing NewLib main, run the customary managed rebuild
(`newage_refresh.sh`, then `newage_all_build_managed`) and
`newage_test.sh managed NewLib Debug`. No coordinated supporting repository
branch is required. See the [Path Art guide](DotNet/Apps/CrystalImageLab/PathArt.md)
and [PreparedFill contract](DotNet/Libs/NewLib/NewLib_Crystal/PreparedFill.md).
