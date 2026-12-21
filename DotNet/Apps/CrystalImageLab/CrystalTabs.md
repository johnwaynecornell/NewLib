# CrystalTabs and image documents

CrystalImageLab consumes the promoted control from [CrystalSkia.net](https://github.com/johnwaynecornell/CrystalCatalystLibrary/blob/main/Project/CrystalCatalystLibrary.net/docs/CrystalTabs.md).
The application adds Ctrl+Tab / Ctrl+Shift+Tab selection and Ctrl+W close.

## Documents and persistence

ImageDocument owns its managed FEisel, source/export paths, dirty flag and
document-owned viewport state (fit-relative zoom and pan). Header and viewport
acquisitions borrow the document; no native image or pixel lease is retained
between draws. Export never clears dirty state because PNG is not a faithful
float checkpoint. Generated results are marked modified; closing a dirty tab asks for an
explicit Discard or Keep in the application footer. No document logic is added
to CrystalTabs. The panel negotiates whole-window shutdown and waits responsively for any processing. No zoom/pan gestures
are exposed yet.

ICrystalStatePersist was considered: placement and scroll offset are accessible,
but runtime reference identity is not a persistent identifier. Do not serialize
an index as a purported stable identity. A future consumer can supply persistent
IDs and restore selection after rebuilding the source; viewport and document
persistence belong to that consumer, not the tab control. No session/state file
is written now.
