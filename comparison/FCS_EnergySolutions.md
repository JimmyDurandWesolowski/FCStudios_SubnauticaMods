# FCS_EnergySolutions: decompiled vs GitHub source

- Source files compiled (per csproj): 68; decompiled files: 81
- Types: source 85, decompiled 85
- Members: source 1330, decompiled 1330

## Summary

| Check | Count |
|---|---|
| Types only in source | 0 |
| Types only in binary | 0 |
| Members only in source (shared types) | 0 |
| Members only in binary (shared types) | 0 |
| Method bodies compared | 693 |
| Bodies with identical fingerprint | 539 |
| Bodies whose calls differ | 17 |
| Bodies whose only difference is literals | 137 |

## Types only in source (0)

_none_

## Types only in binary (0)

_none_

## Members only in source (0)

_none_

## Members only in binary (0)

_none_

## Bodies whose calls differ (lowest similarity first) (17)

- `FCS_EnergySolutions.Mods.Spawnables.TelepowerUpgradeSpawnable::.ctor(5)` calls 50%, literals 100% — calls only in binary: `Combine`;
- `FCS_EnergySolutions.AlterraSolarCluster.Buildables.AlterraSolarClusterBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.JetStreamT242.Buildables.JetStreamT242Patcher::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.PowerStorage.Buildable.PowerStoragePatcher::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.TelepowerPylon.Buildable.TelepowerPylonBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.UniversalCharger.Buildable.UniversalChargerPatcher::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.WindSurfer.Buildables.WindSurferOperatorBuildable::GetBlueprintRecipe(0)` calls 67%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenDisplayManager::Setup(1)` calls 75%, literals 50% — calls only in binary: `Combine`, `new Action`; literals only in binary: "UpdateScreenOnLoad", "UpdateUnitID";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::InitializePylonTrigger(0)` calls 75%, literals 100% — calls only in binary: `Combine`;
- `FCS_EnergySolutions.Mods.WindSurfer.Model.Grid2`1::GetEnumerator(0)` calls 75%, literals 100% — calls only in source: `Where`;
- `FCS_EnergySolutions.Mods.WindSurfer.Model.Grid2`1::ToGraph(0)` calls 78%, literals 100% — calls only in binary: `GetEnumerator`, `MoveNext`;
- `FCS_EnergySolutions.Mods.Spawnables.BioFuelSpawnable::.ctor(0)` calls 80%, literals 0% — calls only in binary: `Combine`; literals only in binary: "Liquid_Biofuel";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::InitializeIPC(0)` calls 83%, literals 100% — calls only in binary: `Combine`;
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenDisplayManager::FindAllComponents(0)` calls 85%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.PowercellCharger::Initialize(0)` calls 85%, literals 100% — calls only in source: `new IsAllowedToAdd`; calls only in binary: `new List`;
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.BatteryCharger::Initialize(0)` calls 90%, literals 100% — calls only in source: `new IsAllowedToAdd`; calls only in binary: `new List`;

## Bodies differing only in literals (137)

