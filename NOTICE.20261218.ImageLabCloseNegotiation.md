# CrystalImageLab responsive operations

This app now requires the coordinated CrystalCatalystLibrary native and
managed close-negotiation changes. For review, pair this operations branch
with CrystalCatalystLibrary `feature/panel-close-negotiation`; after approved
merges, refresh the intended main branches. Rebuild native CrystalCatalyst
(and its native dependencies if needed), then managed CrystalCatalyst and
NewLib in dependency order. See the
[CrystalImageLab README](DotNet/Apps/CrystalImageLab/README.md) for the exact
smoke and build procedure. Do not use an old native CrystalCatalyst binary
with the updated managed window host.
