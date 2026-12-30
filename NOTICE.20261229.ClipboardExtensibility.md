# Consumer-owned clipboard formats

CrystalImageLab now defines its own palette and operation-preset MIME
descriptors. Existing JSON schemas and clipboard identifiers are unchanged.
Synchronize and rebuild the accompanying CrystalCatalystLibrary native and
managed branch before rebuilding NewLib. JWCEssentials requires no change.

Smoke palette and preset exchange through typed, generic and plain JSON,
including between Windows and Wayland. The native transport no longer needs
knowledge of these application-specific names.
