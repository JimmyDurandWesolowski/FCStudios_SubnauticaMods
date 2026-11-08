# FCStudios mods — Nautilus port (test build)

Unofficial port of the six FCStudios mods (Alterra Hub, Energy, Home, Life Support, Production,
Storage Solutions) from QModManager + SMLHelper 2.x to **BepInEx 5 + Nautilus**, for the current
Subnautica (built and checked against game build **83031**, Unity 2019.4.36f1).

It compiles against the real game and passed static checks (every game API and Harmony patch
target resolves), but **it has never been run in-game**. Expect bugs; the log is what matters.

## 1. Prerequisites (the `prerequisites/` folder has both)

1. **BepInEx 5.4.23.5** — Subnautica_Modding/BepInExPack 5.4.2305 from Thunderstore.
   Copy the *contents* of `prerequisites/BepInExPack/` into the game folder
   (next to `Subnautica.exe`).
2. **Nautilus 1.0.0-pre.56** — copy `prerequisites/Nautilus/` to `Subnautica/BepInEx/plugins/Nautilus/`.
3. **Linux / Steam Deck (Proton) only**: Steam → Subnautica → Properties → General → Launch Options:
   `WINEDLLOVERRIDES="winhttp=n,b" %command%`. Not needed on Windows.

Skip whatever is already installed. Remove any old `QMods/FCS_*` folders, QModManager and
SMLHelper: they don't work on the current game.

## 2. Install the mods

Copy the `BepInEx` folder from this package into the game folder and merge. You should end up with:

```
Subnautica/BepInEx/plugins/Nautilus/Nautilus.dll
Subnautica/BepInEx/plugins/FCS_AlterraHub/FCS_AlterraHub.dll  (+ Assets/)
Subnautica/BepInEx/plugins/FCS_EnergySolutions/...
Subnautica/BepInEx/plugins/FCS_HomeSolutions/...              (+ NAudio.dll)
Subnautica/BepInEx/plugins/FCS_LifeSupportSolutions/...
Subnautica/BepInEx/plugins/FCS_ProductionSolutions/...
Subnautica/BepInEx/plugins/FCS_StorageSolutions/...
```

To test step by step, start with only **FCS_AlterraHub** + **FCS_LifeSupportSolutions** (all the
others need Alterra Hub), then add the rest.

## 3. Test

**Use a new save first.** Old saves made with the 2022 QModManager versions may not map FCS items
correctly.

After each session, send back `Subnautica/BepInEx/LogOutput.log` (it's overwritten at every launch).

### Checklist (most important first)

1. **Loading** — game reaches the main menu; Options has a **Mods** tab with the FCS menus.
   In the log: each `FCS…` plugin is listed as loaded and no `Exception` lines mention `FCS_`.
2. **Build menu** — FCS items appear (correct icons, names, recipes) once unlocked.
3. **Alterra Hub** — find/repair the Alterra Hub station (drone port, doors, keypad, power cells),
   the **FCS PDA (F2)** opens and closes cleanly, store purchases, debit card, transport drone delivery,
   Ore Consumer pays out, encyclopedia entries show in the FCS PDA.
4. **Hand reticle texts** — hover text on FCS devices (doors, buttons, deep driller, ladders).
5. **Per mod**:
   - Life Support: oxygen tank, utility unit, energy pill vending machine, mini med bay.
   - Energy: AlterraGen (bio fuel: check its bioreactor value), solar cluster, telepower pylons,
     Jet Stream, wind surfer, **universal chargers (check the battery % labels)**.
   - Storage: DSS racks/servers/terminal; **hover tooltip on a DSS server** in the inventory.
   - Production: deep driller (hand text, solar), auto crafter (belt items, recursive toggle),
     **Matter Analyzer (scan a seed)**, **Hydroponic Harvester (plants grow and become harvestable)**.
   - Home: stove & microwave cooking, **curtain placed on a window**, Peeper Lounge Bar (audio,
     subtitles), Quantum Teleporter / power bank tooltip, mini fountain filter (pickup sound),
     trash recycler with batteries, LED lights, paint tool, smart TV.
6. **End credits** (only if you finish the game with the Alterra debt storyline): the debt voice line
   plays after the credits.

## Known limitations

- **Keybinds are not shown in the Mods menu** (this Nautilus version has no keybind widget). Defaults
  work (FCS PDA = F2, …); change them in the mod's config JSON in
  `BepInEx/plugins/<Mod>/Configurations/`.
- Settings from the old QMods configs are not migrated.
