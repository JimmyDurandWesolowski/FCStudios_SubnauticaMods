# FCS_ProductionSolutions: decompiled vs GitHub source

- Source files compiled (per csproj): 104; decompiled files: 117
- Types: source 118, decompiled 118
- Members: source 1940, decompiled 1940

## Summary

| Check | Count |
|---|---|
| Types only in source | 0 |
| Types only in binary | 0 |
| Members only in source (shared types) | 0 |
| Members only in binary (shared types) | 0 |
| Method bodies compared | 1047 |
| Bodies with identical fingerprint | 848 |
| Bodies whose calls differ | 44 |
| Bodies whose only difference is literals | 155 |

## Types only in source (0)

_none_

## Types only in binary (0)

_none_

## Members only in source (0)

_none_

## Members only in binary (0)

_none_

## Bodies whose calls differ (lowest similarity first) (44)

- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::Clear(0)` calls 0%, literals 100% — calls only in binary: `Remove`, `new Action`, `new Func`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.FCSConnectableAwake_Patcher::RemoveEventHandler(1)` calls 0%, literals 100% — calls only in binary: `Remove`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.FCSConnectableDestroy_Patcher::Postfix(1)` calls 0%, literals 100% — calls only in source: `Invoke`; calls only in binary: `onFCSConnectableDestroyed`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.FCSConnectableDestroy_Patcher::RemoveEventHandler(1)` calls 0%, literals 100% — calls only in binary: `Remove`;
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerHUD::Clear(0)` calls 0%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerLavaPitHandler::Initialize(1)` calls 33%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Buildable.AutoCrafterPatch::GetBlueprintRecipe(0)` calls 50%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::OnDestroy(0)` calls 50%, literals 50% — calls only in binary: `Remove`, `new Action`; literals only in binary: "ACU";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.FCSConnectableAwake_Patcher::AddEventHandlerIfMissing(1)` calls 50%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.FCSConnectableDestroy_Patcher::AddEventHandlerIfMissing(1)` calls 50%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.DeepDriller.Craftable.FcsGlassCraftable::GetBlueprintRecipe(0)` calls 60%, literals 0% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`; literals only in binary: "Sand_DD";
- `FCS_HomeSolutions.Mods.Replicator.Buildables.ReplicatorBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.CrafterBeltController::SpawnBeltItem(1)` calls 67%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Buildable.DeepDrillerLightDutyBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable.HydroponicHarvesterPatch::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Buildable.MatterAnalyzerPatch::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.DNASampleItem::Initialize(0)` calls 67%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Configuration.Mod::IsHydroponicKnownTech(2)` calls 75%, literals 100% — calls only in source: `new FCSDNASampleData`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::Start(0)` calls 75%, literals 50% — calls only in binary: `Combine`, `new Action`; literals only in binary: "ACU", "fcs01_BO_Interior";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerContainer::GetContainerTotal(0)` calls 75%, literals 100% — calls only in binary: `GetValueOrDefault`;
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerHUD::Show(1)` calls 75%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::Setup(1)` calls 78%, literals 50% — calls only in binary: `Combine`, `new Action`; literals only in binary: "Updater";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerGUIInventoryPage::Awake(0)` calls 78%, literals 67% — calls only in binary: `Combine`, `new Action`; literals only in binary: "Inventory";
- `FCS_ProductionSolutions.Mods.DeepDriller.Managers.DrillSystem::Initialize(0)` calls 80%, literals 0% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "fcs01_BS";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::Initialize(0)` calls 83%, literals 20% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "CheckSystem", "fcs01_BDEC", "fcs01_BLEC";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.SlotItemTab::Initialize(3)` calls 87%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerGUIFilterPage::Awake(0)` calls 88%, literals 90% — calls only in binary: `Combine`, `new Action`; literals only in binary: "UpdateInformation";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::Show(1)` calls 88%, literals 100% — calls only in binary: `Combine`, `new Action`, `new Func`;
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::Initialize(0)` calls 89%, literals 80% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "fcs01_BDEC", "fcs01_BLEC";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::Initialize(0)` calls 91%, literals 90% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "Matter Analyzer";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::OnHandHover(1)` calls 92%, literals 0% — calls only in binary: `GetValueOrDefault`; literals only in source: "UnitID:"; literals only in binary: "Auto Crafter", "UnitID: ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.DisplayManager::LoadKnownSamples(0)` calls 92%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::OnLoadProgrammingGrid(1)` calls 94%, literals 50% — calls only in binary: `Combine`; literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.DisplayManager::FindAllComponents(0)` calls 94%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::LoadKnownSamples(0)` calls 94%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::GenerateMissingItemsList(2)` calls 94%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::GenerateCraftables(0)` calls 95%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::GenerateNeededItemsList(0)` calls 95%, literals 100% — calls only in binary: `Combine`;
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::FindAllComponents(0)` calls 95%, literals 91% — calls only in binary: `Combine`, `new Action`; literals only in source: "Message:", "StackTrace:"; literals only in binary: "Inventory", "Function", "Message:\n ", "StackTrace:\n ";
- `FCS_ProductionSolutions.QPatch::Patch(0)` calls 96%, literals 94% — calls only in binary: `new Action`; literals only in binary: "fcsproductionsolutionsbundle";

## Bodies differing only in literals (155)

- `FCS_HomeSolutions.Mods.Replicator.Buildables.ReplicatorBuildable::get_ReplicatorClassName` literals 0% — literals only in binary: "Replicator";
- `FCS_HomeSolutions.Mods.Replicator.Buildables.ReplicatorBuildable::get_ReplicatorKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "Replicator_Kit";
- `FCS_ProductionSolutions.Buildable.AuxPatchers::GetLanguage(1)` literals 33% — literals only in source: "_"; literals only in binary: "APS_";
- `FCS_ProductionSolutions.Buildable.ModelPrefab::GetPrefab(1)` literals 0% — literals only in source: "Getting Prefab:"; literals only in binary: "Getting Prefab: ";
- `FCS_ProductionSolutions.Buildable.ModelPrefab::Initialize(0)` literals 80% — literals only in binary: "fcsproductionsolutionsbundle", "DeepDrillerMK3";
- `FCS_ProductionSolutions.Configuration.Config::Convert(0)` literals 0% — literals only in source: "Added", "to BiomeOresTechType", "Error:", "|| Stack Trace:"; literals only in binary: "Added ", " to BiomeOresTechType", "Error: ", " || Stack Trace: ";
- `FCS_ProductionSolutions.Configuration.DebugCommands::AddHarvesterItemCommand(3)` literals 43% — literals only in source: "Invalid TechType:"; literals only in binary: "{0}{1:D3}", "HH", "Invalid TechType: ";
- `FCS_ProductionSolutions.Configuration.DebugCommands::ClearHarvesterCommand(1)` literals 33% — literals only in binary: "{0}{1:D3}", "HH";
- `FCS_ProductionSolutions.Configuration.DebugCommands::HarvesterModeCommand(2)` literals 67% — literals only in source: "Parameters:"; literals only in binary: "Parameters: ";
- `FCS_ProductionSolutions.Configuration.DebugCommands::LinkCrafterCommand(2)` literals 50% — literals only in binary: "{0}{1:D3}", "ACU";
- `FCS_ProductionSolutions.Configuration.DebugCommands::StartBomb(2)` literals 0% — literals only in source: "Deleting Found Entity"; literals only in binary: "Deleting Found Entity ";
- `FCS_ProductionSolutions.Configuration.DebugCommands::UnLinkCrafterCommand(2)` literals 50% — literals only in binary: "{0}{1:D3}", "ACU";
- `FCS_ProductionSolutions.Configuration.DebugCommands::UnlockDNA(1)` literals 0% — literals only in source: "was unlocked.", "is not scannable by the Matter Analyzer.", "Could not parse", "as TechType"; literals only in binary: " was unlocked.", " is not scannable by the Matter Analyzer.", "Could not parse ", " as TechType";
- `FCS_ProductionSolutions.Configuration.Mod::AddHydroponicKnownTech(1)` literals 25% — literals only in binary: "HH", "RM", "MA";
- `FCS_ProductionSolutions.Configuration.Mod::get_MatterAnalyzerClassName` literals 0% — literals only in binary: "MatterAnalyzer";
- `FCS_ProductionSolutions.Configuration.Mod::get_MatterAnalyzerKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "MatterAnalyzer_Kit";
- `FCS_ProductionSolutions.Configuration.Mod::get_MatterAnalyzerPrefabName` literals 0% — literals only in binary: "MatterAnalyzer";
- `FCS_ProductionSolutions.Configuration.Mod::GetSandBagTechType(0)` literals 0% — literals only in binary: "Sand_DD";
- `FCS_ProductionSolutions.Configuration.Mod::Save(1)` literals 0% — literals only in source: "=================== Saving", "===================", "Saving device:", "=================== Saved"; literals only in binary: "=================== Saving ", " ===================", "Saving device: ", "=================== Saved ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Buildable.AutoCrafterPatch::.ctor(0)` literals 50% — literals only in binary: "AutoCraftMachine";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Buildable.AutoCrafterPatch::get_AutoCrafterKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "AutoCrafter_Kit";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::_IsCraftRecipeFulfilledAdvanced(5)` literals 56% — literals only in source: "PT3 | Adding Consumable:", "| Amount: -1"; literals only in binary: "PT3 | Adding Consumable: ", " | Amount: -1";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::_IsCraftRecipeFulfilledAdvanced1(6)` literals 56% — literals only in source: "PT3 | Adding Consumable:", "| Amount: -1"; literals only in binary: "PT3 | Adding Consumable: ", " | Amount: -1";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::AttemptToAddToNetwork(1)` literals 0% — literals only in source: "InventoryItemLegacy returned:", "Failed to add", "to storage. Please build a locker, remote storage or add mor…"; literals only in binary: "InventoryItemLegacy returned: ", "Failed to add ", " to storage. Please build a locker, remote storage or add mo…";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::CompleteOperation(0)` literals 0% — literals only in source: "Operation Complete."; literals only in binary: " Operation Complete.";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::ConsumeIngredients(1)` literals 67% — literals only in source: "Consuming"; literals only in binary: "Consuming ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Models.StateMachine.States.CrafterCraftingState::CraftItem(1)` literals 33% — literals only in source: "Crafting item:"; literals only in binary: "Crafting item: ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::Initialize(0)` literals 50% — literals only in binary: "fcs01_BP", "fcs01_BS";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::OnEnable(0)` literals 20% — literals only in source: "Loading", "from save."; literals only in binary: "Loading ", " from save.";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterController::Save(2)` literals 33% — literals only in source: "Failed to save driller"; literals only in binary: "Failed to save driller ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Mono.AutoCrafterCrateController::Initialize(3)` literals 0% — literals only in binary: "fcs01_BD_Exterior";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::Awake(0)` literals 97% — literals only in binary: "UpdateAutoCrafterToggleInteraction";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::GenerateCrafterList(0)` literals 0% — literals only in source: "Failed to find autocrafter with ID:"; literals only in binary: "ACU", "Failed to find autocrafter with ID: ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::OnLoadDisplay(0)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.AutoCrafter.Patches.AutocrafterHUD::Start(0)` literals 0% — literals only in binary: "UpdateInteractableStates";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AddProgramButton(0)` literals 0% — literals only in source: "_AddProgramButton"; literals only in binary: "DD_AddProgramButton";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AddProgramButtonDec(0)` literals 0% — literals only in source: "_ProgrammingAddBTNDesc"; literals only in binary: "DD_ProgrammingAddBTNDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AlterraStorageButton(0)` literals 0% — literals only in source: "_AlterraStorageButtonToolTip"; literals only in binary: "DD_AlterraStorageButtonToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AlterraStorageRangeToggle(0)` literals 0% — literals only in source: "_AlterraStorageRangeToggleToolTip"; literals only in binary: "DD_AlterraStorageRangeToggleToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AlterraStorageRangeToggleDesc(0)` literals 0% — literals only in source: "_AlterraStorageRangeToggleDesc"; literals only in binary: "DD_AlterraStorageRangeToggleDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AlterraStorageToggle(0)` literals 0% — literals only in source: "_AlterraStorageToggleToolTip"; literals only in binary: "DD_AlterraStorageToggleToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::AlterraStorageToggleDesc(0)` literals 0% — literals only in source: "_AlterraStorageToggleDesc"; literals only in binary: "DD_AlterraStorageToggleDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::BaseIDErrorFormat(1)` literals 0% — literals only in source: "_BaseIDErrorFormat"; literals only in binary: "DD_BaseIDErrorFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::BeaconSettingsButton(0)` literals 0% — literals only in source: "_DrillBeaconPage"; literals only in binary: "DD_DrillBeaconPage";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::BiomeFormat(1)` literals 0% — literals only in source: "_BiomeFormat"; literals only in binary: "DD_BiomeFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::BlackListToggle(0)` literals 0% — literals only in source: "_BlackListToggleToolTip"; literals only in binary: "DD_BlackListToggleToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::BlackListToggleDesc(1)` literals 0% — literals only in source: "_BlackListDesc"; literals only in binary: "DD_BlackListDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::DrillDeactivated(0)` literals 0% — literals only in source: "_DrillDeactivated"; literals only in binary: "DD_DrillDeactivated";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::Drilling(0)` literals 0% — literals only in source: "_Drilling"; literals only in binary: "DD_Drilling";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::FilterButton(0)` literals 0% — literals only in source: "_FilterButton"; literals only in binary: "DD_FilterButton";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::FilterButtonDesc(0)` literals 0% — literals only in source: "_FilterButtonDesc"; literals only in binary: "DD_FilterButtonDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::get_DeepDrillerMk3KitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DeepDrillerMk3_Kit";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::GoToHome(0)` literals 0% — literals only in source: "_GoToHomeToolTip"; literals only in binary: "DD_GoToHomeToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::GoToSettings(0)` literals 0% — literals only in source: "_GoToSettingsToolTip"; literals only in binary: "DD_GoToSettingsToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::Idle(0)` literals 0% — literals only in source: "_Idle"; literals only in binary: "DD_Idle";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::IncorrectAmountOfParameterFormat(2)` literals 0% — literals only in source: "_IncorrectAmountOfParameterFormat"; literals only in binary: "DD_IncorrectAmountOfParameterFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::IncorrectParameterFormat(2)` literals 0% — literals only in source: "_IncorrectParameterFormat"; literals only in binary: "DD_IncorrectParameterFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::InvalidClassFormat(1)` literals 0% — literals only in source: "_InvalidClassFormat"; literals only in binary: "DD_InvalidClassFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::InvalidFunctionFormat(1)` literals 0% — literals only in source: "_InvalidFunctionFormat"; literals only in binary: "DD_InvalidFunctionFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::InventoryButton(0)` literals 0% — literals only in source: "_ItemsButton"; literals only in binary: "DD_ItemsButton";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::InventoryStorageFormat(2)` literals 0% — literals only in source: "_InventoryStorageFormat"; literals only in binary: "DD_InventoryStorageFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::LubeRefillButton(0)` literals 0% — literals only in source: "_LubeRefillButtonToolTip"; literals only in binary: "DD_LubeRefillButtonToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::LubeRefillButtonDesc(0)` literals 0% — literals only in source: "_LubeRefillButtonDescToolTip"; literals only in binary: "DD_LubeRefillButtonDescToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::NeedsOil(0)` literals 0% — literals only in source: "_NeedsOil"; literals only in binary: "DD_NeedsOil";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::NextPage(0)` literals 0% — literals only in source: "_NextPage"; literals only in binary: "DD_NextPage";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::NoLubricantFound(0)` literals 0% — literals only in source: "_NoLubricantFound"; literals only in binary: "DD_NoLubricantFound";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::NoPower(0)` literals 0% — literals only in source: "_NoPower"; literals only in binary: "DD_NoPower";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::NotOreErrorFormat(1)` literals 0% — literals only in source: "_NotOreErrorFormat"; literals only in binary: "DD_NotOreErrorFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::OilDropContainerTitle(0)` literals 0% — literals only in source: "_OilTankDropContainerTitle"; literals only in binary: "DD_OilTankDropContainerTitle";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::OilTankNotFormatEmpty(1)` literals 0% — literals only in source: "_OilTankNotEmptyFormat"; literals only in binary: "DD_OilTankNotEmptyFormat";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::OresPerDay(0)` literals 0% — literals only in source: "_OresPerDay"; literals only in binary: "DD_OresPerDay";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::PowercellDrainButton(0)` literals 0% — literals only in source: "_PowercellDrainButtonToolTip"; literals only in binary: "DD_PowercellDrainButtonToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::PowercellDumpContainerTitle(0)` literals 0% — literals only in source: "_PowercellDumpContainerTitle"; literals only in binary: "DD_PowercellDumpContainerTitle";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::PowerConsumption(0)` literals 0% — literals only in source: "_PowerConsumption"; literals only in binary: "DD_PowerConsumption";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::PrevPage(0)` literals 0% — literals only in source: "_PrevPage"; literals only in binary: "DD_PrevPage";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::ProgrammingButton(0)` literals 0% — literals only in source: "_ProgrammingButton"; literals only in binary: "DD_ProgrammingButton";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::ProgrammingTemplateButton(0)` literals 0% — literals only in source: "_ProgrammingTemplateBTN"; literals only in binary: "DD_ProgrammingTemplateBTN";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::ProgrammingTemplateButtonDesc(0)` literals 0% — literals only in source: "_ProgrammingTemplateBTNDesc"; literals only in binary: "DD_ProgrammingTemplateBTNDesc";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::RemoveAllItems(0)` literals 0% — literals only in source: "_RemoveAllItems"; literals only in binary: "DD_RemoveAllItems";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::SettingsButton(0)` literals 0% — literals only in source: "_GoToSettingsToolTip"; literals only in binary: "DD_GoToSettingsToolTip";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable.FCSDeepDrillerBuildable::TakeFormatted(1)` literals 0% — literals only in source: "_TakeFormatted"; literals only in binary: "DD_TakeFormatted";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Models.Pillar::Instantiate(2)` literals 0% — literals only in binary: "ExtendLeg";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Models.Upgrades.ConnectToBaseUpgrade::Format(0)` literals 0% — literals only in source: ":"; literals only in binary: ": ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Models.Upgrades.MaxOreCountUpgrade::Format(0)` literals 29% — literals only in source: "| TechType:", "Limit:", "(", ")"; literals only in binary: "{0} | TechType: {1} Limit: {2} ({3})";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.DrillInventoryButton::Start(0)` literals 50% — literals only in binary: "TryRemove";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerController::Initialize(0)` literals 88% — literals only in binary: "UpdatePistonState";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerController::OnHandHover(1)` literals 67% — literals only in binary: "Deep Driller Heavy Duty";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerController::Save(2)` literals 33% — literals only in source: "Failed to save driller"; literals only in binary: "Failed to save driller ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerController::Start(0)` literals 0% — literals only in binary: "DD";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::OnLoadFilterGrid(1)` literals 33% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::OnLoadItemsGrid(1)` literals 29% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Inventory", "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::OnLoadLibraryGrid(1)` literals 50% — literals only in binary: "Function";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::UpdateBeaconName(1)` literals 0% — literals only in source: "Deep Driller -"; literals only in binary: "Deep Driller - ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerDisplay::UpdateUnitID(0)` literals 33% — literals only in source: "UnitID:"; literals only in binary: "UnitID: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerTransferManager::Initialize(1)` literals 0% — literals only in binary: "FindAlterraStorage";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::AutoShutDownImplementation(3)` literals 20% — literals only in source: "Function  Valid:", "Invalid Function:"; literals only in binary: "Function  Valid: ", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::AutoStartUpImplementation(3)` literals 20% — literals only in source: "Function  Valid:", "Invalid Function:"; literals only in binary: "Function  Valid: ", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::ConnectToBaseImplementation(3)` literals 8% — literals only in source: "Trying to connect drill", "with built status", "to base", "with a setting range of", "Function  Valid:"; literals only in binary: "Trying to connect drill {0} with built status {1} to base {2…", "Function  Valid: ", "Deep Driller is to far from base check range in storage sett…", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::GetFunctionName(2)` literals 60% — literals only in source: "Method Name ="; literals only in binary: "Method Name = ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::GetMethodParameters(2)` literals 38% — literals only in source: "Match", "'", "' repeated at positions", "and", "Found Parameter:"; literals only in binary: "Match ", "'{0}' repeated at positions {1} and {2}", "Found Parameter: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::MaxOreCountImplementation(3)` literals 20% — literals only in source: "Function  Valid:", "Invalid Function:"; literals only in binary: "Function  Valid: ", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::MinOreCountImplementation(3)` literals 20% — literals only in source: "Function  Valid:", "Invalid Function:"; literals only in binary: "Function  Valid: ", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::OresPerDayImplementation(3)` literals 20% — literals only in source: "Invalid Function:", "Function  Valid:"; literals only in binary: "Invalid Function: ", "Function  Valid: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono.FCSDeepDrillerUpgradeManager::SilkTouchImplementation(3)` literals 20% — literals only in source: "Function  Valid:", "Invalid Function:"; literals only in binary: "Function  Valid: ", "Invalid Function: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Patchers.OSubmarinHelper::SetPlaceOnSurface_Prefix(3)` literals 33% — literals only in source: "SetPlaceOnbSurface :", "|"; literals only in binary: "SetPlaceOnbSurface : ", " | ";
- `FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Buildable.DeepDrillerLightDutyBuildable::.ctor(0)` literals 50% — literals only in binary: "FCS_DeepDrillerLightDuty";
- `FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Buildable.DeepDrillerLightDutyBuildable::get_DeepDrillerLightDutyKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DeepDrillerLightDuty_Kit";
- `FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Mono.DeepDrillerLightDutyController::Save(2)` literals 33% — literals only in source: "Failed to save driller"; literals only in binary: "Failed to save driller ";
- `FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Mono.DeepDrillerLightDutyController::Start(0)` literals 0% — literals only in binary: "DDL";
- `FCS_ProductionSolutions.Mods.DeepDriller.Managers.DrillSystem::OnHandHover(1)` literals 20% — literals only in source: "Press:", "to open interface."; literals only in binary: "Press: ", " to open interface.";
- `FCS_ProductionSolutions.Mods.DeepDriller.Managers.DrillSystem::Start(0)` literals 0% — literals only in binary: "UpdateDrillShaftState";
- `FCS_ProductionSolutions.Mods.DeepDriller.Managers.DrillSystem::TryGetLoot(0)` literals 60% — literals only in source: "biome Found:"; literals only in binary: "biome Found: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.Managers.DrillSystem::UpdateEmission(0)` literals 0% — literals only in binary: "fcs01_BDEC";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerGUIFilterPage::OnLoadFilterGrid(1)` literals 56% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerGUIInventoryPage::OnLoadItemsGrid(1)` literals 29% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Inventory", "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerGUISignalPage::UpdateBeaconName(2)` literals 0% — literals only in source: "Deep Driller -"; literals only in binary: "Deep Driller - ";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerHUD::GoToPage(1)` literals 0% — literals only in binary: "home";
- `FCS_ProductionSolutions.Mods.DeepDriller.Patchers.DeepDrillerHUD::OnLoadDisplay(0)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable.HydroponicHarvesterPatch::.ctor(0)` literals 50% — literals only in binary: "Hydroponic Harvester";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable.HydroponicHarvesterPatch::get_HydroponicHarvesterKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "HydroponicHarvester_Kit";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable.HydroponicHarvesterPatch::get_HydroponicHarvesterModClassName` literals 0% — literals only in binary: "HydroponicHarvester";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable.HydroponicHarvesterPatch::get_HydroponicHarvesterModPrefabName` literals 0% — literals only in binary: "HydroponicHarvester";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.DisplayManager::UpdateUI(0)` literals 0% — literals only in source: "UNIT ID:"; literals only in binary: "UNIT ID: ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.EffectsManager::TurnOffLights(0)` literals 0% — literals only in binary: "fcs01_BLEC", "fcs01_BO_Interior";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.EffectsManager::TurnOnLights(0)` literals 0% — literals only in binary: "fcs01_BLEC", "fcs01_BO_Interior";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.GrowBedManager::FindPots(0)` literals 50% — literals only in source: "[Find Pots]"; literals only in binary: "[Find Pots] ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.GrowBedManager::OnItemPulledFromStorage(1)` literals 33% — literals only in source: "OnItemPulledFromStorage Called Removing"; literals only in binary: "OnItemPulledFromStorage Called Removing ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::CanDeconstruct(1)` literals 0% — literals only in source: "Cannot destroy harvester", "because it has plants inside"; literals only in binary: "Cannot destroy harvester ", " because it has plants inside";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Mono.HydroponicHarvesterController::Start(0)` literals 0% — literals only in binary: "HH";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Patches.StorageContainer_Patches::OnHandClick_Prefix(2)` literals 0% — literals only in binary: "HydroponicHarvester";
- `FCS_ProductionSolutions.Mods.HydroponicHarvester.Patches.StorageContainer_Patches::OnHandHover_Prefix(2)` literals 0% — literals only in binary: "HydroponicHarvester";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Buildable.MatterAnalyzerPatch::.ctor(0)` literals 50% — literals only in binary: "Matter Analyzer";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::OnIpcMessage(1)` literals 50% — literals only in source: "Recieving Message:"; literals only in binary: "Recieving Message: ";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::OnLoadSamplesGrid(1)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerController::Start(0)` literals 0% — literals only in binary: "MA";
- `FCS_ProductionSolutions.Mods.MatterAnalyzer.Mono.MatterAnalyzerStorage::AddItemToContainer(1)` literals 20% — literals only in source: "PickPrefab:", "Pickup:"; literals only in binary: "PickPrefab: ", "Pickup: ";
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::OnIpcMessage(1)` literals 50% — literals only in source: "Recieving Message:"; literals only in binary: "Recieving Message: ";
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Replicator", "Saved Replicator";
- `FCS_ProductionSolutions.Mods.Replicator.Mono.ReplicatorController::Start(0)` literals 0% — literals only in binary: "RM";
- `FCS_ProductionSolutions.QPatch::AddROTAOre(3)` literals 0% — literals only in source: "Added ROTA Ore/Resource"; literals only in binary: "Added ROTA Ore/Resource ";
- `FCSCommon.Utilities.QuickLogger::CreditMessage(1)` literals 33% — literals only in source: "]"; literals only in binary: "] ";
- `FCSCommon.Utilities.QuickLogger::Debug(2)` literals 33% — literals only in source: ":DEBUG]"; literals only in binary: ":DEBUG] ";
- `FCSCommon.Utilities.QuickLogger::DebugError(2)` literals 33% — literals only in source: ":DEBUG_ERROR]"; literals only in binary: ":DEBUG_ERROR] ";
- `FCSCommon.Utilities.QuickLogger::Error(2)` literals 33% — literals only in source: ":ERROR]"; literals only in binary: ":ERROR] ";
- `FCSCommon.Utilities.QuickLogger::Error(2)#overload1` literals 20% — literals only in source: ":ERROR]", ":"; literals only in binary: ":ERROR] ", ": ";
- `FCSCommon.Utilities.QuickLogger::Error(2)#overload2` literals 33% — literals only in source: ":ERROR]"; literals only in binary: ":ERROR] ";
- `FCSCommon.Utilities.QuickLogger::FormatToSimpleVersion(1)` literals 0% — literals only in source: "."; literals only in binary: "{0}.{1}.{2}.{3}";
- `FCSCommon.Utilities.QuickLogger::Info(2)` literals 33% — literals only in source: ":INFO]"; literals only in binary: ":INFO] ";
- `FCSCommon.Utilities.QuickLogger::Message(2)` literals 33% — literals only in source: "] :"; literals only in binary: "] : ";
- `FCSCommon.Utilities.QuickLogger::ModMessage(1)` literals 33% — literals only in source: "]"; literals only in binary: "] ";
- `FCSCommon.Utilities.QuickLogger::Warning(2)` literals 33% — literals only in source: ":WARN]"; literals only in binary: ":WARN] ";

