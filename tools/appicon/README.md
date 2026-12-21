# tools/appicon: the launcher icons

Cuts the owner's app icon picture (`source/app-icon.png`, spec 005 pictures.md C3) into the launcher icons of both builds.
Dev-only; it never ships.

The pictures (the owner's of 2026-12-21: «две иконки launch icon. одна дефолтная, одна на 14 февраля. поставь дефолтную
сейчас. вторую сохрани в коде тоже»), both 1254 × 1254, full-bleed, the owner's to use (the owner's statement of 2026-10-06
for the pictures they send):

- `source/app-icon.png`, the default: Sprig and Bloom cheek to cheek on yellow;
- `source/app-icon-valentine.png`, for 14 February: a postman hero with a heart letter on pink.

They replaced Sprig as an angel (2026-12-16) and Bloom in a lotus with Sprig, Drop and Twig (2026-10-06), both in Git history.

```
dotnet run --project tools/appicon               # the default icon
dotnet run --project tools/appicon -- valentine  # the Valentine's icon, source/app-icon-<name>.png
```

Both cut into the same files below, so the icon shown is the one cut last: cut the Valentine's for the season's build and the
default again after it, and commit the outputs each time.

It writes:

- the Unity client's textures in `client/Assets/Bloomlings/Art/Brand/AppIcon/`, which `CiBuild.ApplyIcons` sets as the
  default icon and as Android's adaptive, round and legacy icons:
  - `app-icon.png` (1024, full-bleed);
  - `app-icon-adaptive-background.png` and `app-icon-adaptive-foreground.png` (432, the foreground transparent);
  - `app-icon-round.png` and `app-icon-legacy.png` (432);
- the playtest's mipmaps in `playtest/icon/` (linked by `playtest/Playtest.Shared.props`, so both APKs show it):
  - `ic_launcher.png`, `ic_launcher_round.png` and `ic_launcher_background.png` per density;
  - `mipmap-anydpi-v26/ic_launcher*.xml`, the adaptive icon.

How the picture is cut:

- **Full-bleed square.** A picture that fills its square (no white corner, today's) is taken whole; a rounded square on
  white is cut inside its rounded corners, 96 px of 1254 in from each side, so no white corner is left.
  The stores and the launchers mask it themselves; the 1024 file also serves the Play Store's 512 icon, downscaled at
  upload.
- **Adaptive background.** A full-bleed picture fills the masked 72 dp in the middle whole (2/3 of the 108 dp layer), so
  its edges (the halo, the wings) are cut no further than the launcher's mask cuts them; a picture cut from a rounded
  square sits at 0.71 of the layer, the 72 dp showing its middle 94%. A blurred, enlarged copy fills the rest of the layer, which only shows when the launcher moves it.
- **Round and legacy icons.** The full-bleed square in a circle, or in a rounded square (radius 22%), with a 4%
  transparent margin.

After replacing the source, run the tool and commit its outputs. Every texture under `client/Assets` needs its row in
`client/THIRD_PARTY_NOTICES.md` (the originality test).
