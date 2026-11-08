# Porting notes — QModManager/SMLHelper → BepInEx/Nautilus, Subnautica 2.0+

Target: Subnautica build 83031 (Unity 2019.4.36f1), BepInEx 5.4.23.5, Nautilus 1.0.0-pre.56.
Source: the FCStudios 2022 sources (`#if SUBNAUTICA_STABLE` = old game, `#else` = experimental branch).

## How it was done

- **Build**: SDK-style projects, `net472`, game assemblies publicized at build time
  (BepInEx.AssemblyPublicizer). `DefineConstants = SUBNAUTICA;SUBNAUTICA_EXP`, so the experimental-branch
  code is compiled. Subnautica 2.0 unified its code base with Below Zero, so many `#elif BELOWZERO`
  branches are now the right code; those were switched to with
  `#if SUBNAUTICA_LEGACY … #else <BZ code>` (`SUBNAUTICA_LEGACY` is never defined).
- **Entry points**: each `QPatch` is a `BaseUnityPlugin` with `[BepInPlugin]` and
  `[BepInDependency]` on Nautilus (+ FCSAlterraHub for the five dependent mods). GUIDs reuse the old
  QMod IDs.
- **SMLHelper shim** (`FCS_AlterraHub/Compat/SmlCompat.cs`): re-implements the SMLHelper 2 asset classes
  the mods derive from (`ModPrefab`, `Spawnable`, `PdaItem`, `Buildable`, `Craftable`, `Equipable`) and
  `TechTypeHandler`, `ModServices`, `BioReactorHandler` on top of Nautilus `CustomPrefab`/`PrefabInfo`
  and handlers. TechType names (ClassIDs) are unchanged.
- **Game API shim** (`FCS_AlterraHub/Compat/GameApiCompat.cs`): old HandReticle text calls, async inventory
  pickup, `cookedCreatureList`, SMLHelper `AudioUtils.PlaySound`, `GameInput.GetBindingName`, legacy
  `Text` → TextMeshPro swap.
- **Mechanical renames** across all mods: Oculus.Newtonsoft.Json → Newtonsoft.Json, Atlas.Sprite →
  UnityEngine.Sprite, SMLHelper TechData → Nautilus RecipeData, `CraftData.X` → `TechData.X`,
  `Ocean.main.X` → `Ocean.X`, `Subtitles.main.Add` → `Subtitles.Add`, handler `.Main` removed.

## Verification

- All six mods compile with 0 errors.
- `tools/ApiCheck` (Mono.Cecil) resolves every type/member the DLLs use against the game, Nautilus and
  BepInEx assemblies, and every Harmony patch target (method, overload, parameter names,
  `___field` injections, `__result` type). Result: 0 missing, 0 Harmony problems
  (`comparison/port-api-check.md`).
- Assembly references only point to game assemblies, BepInEx, 0Harmony, Nautilus, FCS_AlterraHub and
  the bundled NAudio.
- **Not run in game.** Asset bundles are the 2022 originals (built with Unity 2019.2.8f1).

## Non-mechanical changes (check these first when testing)

| Area | Change | Risk |
|---|---|---|
| End credits (`AlterraHub/Patches/BuilderPatches.cs`) | 2.0 replaced the credits coroutine with a phase machine. Now a Postfix on `EndCreditsManager.Start` waits for the Easter phase, plays the debt voice line, extends that phase by 10.5 s. | Voice line timing / not played |
| FCS PDA (`FCSPDAController`, `PlayerPatch`) | `pda.screen` → `pda.ui.gameObject`; player PDA is `player.pda` (was `pdaSpawn`). | PDA open/close, cursor, input lock |
| Plants (`Model/FCSGrowingPlant.cs`) | Grown model is an `AssetReferenceGameObject`, spawned asynchronously via Addressables. | Hydroponic Harvester / grow beds |
| Matter Analyzer | Uses `growingPlant.plantTechType` (BZ path); `GetPickPrefab` removed. | Seed scanning result |
| Curtain placement (`HomeSolutions/Patches/Builder_Patches.cs`) | `Builder.CheckSpace` gained an obstacles list; the patch targets the new overload and clears obstacles when the curtain/window rule allows it. | Curtains on windows |
| Tooltips (HomeSolutions Quantum, StorageSolutions DSS) | `TooltipFactory.InventoryItem` is now `void` and fills a `TooltipData`; postfixes rewritten. | Missing tooltip text |
| UI text (Alterra Hub encyclopedia list, battery/power cell chargers) | Legacy `UnityEngine.UI.Text` replaced at runtime with `TextMeshProUGUI` where game code now needs TMP. | Font/size/alignment differences, or a NullReference if other code still uses the removed Text |
| `FCSToolTip` | Implements the new `ITooltip.GetTooltip(TooltipData)`. | Tooltip content |
| Pings (`WorldHelpers`) | Custom ping types via `EnumHandler.AddEntry<PingType>().WithIcon()`. | Beacon icons |
| Audio | Custom sounds registered on the VoiceOvers bus; `PlaySound` maps to Nautilus `AudioUtils.TryPlaySound`; pickup sound uses `FMODUWE.PlayOneShot(TechData.GetSoundPickup())`. | Volume / missing sounds |
| Peeper Lounge Bar | `WaitScreen.IsWaiting` replaces `WaitScreen.main`. | — |
| Asset paths (`AssetHelper`) | `BepInEx/plugins/<Mod>/Assets/<bundle>`. | Missing bundle → mod fails at load |
| Config (`Config.cs`) | Nautilus `ConfigFile` in `plugins/<Mod>/Configurations/`. Keybind options have no in-game UI; the PDA keybind change handler was removed. | Keybind changes need a restart |

## Known gaps

- Old QMods configuration files are not migrated.
- Saves from the 2022 versions are untested; TechType names are kept, so they may load.
- Debug-only code paths (`#if DEBUG`) were not ported; build in Release.
