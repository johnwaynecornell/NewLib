# CrystalImageLab Path Art and SVG geometry

Typeset is now Path Art, supporting Typography and SVG sources with a shared
artistic palette, independent treatment scales, graphical SVG specimens,
file import, collapsible markup editing and a Metal palette preset. See [the Path Art guide](DotNet/Apps/CrystalImageLab/PathArt.md).

NewLib_Crystal's [SVG geometry offering](DotNet/Libs/NewLib/NewLib_Crystal/SvgPathGeometry.md)
is geometry-only; no external resource resolution, new native dependencies
or manifest changes. Existing Typeset identifier and demonstrations remain.

After merging: synchronize NewLib, then run `newage_refresh.sh`,
`newage_build_managed.sh NewLib Debug` and `newage_test.sh managed NewLib Debug`.
Try the new Path Art inspector and `CrystalImageLab --path-art-specimen FreshPathArt 4`.
