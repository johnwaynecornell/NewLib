# Semantic JSON and artistic interchange — December 29, 2026

CrystalImageLab now supports portable palette documents, graphical palette
selection, and complete operation presets through file and clipboard actions.
NewLib offers a standalone PaletteJson codec and a nested palette converter.
See [Semantic JSON](DotNet/Apps/CrystalImageLab/SemanticJson.md).

Coordinated branches: JWCEssentials, CrystalCatalystLibrary, NewLib,
`feature/semantic-json-persistence`. After approved merges, synchronize using
`newage_refresh.sh`; rebuild JWCEssentials managed, CrystalCatalystLibrary
native and managed (Windows native format table changed), then NewLib managed.
The existing repository-wide managed build workflow remains sufficient for
managed references, but does not replace the required Windows native rebuild.
Run the registered managed tests. No manifest or additional native dependency.
