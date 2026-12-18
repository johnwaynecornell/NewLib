# Experimental CrystalTabs

This control lives in CrystalImageLab until experience warrants moving it into
CrystalSkia. It is not an application-independent document manager.

## Contracts and realization

- `ICrystalTabItem` is a persistent, reference-unique identity. Its
  `HeaderLayout` and `HeaderLayoutChanged` are logical and available even when
  invisible. Its independent Acquire/Release pairs supply headers and content.
- Both pairs use the existing CrystalSkia `CrystalPresentation` descriptor
  (layout, optional drawing delegate, interaction target, invalidation source).
  No control base class or new descriptor hierarchy is required.
- `CrystalTabItem` implements the contract with delegates; `Borrow` is convenient
  for author-owned presentations or layout hosts. Borrowing does not transfer
  disposal responsibility. The author must not bind the same interactive
  presentation simultaneously elsewhere.
- `ICrystalTabSource` provides ordered items and collection notifications;
  `CrystalTabSource` provides Add/Insert/Remove/Move/Clear with reference identity.
- `CrystalTabs.Host` is the bindable CrystalLayoutHost. Bind it as a child of
  an existing host, then dispose the tab control when finished.

The header strip adapts logical tabs into CrystalList items, using
LinearCollectionLayout for variable extent, visibility reconciliation, clipping,
scrollbar, nested input and layout/invalidation withdrawal. The selected content
is bound separately to a CrystalLayoutHost; inactive content is neither acquired
nor asked for layout. Selection repaint does not reconstruct surviving headers.
Withdrawal cancels interaction and unbinds invalidation before release.
The item decides whether release disposes a presentation or caches it.
Source membership and underlying author resources are not owned by CrystalTabs.

Acquisition failure is reported through PresentationFailed. A failed content
acquisition leaves the target selected with an empty body; Select again retries.
Failed headers use an empty fallback and retry on subsequent realization.
Successful acquisitions have matching releases during normal withdrawal and
shutdown. Application callbacks should be nonthrowing (in particular release and
notification handlers); layout suggestion/drawing must be free of collection
mutations, following existing CrystalLayout conventions. Source and selection
notifications during reconciliation queue another pass; they must converge.
All interactions and mutations are on the UI thread.

## Selection and layout policy

The first item is selected automatically; an existing selection remains by
reference across moves, additions and removal of other items. Removing the
selected item selects its successor at the old position, or the previous item
when the removed item was last. Empty means no selection. Select(item) requires
membership; SelectRelative(delta) wraps. Re-selecting the same successfully
realized item does not release/reacquire it.

Top, bottom, left and right use a single scrollable strip, with a capped
cross-axis allocation (46 horizontal / 180 vertical, reduced for small
windows). The remaining rectangle is negotiated with the selected content alone.
Selection and resizing reveal the selected header when space permits. Manual
scrolling can temporarily hide it. Header layouts may use different extents;
the author supplies meaningful partial offers for constrained space.
No wrapping, compression policy or overflow menu is provided.

The list routes nested controls before its own selection behavior. A passive
header selects on ordinary list selection input. For interactive composite
headers, the author explicitly wires selection affordances, so a close button
can request closing without selecting the tab. CrystalTabs does not remove a
document in response to a close request. The application owns that policy.
The list provides its normal focused navigation behavior; the application
adds Ctrl+Tab / Ctrl+Shift+Tab for selection regardless of header visibility,
and Ctrl+W for closing the selected document. Switching content withdraws
its interaction state rather than transferring focus to an unrelated control.

HeaderStyle, ScrollBarStyle, DrawHeaderBackground and DrawHeaderOverlay use
existing CrystalList visual state (chosen, current/focus, hover), while
ContentBackground controls the separate body. Authors can acquire arbitrary
header compositions; CrystalImageLab uses a title button and independent close
button. Per-tab disabled selection is not implemented in this milestone.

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

## Migration considerations

The tab-to-list adapter, selection reconciliation and selected body host are
the experimental reusable pieces. Their contracts should mature through
application use before migrating into CrystalSkia. Existing CrystalPresentation,
CrystalList, CrystalLayoutHost and layout collection infrastructure were enough;
no changes to supporting libraries, generalized realization interfaces or new
theming framework were necessary. Future work can evaluate configurable strip
cross-axis negotiation, richer focus traversal, failed-presentation rendering,
and more elaborate header frames or close/dirty policies.
