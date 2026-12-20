# Maintenance — AngleSharp and Lightning nullable contracts

The BuildHTMLColors generator now uses AngleSharp 1.5.2 instead of the
vulnerable 1.2.0-beta.431 release (GHSA-pgww-w46g-26qg). The generator's
output on the checked-in HTML input is unchanged; no named-color data
migration is needed.

Lightning Batch now accurately describes its existing nullable payloads
and slice results. This changes nullable annotations, not its CLR signatures
or scheduling algorithms. Eisel allocation and a consuming result guard
were also clarified; no intentional image-processing algorithm change is
introduced. Consumers requiring a non-null slice result should validate it.

After updating an independent checkout in a configured NewAge shell with
current dependencies:

```bash
newage_build_managed.sh NewLib Debug
```

Use matching upstream JWCEssentials and CrystalCatalyst builds if you also
consume those libraries.

For a complete configured NewAge workspace, check that participating
repositories are on the intended branches, then run:

```bash
newage_refresh.sh &&
newage_all_build_coordinated.sh Debug
```

Substitute Release or Both for the lanes you consume. Keep staged artifacts
consistent with the checked-out revisions. The maintainer verified the
maintenance branches on Windows and Linux under Wayland.