- `FCS_EnergySolutions.AlterraSolarCluster.Buildables.AlterraSolarClusterBuildable::.ctor(0)` literals 50% — literals only in binary: "Alterra Solar Cluster";
- `FCS_EnergySolutions.Buildable.ModelPrefab::GetPrefab(2)` literals 0% — literals only in source: "Getting Prefab:"; literals only in binary: "Getting Prefab: ";
- `FCS_EnergySolutions.Buildable.ModelPrefab::Initialize(0)` literals 80% — literals only in binary: "fcsenergysolutionsbundle";
- `FCS_EnergySolutions.Buildable.ModelPrefab::LoadAsset(4)` literals 11% — literals only in source: "Loaded Prefab", "Applied shaderes to prefab", "Prefab Found!", "Prefab Not Found!"; literals only in binary: "Loaded Prefab ", "Applied shaderes to prefab ", " Prefab Found!", " Prefab Not Found!";
- `FCS_EnergySolutions.Buildable.ModelPrefab::LoadAssetV2(4)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_EnergySolutions.Configuration.AuxPatchers::GetLanguage(1)` literals 33% — literals only in source: "_"; literals only in binary: "AES_";
- `FCS_EnergySolutions.Configuration.Config::TelepowerPylonBrightnessChangeEvent(1)` literals 50% — literals only in binary: "TP";
- `FCS_EnergySolutions.Configuration.DebugCommands::ActivateTurbineCommand(1)` literals 67% — literals only in binary: "{0}{1:D3}", "MT";
- `FCS_EnergySolutions.Configuration.DebugCommands::ClearPylonConnectionCommand(1)` literals 67% — literals only in binary: "{0}{1:D3}", "TP";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraGenKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "AlterraGen_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraGenModClassName` literals 0% — literals only in binary: "AlterraGen";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraGenModPrefabName` literals 0% — literals only in binary: "AlterraGen";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraSolarClusterKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "AlterraSolarCluster_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraSolarClusterModClassName` literals 0% — literals only in binary: "AlterraSolarCluster";
- `FCS_EnergySolutions.Configuration.Mod::get_AlterraSolarClusterModPrefabName` literals 0% — literals only in binary: "AlterraSolarCluster";
- `FCS_EnergySolutions.Configuration.Mod::get_JetStreamT242KitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "JetStreamT242_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_JetStreamT242PrefabName` literals 0% — literals only in binary: "JetStreamT242";
- `FCS_EnergySolutions.Configuration.Mod::get_PowerStorageKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "PowerStorage_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_PowerStoragePrefabName` literals 0% — literals only in binary: "PowerStorage";
- `FCS_EnergySolutions.Configuration.Mod::get_UniversalChargerKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "UniversalCharger_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_UniversalChargerPrefabName` literals 0% — literals only in binary: "UniversalCharger";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferClassName` literals 0% — literals only in binary: "WindSurfer";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "WindSurfer_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferOperatorClassName` literals 0% — literals only in binary: "WindSurferOperator";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferOperatorKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "WindSurferOperator_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferOperatorPrefabName` literals 0% — literals only in binary: "WindSurferOperator";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferPlatformClassName` literals 0% — literals only in binary: "WindSurferPlatform";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferPlatformKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "WindSurferPlatform_Kit";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferPlatformPrefabName` literals 0% — literals only in binary: "WindSurferPlatform";
- `FCS_EnergySolutions.Configuration.Mod::get_WindSurferPrefabName` literals 0% — literals only in binary: "WindSurfer";
- `FCS_EnergySolutions.Configuration.Mod::Save(1)` literals 0% — literals only in source: "Saving device:"; literals only in binary: "Saving device: ";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::.ctor(0)` literals 50% — literals only in binary: "Alterra Gen";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::AdditionalPatching(0)` literals 54% — literals only in binary: "AG_OpenDumpContainer", "AG_PowerStateLBL", "AG_PowerUnitLBL", "AG_BatteryPercentageLBL", "AG_BreakerStateLBL";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::BatteryPercentageLBL(0)` literals 0% — literals only in binary: "AG_BatteryPercentageLBL";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::BreakerStateLBL(0)` literals 0% — literals only in binary: "AG_BreakerStateLBL";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::ItemCounterFormat(0)` literals 0% — literals only in binary: "AG_ItemCounterFormat";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::OpenDumpContainer(0)` literals 0% — literals only in binary: "AG_OpenDumpContainer";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::PowerStateLBL(0)` literals 0% — literals only in binary: "AG_PowerStateLBL";
- `FCS_EnergySolutions.Mods.AlterraGen.Buildables.AlterraGenBuildable::PowerUnitLBL(0)` literals 0% — literals only in binary: "AG_PowerUnitLBL";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenController::Initialize(0)` literals 50% — literals only in binary: "fcs01_BP", "fcs01_BDEC";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenController::OnHandHover(1)` literals 33% — literals only in source: "|"; literals only in binary: " | ";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenController::Start(0)` literals 0% — literals only in binary: "AG";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenDisplayManager::OnLoadItemsGrid(1)` literals 43% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenDisplayManager::UpdateScreenOnLoad(0)` literals 50% — literals only in binary: "UpdateScreenOnLoad";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenDisplayManager::UpdateUnitID(0)` literals 25% — literals only in source: "UnitID:"; literals only in binary: "UnitID: ", "UpdateUnitID";
- `FCS_EnergySolutions.Mods.AlterraGen.Mono.AlterraGenPowerManager::Start(0)` literals 67% — literals only in binary: "UpdateSubscribers";
- `FCS_EnergySolutions.Mods.AlterraSolarCluster.Mono.AlterraSolarClusterController::Initialize(0)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BDEC", "fcs01_BD_Exterior", "fcs01_s", "fcs01_BBLEC";
- `FCS_EnergySolutions.Mods.AlterraSolarCluster.Mono.AlterraSolarClusterController::OnGlobalEntitiesLoaded(0)` literals 0% — literals only in source: "On Global Entites Loaded:"; literals only in binary: "On Global Entites Loaded: ";
- `FCS_EnergySolutions.Mods.AlterraSolarCluster.Mono.AlterraSolarClusterController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.AlterraSolarCluster.Mono.AlterraSolarClusterController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.AlterraSolarCluster.Mono.AlterraSolarClusterController::Start(0)` literals 0% — literals only in binary: "ASC";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242Controller::ChangeStatusLight(1)` literals 0% — literals only in binary: "fcs01_BLEC", "fcs01_BDEC";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242Controller::Initialize(0)` literals 57% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BBLEC";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242Controller::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242Controller::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242Controller::Start(0)` literals 0% — literals only in source: "UnitID:"; literals only in binary: "MT", "UnitID: ";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242PowerManager::GetBiome(0)` literals 0% — literals only in source: "Current Biome:"; literals only in binary: "Current Biome: ";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.JetStreamT242PowerManager::GetBiomeData(1)` literals 50% — literals only in source: "Finding the speed for the biome"; literals only in binary: "Finding the speed for the biome ";
- `FCS_EnergySolutions.Mods.JetStreamT242.Mono.RotorHandler::LoadSave(1)` literals 0% — literals only in source: "Target Rotation:", "|| Use Global:", "|| Target Axis:", "|| Axis:", "|| Move:"; literals only in binary: "Target Rotation: {0} || Use Global: {1} || Target Axis: {2} …";
- `FCS_EnergySolutions.Mods.PowerStorage.Mono.PowerStorageController::Initialize(0)` literals 38% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC", "UpdateVisuals", "TakePower";
- `FCS_EnergySolutions.Mods.PowerStorage.Mono.PowerStorageController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.PowerStorage.Mono.PowerStorageController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.PowerStorage.Mono.PowerStorageController::Start(0)` literals 0% — literals only in binary: "PS";
- `FCS_EnergySolutions.Mods.Spawnables.BioFuelSpawnable::GetGameObject(0)` literals 0% — literals only in binary: "fcs01_BDEC";
- `FCS_EnergySolutions.Mods.Spawnables.TelepowerUpgradeSpawnable::GetGameObject(0)` literals 0% — literals only in binary: "fcs01_BP";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Buildable.TelepowerPylonBuildable::.ctor(0)` literals 50% — literals only in binary: "Telepower Pylon";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Buildable.TelepowerPylonBuildable::get_TelepowerPylonClassName` literals 0% — literals only in binary: "TelepowerPylon";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Buildable.TelepowerPylonBuildable::get_TelepowerPylonKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "TelepowerPylon_Kit";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Buildable.TelepowerPylonBuildable::get_TelepowerPylonPrefabName` literals 0% — literals only in binary: "TelepowerPylon";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Model.BaseTelepowerPylonManager::AddConnection(2)` literals 0% — literals only in source: "Asking Base", "to check"; literals only in binary: "Asking Base ", " to check ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Model.BaseTelepowerPylonManager::Awake(0)` literals 67% — literals only in binary: "UpdateConnections";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Model.BaseTelepowerPylonManager::FindManager(0)` literals 0% — literals only in source: "SubRoot is null for", ".", "Failed to find base manager for"; literals only in binary: "SubRoot is null for BaseTelepowerPylonManager.", "Failed to find base manager for BaseTelepowerPylonManager.";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Model.BaseTelepowerPylonManager::RemoveConnection(2)` literals 0% — literals only in source: "Asking Base", "to uncheck"; literals only in binary: "Asking Base ", " to uncheck ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.FrequencyItemController::Initialize(2)` literals 50% — literals only in binary: "RefreshBaseName", "RefreshToggleState";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.FrequencyItemController::RefreshBaseName(0)` literals 0% — literals only in source: "Base Name :"; literals only in binary: "Base Name : ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::AddItemToPullGrid(1)` literals 0% — literals only in source: "Added to Grid", "to PULL grid"; literals only in binary: "Added to Grid ", " to PULL grid";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::AddItemToPushGrid(1)` literals 0% — literals only in source: "Added to Grid", "to PUSH grid"; literals only in binary: "Added to Grid ", " to PUSH grid";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::AttemptToAddToGrid(1)` literals 0% — literals only in source: "Attempting to add base", "AttemptToAddToGrid Failed", "AttemptToAddToGrid Passed"; literals only in binary: "Attempting to add base ", " ", "AttemptToAddToGrid Failed ", "AttemptToAddToGrid Passed ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::CheckTeleportationComplete(0)` literals 50% — literals only in binary: "CheckTeleportationComplete";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::DeleteConnection(3)` literals 0% — literals only in source: "Attempting to delete current connection", "Failed to find connection in the list:"; literals only in binary: "Attempting to delete current connection ", "Failed to find connection in the list: ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::GetBasePylons(0)` literals 0% — literals only in binary: "TP";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::Initialize(0)` literals 57% — literals only in binary: "fcs01_BDEC", "fcs01_BD_Exterior", "fcs01_s";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::InitializeColorManager(0)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BS";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::InitializeToggles(0)` literals 80% — literals only in binary: "TP";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::OnDestroy(0)` literals 50% — literals only in binary: "TP";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::OnHandHover(1)` literals 9% — literals only in source: "Clear Hands to interact with", "Click to use configure", "Unit ID:", "|"; literals only in binary: "Clear Hands to interact with Telepower Pylon", "Click to use configure Telepower Pylon", "Unit ID: ", " ", " \n ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::RefreshUI(0)` literals 0% — literals only in source: "WindSurfer Operator Count:"; literals only in binary: "WindSurfer Operator Count: {0}", "WSO";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.TelepowerPylon.Mono.TelepowerPylonController::Start(0)` literals 25% — literals only in binary: "TP", "CheckTeleportationComplete", "UpdateStatus";
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.UniversalChargerController::Initialize(0)` literals 60% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BLEC", "UniversalCharger";
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.UniversalChargerController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.UniversalChargerController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.UniversalCharger.Mono.UniversalChargerController::Start(0)` literals 0% — literals only in binary: "PS";
- `FCS_EnergySolutions.Mods.WindSurfer.Buildables.WindSurferOperatorBuildable::.ctor(0)` literals 50% — literals only in binary: "Wind Surfer Operator";
- `FCS_EnergySolutions.Mods.WindSurfer.Buildables.WindSurferOperatorBuildable::GetGameObject(0)` literals 73% — literals only in binary: "fcs01_BDEC", "fcs01_BS", "fcs01_BLEC", "fcs01_BBLEC";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.HoloGraphControl::Initialize(0)` literals 86% — literals only in binary: "UpdatePowerInfo";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.HolographSlot::Initialize(0)` literals 0% — literals only in binary: "UpdateSlot";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Wind Surfer", "Saved Wind Surfer";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferController::Start(0)` literals 25% — literals only in binary: "WS", "fcs01_BLEC", "TP";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::AddPlatform(3)` literals 33% — literals only in source: "No", "found in your inventory."; literals only in binary: "No ", " found in your inventory.";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::CheckPlatformPlacements(0)` literals 0% — literals only in binary: "CheckPlatformPlacements";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::CheckTeleportationComplete(0)` literals 50% — literals only in binary: "CheckTeleportationComplete";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::CreateHoloGraph(1)` literals 0% — literals only in source: "Creating HoloGraph for Platform:"; literals only in binary: "Creating HoloGraph for Platform: ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::DeleteFrequencyItem(1)` literals 0% — literals only in source: "Attempting to delete current connection", "Failed to find connection in the list:"; literals only in binary: "Attempting to delete current connection ", "Failed to find connection in the list: ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::FindHoloPort(2)` literals 75% — literals only in source: "Found Hologram:"; literals only in binary: "Found Hologram: ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::GetUnitID(0)` literals 0% — literals only in binary: "WSO";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::Initialize(0)` literals 83% — literals only in binary: "CheckTeleportationComplete", "UpdateData";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::LoadTurbines(0)` literals 71% — literals only in source: "Failed to find device with ID:"; literals only in binary: "Failed to find device with ID: ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::MoveTurbineToPosition(1)` literals 0% — literals only in source: "Moving Platform:", "Setting as child. Platform:", "Platform:", "was set as child. Parent:"; literals only in binary: "Moving Platform: ", "Setting as child. Platform: ", "Platform: ", " was set as child. Parent: ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::OnDestroy(0)` literals 50% — literals only in binary: "TP";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Wind Surfer Operator", "Saved Wind Surfer Operator";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferOperatorController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferPlatformBase::Initialize(0)` literals 0% — literals only in binary: "fcs01_BP";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferPlatformController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Wind Surfer", "Saved Wind Surfer";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferPlatformController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_EnergySolutions.Mods.WindSurfer.Mono.WindSurferPlatformController::Start(0)` literals 0% — literals only in binary: "WSP";
- `FCS_EnergySolutions.Patches.SubRoot_Awake::Postfix(1)` literals 67% — literals only in binary: "Awake Called on ";
- `FCS_EnergySolutions.QPatch::Patch(0)` literals 93% — literals only in binary: "fcsenergysolutionsbundle";
- `FCS_EnergySolutions.Spawnables.WindSurferPlatformSpawnable::.ctor(0)` literals 50% — literals only in binary: "Wind Surfer Platform";
- `FCS_EnergySolutions.Spawnables.WindSurferPlatformSpawnable::GetGameObject(0)` literals 70% — literals only in binary: "fcs01_BDEC", "fcs01_BLEC", "fcs01_BBLEC";
- `FCS_EnergySolutions.Spawnables.WindSurferSpawnable::.ctor(0)` literals 50% — literals only in binary: "Wind Surfer";
- `FCS_EnergySolutions.Spawnables.WindSurferSpawnable::GetGameObject(0)` literals 78% — literals only in binary: "fcs01_BDEC", "fcs01_BLEC";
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

