# UmaViewer ↔ game — gap report (WITHDRAWN)

**Withdrawn 2026-11-20. Do not use the 2026-11-17 contents of this file.**

The re-verified inventory is in [`UMAVIEWER_UNPORTED.md`](UMAVIEWER_UNPORTED.md). Its §0
lists each claim this report made and what is actually true.

Why this report was withdrawn and not corrected: every section was computed from a
broken Nov 3 dump. That dump came from a hand-written decoder that found 87,618 of
350,474 methods, and only 0.45 % of its RVAs were correct. The verdicts also came
from `gapfinal.py`, which treats a missing class *name* as a missing port. The viewer
renames freely, so that method gives a floor at best. Its main conclusions were all wrong:

- **"`WashLightController` is not ported."** It is
  (`Assets/Scripts/umamusume/Gallop/Live/Lighting/WashLightController.cs`).
- **"The gacha dark-blue background is RE-blocked in `InitializeView` /
  `InitializeImageEffect`."** It is Unity's default camera colour `#314D79`: the game's
  background camera sets SolidColor and never assigns a colour. The viewer fixed it
  on 2026-11-20.
- **"~850 methods are portable now."** Almost all are already ported under other names.
- **"~2,300 methods need RE."** About 478 are in scope; the rest is race, home, UI
  and server code.
- **"59,118 production lines."** The measured figure is 125,929 in the working tree,
  of which git tracks 63,165.

Corrected dump and procedure: `D:\il2cppdumper\_rea\NOV3_MIGRATION_STATUS.md`.
