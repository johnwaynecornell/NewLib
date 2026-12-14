# NewLib .NET reference offerings

Refresh NewAge scripts and rebuild JWCEssentials, CrystalCatalystLibrary
and NewLib in that order. Run `newage_csproj show GLInterop --recursive`
to inspect the complete dependency chain before editing your project.

NewLib includes Lightning.V1 by name and preserves its conventional
HintPath. For explicit file application, supply the Lightning.V1 manifest
directory with `--catalog`. See [the standalone examples](README.md#apply-explicit-files).
