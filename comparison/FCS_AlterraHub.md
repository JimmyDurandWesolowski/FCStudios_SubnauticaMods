# FCS_AlterraHub: decompiled vs GitHub source

- Source files compiled (per csproj): 227; decompiled files: 271
- Types: source 283, decompiled 283
- Members: source 3525, decompiled 3528

## Summary

| Check | Count |
|---|---|
| Types only in source | 0 |
| Types only in binary | 0 |
| Members only in source (shared types) | 3 |
| Members only in binary (shared types) | 6 |
| Method bodies compared | 1818 |
| Bodies with identical fingerprint | 1577 |
| Bodies whose calls differ | 69 |
| Bodies whose only difference is literals | 172 |

## Types only in source (0)

_none_

## Types only in binary (0)

_none_

## Members only in source (3)

- `FCS_AlterraHub.Objects.Vec3::.ctor(3)`
- `FCS_AlterraHub.Objects.Vec4::.ctor(4)`
- `FCS_AlterraHub.Systems.MessageBoxHandler+MessageBoxData::.ctor(3)`

## Members only in binary (6)

- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::get_AudioTrack`
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::set_AudioTrack`
- `FCS_AlterraHub.QPatch::get_BoosterSound`
- `FCS_AlterraHub.QPatch::set_BoosterSound`
- `FCS_AlterraHub.Systems.VoiceData::get_Sound`
- `FCS_AlterraHub.Systems.VoiceData::set_Sound`

## Bodies whose calls differ (lowest similarity first) (69)

- `ButtonDoubleClickListener::OnPointerClick(1)` calls 0%, literals 100% — calls only in source: `ReferenceEquals`, `Invoke`; calls only in binary: `onDoubleClick`;
- `ButtonLongPressListener::Update(0)` calls 0%, literals 100% — calls only in source: `ReferenceEquals`, `Invoke`; calls only in binary: `onLongPress`;
- `FCS_AlterraHub.Helpers.uiButton::OnPointerClick(1)` calls 0%, literals 100% — calls only in source: `Invoke`; calls only in binary: `onClick`;
- `FCS_AlterraHub.Helpers.uiButton::OnPointerDown(1)` calls 0%, literals 100% — calls only in source: `Invoke`; calls only in binary: `onClick`;
- `FCS_AlterraHub.Mods.AlterraHubDepot.Buildable.AlterraHubDepotPatcher::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.AlterraHubDepot.Spawnable.FCSDataBoxSpawnable::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.AlterraHubDepot.Spawnable.FCSDataBoxSpawnable::get_EntityInfo` calls 0%, literals 100% — calls only in binary: `new WorldEntityInfo`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Buildables.DronePortPadHubNewPatcher::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.AlterraStationSpawnable::get_EntityInfo` calls 0%, literals 100% — calls only in binary: `new WorldEntityInfo`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.AlterraTransportDroneSpawnable::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::OnDestroy(0)` calls 0%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems.CartItem::Save(0)` calls 0%, literals 100% — calls only in binary: `new CartItemSaveData`;
- `FCS_AlterraHub.Mods.Global.Spawnables.DebitCardSpawnable::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.Global.Spawnables.FCSKit::.ctor(3)` calls 0%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mono.FCSStorage::Subscribe(0)` calls 0%, literals 100% — calls only in binary: `Combine`, `new IsAllowedToAdd`, `new IsAllowedToRemove`;
- `FCS_AlterraHub.Patches.InGameMenuQuitPatcher::Postfix(0)` calls 0%, literals 100% — calls only in source: `Invoke`; calls only in binary: `onQuitButtonPressed`;
- `FCS_AlterraHub.Registration.FCSAlterraHubService::.ctor(0)` calls 0%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Model.KdTree`1::CountAll(1)` calls 33%, literals 100% — calls only in binary: `GetEnumerator`, `MoveNext`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ShipmentPageController::RemoveItem(1)` calls 33%, literals 100% — calls only in binary: `GetEnumerator`, `MoveNext`;
- `FCS_AlterraHub.Mods.OreConsumer.Buildable.OreConsumerPatcher::GetBlueprintRecipe(0)` calls 33%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_AlterraHub.Mods.PatreonStatue.Buildable.PatreonStatuePatcher::GetBlueprintRecipe(0)` calls 33%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`;
- `FCS_AlterraHub.Mono.BaseManager::GetConnectedDevices(1)` calls 33%, literals 100% — calls only in binary: `Select`, `Where`;
- `FCS_AlterraHub.Mono.DSSVehicleDockingManager::RegisterDockingBay(1)` calls 33%, literals 100% — calls only in binary: `Combine`, `new OnDockedChanged`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Buildables.DronePortPadHubNewPatcher::GetBlueprintRecipe(0)` calls 40%, literals 100% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`, `new Ingredient`;
- `FCS_AlterraHub.Mono.FCSMultiClickButton::Update(0)` calls 40%, literals 100% — calls only in source: `ReferenceEquals`, `Invoke`; calls only in binary: `onLongPress`;
- `FCS_AlterraHub.Configuration.Mod::get_AlterraHubDepotIngredients` calls 50%, literals 100% — calls only in binary: `new TechData`;
- `FCS_AlterraHub.Helpers.WorldHelpers::GetPickTypeData(1)` calls 50%, literals 100% — calls only in source: `new PickReturnsData`;
- `FCS_AlterraHub.Managers.PortManager::FindPort(1)` calls 50%, literals 100% — calls only in binary: `Select`, `Where`;
- `FCS_AlterraHub.Model.GUI.Initialize_uGUI::GetPositionForSlot(1)` calls 50%, literals 100% — calls only in source: `new Vector2`;
- `FCS_AlterraHub.Model.KdTree`1::ToList(0)` calls 50%, literals 100% — calls only in binary: `GetEnumerator`, `MoveNext`;
- `FCS_AlterraHub.Mods.OreConsumer.Buildable.OreConsumerPatcher::.ctor(0)` calls 50%, literals 0% — calls only in binary: `Combine`; literals only in binary: "FCS_OreConsumer";
- `FCS_AlterraHub.Mono.BaseManager::OnDestroyAction(2)` calls 50%, literals 100% — calls only in binary: `new Action`;
- `FCS_AlterraHub.Mono.DSSVehicleDockingManager::UnRegisterDockingBay(1)` calls 50%, literals 100% — calls only in binary: `new OnDockedChanged`;
- `FCS_AlterraHub.Mono.FCSToggleGroup::RefreshList(0)` calls 50%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Patches.InGameMenuQuitPatcher::AddEventHandlerIfMissing(1)` calls 50%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Model.KdTree`1::FindAll(1)` calls 60%, literals 100% — calls only in binary: `GetEnumerator`, `MoveNext`;
- `FCS_AlterraHub.Patches.OreConsumerHUD::OnDeselect(0)` calls 60%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_AlterraHub.Mods.OreConsumer.Model.TransferHandler::AddItemToContainer(1)` calls 67%, literals 0% — calls only in source: `Invoke`; calls only in binary: `_callBack`; literals only in source: "Message:", "|| StackTrace:"; literals only in binary: "Message: ", " || StackTrace: ";
- `FCS_AlterraHub.Mono.BaseManager::GetPowerState(0)` calls 67%, literals 100% — calls only in binary: `GetValueOrDefault`;
- `FCS_AlterraHub.Mono.DumpContainerSimplified::Initialize(6)` calls 67%, literals 100% — calls only in binary: `Combine`, `new IsAllowedToAdd`;
- `FCS_AlterraHub.Mono.FCSMultiClickButton::checkMouseDoubleClick(0)` calls 67%, literals 100% — calls only in binary: `onSingleClick`;
- `FCS_AlterraHub.Mono.BaseManager::.ctor(1)` calls 71%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Mono.BaseManager::AlertNewStorageContainerPlaced(1)` calls 71%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Mono.BaseManager::RegisterServerInBase(1)` calls 71%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Mono.DumpContainer::Initialize(6)` calls 71%, literals 100% — calls only in binary: `Combine`, `new IsAllowedToAdd`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.ThrusterController::UpdateState(0)` calls 75%, literals 100% — calls only in binary: `new bool?`;
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerDisplay::FindTotalLabel(0)` calls 75%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Patches.OreConsumerHUD::Show(1)` calls 75%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.CheckOutPopupDialogWindow::Initialize(1)` calls 78%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.DroneController::Save(0)` calls 80%, literals 100% — calls only in binary: `new AlterraTransportDroneEntry`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.AlterraStationSpawnable::.ctor(0)` calls 80%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.DronePortPadHubNewFragSpawnable::.ctor(0)` calls 80%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.CheckOutPopupDialogWindow::CreateDestinationPopup(0)` calls 80%, literals 33% — calls only in binary: `Combine`; literals only in source: "Destination:"; literals only in binary: "Destination: ";
- `FCS_AlterraHub.Mono.BaseManager::RemoveServerFromBase(1)` calls 80%, literals 100% — calls only in binary: `new Action`;
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::Initialize(0)` calls 82%, literals 67% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "fcs01_BDEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.SecurityGateController::Initialize(0)` calls 82%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_AlterraHub.Model.FCSGrowingPlant::SaveSnapShot(0)` calls 83%, literals 100% — calls only in binary: `Dispose`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.Factory.StateFactory::InitializeFactory(0)` calls 86%, literals 100% — calls only in source: `Where`;
- `FCS_AlterraHub.Mono.Controllers.PaginatorController::Setup(0)` calls 86%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Registration.FCSAlterraHubService::GenerateNewID(2)` calls 86%, literals 100% — calls only in source: `new KnownDevice`;
- `FCS_AlterraHub.Mono.BaseManager::Initialize(1)` calls 87%, literals 11% — calls only in binary: `Combine`, `new Action`; literals only in source: "Setting Base Name:", "Base Operator: Operations is null:", "| Is Version Empty:", "| Version is 1.0:", "Add item to base:"; literals only in binary: "Setting Base Name: ", "Base Operator: Operations is null: {0} | Is Version Empty: {…", "Add item to base: ";
- `FCS_AlterraHub.Model.GUI.FCSGuiToggle::Initialize(0)` calls 88%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.CartDropDownHandler::CreateCartItem(3)` calls 89%, literals 100% — calls only in binary: `Combine`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.StatesMachine.States.IdleState::Tick(0)` calls 91%, literals 50% — calls only in binary: `new List`; literals only in binary: "DPP";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.PowercellSlot::Sort(1)` calls 91%, literals 100% — calls only in source: `new Comparison`;
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::SetInstance(0)` calls 92%, literals 84% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BP", "fcs01_BDEC", "UpdateDisplay";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::Initialize(0)` calls 93%, literals 57% — calls only in binary: `Combine`; literals only in binary: "fcs01_BP", "fcs01_BDEC", "UpdateVisibleElements";
- `FCS_AlterraHub.Model.FilterList::InitializeFilters(0)` calls 94%, literals 100% — calls only in source: `First`;
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AlterraFabricatorStationController::Start(0)` calls 96%, literals 82% — calls only in binary: `Combine`; literals only in binary: "fcs01_BDEC", "fcs01_BLEC", "fcs01_BD_Exterior", "fcs01_s", "fcs01_BS";

## Bodies differing only in literals (172)

- `FCS_AlterraHub.API.FCSAssetBundlesService::get_GlobalBundleName` literals 0% — literals only in binary: "fcsalterrahubbundle";
- `FCS_AlterraHub.API.FCSAssetBundlesService::GetEncyclopediaTexture2D(2)` literals 9% — literals only in source: "Trying to find", "in bundle", "Image", "not already loaded. Trying to locate in bundle", "Failed to find image"; literals only in binary: "Trying to find ", " in bundle ", "Image ", " not already loaded. Trying to locate in bundle ", "Failed to find image ";
- `FCS_AlterraHub.Buildables.AlterraHub::ApplyShadersV2(2)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BaseColor_N", "fcs01_BaseColor_S", "fcs01_BS", "fcs01_BTD";
- `FCS_AlterraHub.Buildables.AlterraHub::ErrorHasOccurred(1)` literals 33% — literals only in source: "Error Occurred:"; literals only in binary: "Error Occurred: ";
- `FCS_AlterraHub.Buildables.AlterraHub::get_BodyMaterial` literals 0% — literals only in source: "fcs", "_COL"; literals only in binary: "fcsAlterraHub_COL";
- `FCS_AlterraHub.Buildables.AlterraHub::get_DecalMaterial` literals 0% — literals only in source: "fcs", "_DECALS"; literals only in binary: "fcsAlterraHub_DECALS";
- `FCS_AlterraHub.Buildables.AlterraHub::get_DetailsMaterial` literals 0% — literals only in source: "fcs", "_DETAILS"; literals only in binary: "fcsAlterraHub_DETAILS";
- `FCS_AlterraHub.Buildables.AlterraHub::get_DetailTexture` literals 0% — literals only in source: "fcs", "_D"; literals only in binary: "fcsAlterraHub_D";
- `FCS_AlterraHub.Buildables.AlterraHub::get_LUMTexture` literals 0% — literals only in source: "fcs", "_E"; literals only in binary: "fcsAlterraHub_E";
- `FCS_AlterraHub.Buildables.AlterraHub::get_NormalTexture` literals 0% — literals only in source: "fcs", "_N"; literals only in binary: "fcsAlterraHub_N";
- `FCS_AlterraHub.Buildables.AlterraHub::get_SpecTexture` literals 0% — literals only in source: "fcs", "_S"; literals only in binary: "fcsAlterraHub_S";
- `FCS_AlterraHub.Buildables.AlterraHub::GetLanguage(1)` literals 0% — literals only in source: "_"; literals only in binary: "AHB_";
- `FCS_AlterraHub.Buildables.AlterraHub::GetPrefabs(0)` literals 89% — literals only in binary: "CreditCard", "MainConstructionKit", "AlterraHubFabStation";
- `FCS_AlterraHub.Buildables.AlterraHub::LoadAsset(4)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_AlterraHub.Buildables.AlterraHub::LoadAssetV2(4)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_AlterraHub.Buildables.AlterraHub::LoadPrefabAssetV2(4)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_AlterraHub.Buildables.AlterraHub::LoadSpriteAsset(3)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_AlterraHub.Buildables.AlterraHub::LoadV2Materials(0)` literals 4% — literals only in binary: "fcsalterrahubbundle", "fcs01_BP", "fcs01_BaseColor_N", "fcs01_BaseColor_S", "fcs01_BS";
- `FCS_AlterraHub.Buildables.AlterraHub::ReplaceShadersV2(1)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BTD", "fcs01_BLEC", "fcs01_BDEC";
- `FCS_AlterraHub.Configuration.DebugCommands::CreateDummyAccount(1)` literals 31% — literals only in source: "Created account RyleyRobinson4546B with amount", "balance.", "Account already exist", "Parameters:", "Amount to put in account"; literals only in binary: "Created account RyleyRobinson4546B with amount ", " balance.", "Account already exist ", "Parameters: amount Amount to put in account";
- `FCS_AlterraHub.Configuration.DebugCommands::GiveCreditCommand(1)` literals 33% — literals only in source: "Parameters:"; literals only in binary: "Parameters: ";
- `FCS_AlterraHub.Configuration.DebugCommands::UnlockFCSItem(1)` literals 0% — literals only in source: "Parameters:"; literals only in binary: "Parameters: ";
- `FCS_AlterraHub.Configuration.Mod::get_SaveDataFilename` literals 0% — literals only in source: "SaveData.json"; literals only in binary: "AlterraHubSaveData.json";
- `FCS_AlterraHub.Configuration.Mod::GetSaveFileDirectory(0)` literals 0% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Configuration.Mod::LoadGamePlaySettings(0)` literals 50% — literals only in source: "Finished loading Game Play Settings :"; literals only in binary: "Finished loading Game Play Settings : ";
- `FCS_AlterraHub.Configuration.Mod::Save(0)` literals 57% — literals only in source: "Saving device:"; literals only in binary: "AlterraHub", "Saving device: ";
- `FCS_AlterraHub.Configuration.Mod::SaveGamePlaySettings(0)` literals 50% — literals only in source: "Error:", "| StackTrace:"; literals only in binary: "Error: ", " | StackTrace: ";
- `FCS_AlterraHub.DataCollectors.PatreonCollector::GetDataAsync(1)` literals 67% — literals only in source: "Bearer "; literals only in binary: "Bearer a-MV8cgqaGxL7StA8jmRRCHtc1TrjqnKmw9BkPIZ_yY";
- `FCS_AlterraHub.Extensions.MaterialExtensions::PrintAllMarmosetUBERShaderProperties(1)` literals 84% — literals only in source: "Property"; literals only in binary: "Property {0} {1}", "Property _VrFadeMask ", "Property _MainTex ", "Property _BumpMap ", "Property _SpecTex ";
- `FCS_AlterraHub.Helpers.AssetHelper::Asset(1)` literals 11% — literals only in source: "Both", "and", "are empty", "is empty"; literals only in binary: "Both ModDirLocation and modBundleName are empty", "ModDirLocation", "modBundleName", " is empty";
- `FCS_AlterraHub.Helpers.AssetHelper::Asset(2)` literals 20% — literals only in source: "Both", "and", "are empty", "is empty"; literals only in binary: "Both modDirName and modBundleName are empty", "modDirName", "modBundleName", " is empty";
- `FCS_AlterraHub.Helpers.EncodeDecode::Decrypt(1)#overload1` literals 0% — literals only in binary: "ouiveyxaqtd";
- `FCS_AlterraHub.Helpers.EncodeDecode::Encrypt(1)#overload1` literals 0% — literals only in binary: "ouiveyxaqtd";
- `FCS_AlterraHub.Helpers.GameObjectHelpers::FindGameObject(3)` literals 0% — literals only in source: "Message:", "StackTrace:", "while trying to find:", "Failed to find GameObject with the name:"; literals only in binary: "searchOption", "Message: ", " StackTrace: ", " while trying to find: ", "Failed to find GameObject with the name: ";
- `FCS_AlterraHub.Helpers.GameObjectHelpers::FindGameObjects(3)` literals 0% — literals only in binary: "searchOption";
- `FCS_AlterraHub.Helpers.MaterialHelpers::ApplyColorMaskShader(7)` literals 75% — literals only in source: "[ApplyColorMaskShader] Material Name:", "|| Compare to:", "|| Result:", "|| Render:"; literals only in binary: "[ApplyColorMaskShader] Material Name: {0} || Compare to: {1}…";
- `FCS_AlterraHub.Helpers.MaterialHelpers::ApplyGlassShaderTemplate(6)` literals 60% — literals only in source: "[ApplyGlassShaderTemplate] Model was not found with the matc…"; literals only in binary: "[ApplyGlassShaderTemplate] Model was not found with the matc…";
- `FCS_AlterraHub.Helpers.MaterialHelpers::ApplyShaderToMaterial(3)` literals 0% — literals only in source: "Cannot find a shader by the name :"; literals only in binary: "Cannot find a shader by the name : ";
- `FCS_AlterraHub.Helpers.MaterialHelpers::GetIngameObjects(0)` literals 60% — literals only in source: "Aquarium glass result:", "Laterial Bubbles result:"; literals only in binary: "Aquarium glass result: ", "Laterial Bubbles result: ";
- `FCS_AlterraHub.Helpers.PlayerInteractionHelper::GivePlayerItem(1)` literals 0% — literals only in source: "Giving Player Item:"; literals only in binary: "Giving Player Item: ";
- `FCS_AlterraHub.Helpers.PlayerInteractionHelper::GivePlayerItem(2)` literals 0% — literals only in source: "Giving Player Item:"; literals only in binary: "Giving Player Item: ";
- `FCS_AlterraHub.Helpers.SpawnHelper::SpawnTechType(4)` literals 0% — literals only in source: "Spawning:"; literals only in binary: "Spawning: ";
- `FCS_AlterraHub.Helpers.StringHelpers::HandHoverPDAHelperEx(4)` literals 0% — literals only in source: ":"; literals only in binary: ": ";
- `FCS_AlterraHub.Helpers.StringHelpers::HandHoverPDAHelperEx(4)#overload1` literals 0% — literals only in source: ":"; literals only in binary: ": ";
- `FCS_AlterraHub.Helpers.UWEHelpers::ConsumeIngredientsFor(2)` literals 33% — literals only in source: "Failed to pull item", "from storage container"; literals only in binary: "Failed to pull item ", " from storage container";
- `FCS_AlterraHub.Helpers.WorldHelpers::CheckIfInRange(3)#overload1` literals 20% — literals only in source: "Base Returned:", ","; literals only in binary: "Base Returned: ", ", ";
- `FCS_AlterraHub.Helpers.WorldHelpers::GetGameTimeFormat(0)` literals 67% — literals only in binary: " ";
- `FCS_AlterraHub.Managers.PortManager::FindPort(1)#overload1` literals 60% — literals only in source: "Checking:"; literals only in binary: "Checking: ";
- `FCS_AlterraHub.Model.EatableEntities::Create(2)` literals 0% — literals only in source: "Food was null. Could not create"; literals only in binary: "Food was null. Could not create EatableEntities";
- `FCS_AlterraHub.Model.FCSFridge::ContainerOnRemoveItem(1)` literals 50% — literals only in source: "ContainerOnRemoveItem Called"; literals only in binary: "ContainerOnRemoveItem Called ";
- `FCS_AlterraHub.Model.FCSFridge::Initialize(1)` literals 0% — literals only in binary: "AttemptDecay";
- `FCS_AlterraHub.Model.FCSFridge::LoadSave(1)` literals 60% — literals only in source: "Adding entity"; literals only in binary: "Adding entity ";
- `FCS_AlterraHub.Model.FCSFridge::RemoveItem(2)` literals 33% — literals only in source: "RemoveItem Called"; literals only in binary: "RemoveItem Called ";
- `FCS_AlterraHub.Model.FCSFridge::RemoveItemFromContainer(1)` literals 0% — literals only in source: "RemoveItemFromContainer Called"; literals only in binary: "RemoveItemFromContainer Called ";
- `FCS_AlterraHub.Model.FCSGrowingPlant::Initialize(4)` literals 0% — literals only in source: "Setting minScale:", "|| TechType:", "|| bounds", "|| Get Minscale:"; literals only in binary: "Setting minScale: {0} || TechType: {1} || bounds {2} || Get …";
- `FCS_AlterraHub.Model.FCSGrowingPlant::SpawnGrownModel(0)` literals 43% — literals only in source: "Adding", "to samples"; literals only in binary: "Adding ", " to samples";
- `FCS_AlterraHub.Model.FCSMessageBox::Show(3)` literals 0% — literals only in source: "MessageBox Message:"; literals only in binary: "button", "MessageBox Message: ";
- `FCS_AlterraHub.Model.GUI.EquipmentConfiguration::AddNewSlots(0)` literals 0% — literals only in source: "Adding slot"; literals only in binary: "Adding slot ";
- `FCS_AlterraHub.Model.IngredientItem::Initialize(0)` literals 67% — literals only in binary: "CheckIfAvailable";
- `FCS_AlterraHub.Model.UpgradeFunction::ToggleUpdate(0)` literals 60% — literals only in source: "has been"; literals only in binary: " has been ";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Buildable.AlterraHubDepotPatcher::Register(0)` literals 75% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::get_DepotName` literals 0% — literals only in source: ": Depot"; literals only in binary: " : Depot";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::OnHandHover(1)` literals 0% — literals only in source: "UnitID:", "| Depot Name:"; literals only in binary: "UnitID: ", " | Depot Name: ";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::OnLoadItemsGrid(1)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Mono.AlterraHubDepotController::Start(0)` literals 0% — literals only in binary: "AHD", "AlterraHub";
- `FCS_AlterraHub.Mods.AlterraHubDepot.Spawnable.FCSDataBoxSpawnable::GetGameObject(0)` literals 50% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Buildables.DronePortPadHubNewPatcher::get_DiscoverMessage` literals 0% — literals only in source: "Unlocked!"; literals only in binary: " Unlocked!";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AlterraFabricatorStationController::OnGamePlaySettingsLoaded(1)` literals 0% — literals only in source: "On Game Play Settings Loaded"; literals only in binary: "On Game Play Settings Loaded ", "TryShip";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AlterraFabricatorStationController::TryShip(0)` literals 0% — literals only in binary: " ";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AlterraFabricatorStationController::TurnOnLights(0)` literals 0% — literals only in binary: "fcs01_BDEC", "fcs01_BLEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AlterraFabricatorStationController::UnlockSecurityDoors(0)` literals 0% — literals only in binary: "CheckIfSecurityDoorCanUnlock";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AntennaController::Initialize(1)` literals 88% — literals only in binary: "UpdateScreen";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AntennaController::IsPinValid(0)` literals 0% — literals only in binary: "1993";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.AntennaController::UpdateScreen(0)` literals 80% — literals only in binary: "UpdateScreen";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::CloseDoors(0)#overload1` literals 0% — literals only in source: "Closing", "doors:"; literals only in binary: "Closing ", " doors:";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::FindHubDepot(2)` literals 67% — literals only in binary: "AHD";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::GetIsFull(0)` literals 0% — literals only in binary: "AHD";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::HasDepot(0)` literals 0% — literals only in binary: "AHD";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::HasRoomFor(1)` literals 0% — literals only in binary: "AHD";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::Initialize(0)` literals 62% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::Offload(1)` literals 0% — literals only in binary: " ";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.AlterraDronePortController::Start(0)` literals 0% — literals only in binary: "DPP", "AlterraHub";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.DroneController::Initialize(0)` literals 75% — literals only in binary: "fcs01_BDEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.DroneController::LoadData(0)` literals 33% — literals only in source: "Data found:", "Found Destination:", "Setting State:"; literals only in binary: "Data found: ", "Found Destination: ", "Setting State: ";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.ThrusterController::Start(0)` literals 67% — literals only in binary: "UpdateState";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.PowercellSlot::GetText(1)` literals 67% — literals only in source: "{0}\n{1}";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.SecurityGateController::Lock(0)` literals 0% — literals only in binary: "fcs01_BDEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.SecurityGateController::Unlock(1)` literals 0% — literals only in binary: "fcs01_BDEC";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.AlterraStationSpawnable::GetGameObject(0)` literals 50% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Spawnables.AlterraTransportDroneSpawnable::GetGameObject(0)` literals 50% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.FCSDataBox.Mono.FCSDataBoxController::CheckIfUnlocked(0)` literals 0% — literals only in binary: "CheckIfUnlocked";
- `FCS_AlterraHub.Mods.FCSDataBox.Mono.FCSDataBoxController::Start(0)` literals 0% — literals only in binary: "CheckIfUnlocked";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.BaseTeleportItem::Awake(0)` literals 50% — literals only in source: "Trying to teleport to base:"; literals only in binary: "Trying to teleport to base: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.AlterraHubDepotItemController::Initialize(3)` literals 20% — literals only in source: "Name:", "Status:"; literals only in binary: "Name: ", "\nStatus: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.AlterraHubDepotItemController::Refresh(0)` literals 20% — literals only in source: "Name:", "Status:"; literals only in binary: "Name: ", "\nStatus: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.AlterraHubReturnItemController::Initialize(2)` literals 33% — literals only in source: "Item:"; literals only in binary: "Item: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs.DestinationDialogController::RefreshAlterraHubDepotList(0)` literals 0% — literals only in binary: "DPP";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::LoadStore(0)` literals 60% — literals only in source: "Trying to add Store Item"; literals only in binary: "Trying to add Store Item  ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::OpenEncyclopedia(1)` literals 0% — literals only in source: "AlterraHub PDA doesn't have any entry for"; literals only in binary: "AlterraHub PDA doesn't have any entry for ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::OpenEncyclopedia(1)#overload1` literals 0% — literals only in source: "AlterraHub PDA doesn't have any entry for"; literals only in binary: "AlterraHub PDA doesn't have any entry for ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::SetCurrentBaseInfoText(1)` literals 0% — literals only in source: "Current Base :"; literals only in binary: "Current Base : ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.FCSPDAController::UpdateDisplay(0)` literals 33% — literals only in source: "|"; literals only in binary: " | ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems.EncyclopediaTabController::Expand(1)` literals 33% — literals only in source: "has no object!"; literals only in binary: " has no object!";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems.EncyclopediaTabController::OpenEntry(1)` literals 0% — literals only in source: "Failed to find a treenode with techtype:"; literals only in binary: "Failed to find a treenode with techtype: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems.EncyclopediaTabController::OpenEntry(1)#overload1` literals 0% — literals only in source: "Failed to find a treenode with techtype:"; literals only in binary: "Failed to find a treenode with techtype: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems.StoreItem::ToString(0)` literals 0% — literals only in source: "Store Item:"; literals only in binary: "Store Item: ";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ShipmentTracker::Initialize(2)` literals 75% — literals only in binary: "UpdateCheck";
- `FCS_AlterraHub.Mods.FCSPDA.Mono.ShipmentTracker::UpdateCheck(0)` literals 25% — literals only in source: "Order:", ": Destination:", "Status:"; literals only in binary: "Order: ", ": Destination: ", " Status: ";
- `FCS_AlterraHub.Mods.OreConsumer.Buildable.OreConsumerPatcher::GetGameObject(0)` literals 75% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::AddItemToContainer(1)` literals 0% — literals only in source: "Message:", "|| StackTrace:"; literals only in binary: "Message: ", " || StackTrace: ";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::Start(0)` literals 0% — literals only in binary: "UpdateAnimation", "OC", "AlterraHub";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerController::UpdateVisibleElements(0)` literals 0% — literals only in binary: "fcs01_BDEC";
- `FCS_AlterraHub.Mods.OreConsumer.Mono.OreConsumerDisplay::FindAllComponents(0)` literals 0% — literals only in source: "Message:", "|| StackTrace:"; literals only in binary: "Message: ", " || StackTrace: ";
- `FCS_AlterraHub.Mods.PatreonStatue.Buildable.PatreonStatuePatcher::.ctor(0)` literals 0% — literals only in binary: "FCS_PatreonStatue";
- `FCS_AlterraHub.Mods.PatreonStatue.Buildable.PatreonStatuePatcher::GetGameObject(0)` literals 75% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Mods.PatreonStatue.Mono.PatreonStatueController::GetPatreonData(0)` literals 0% — literals only in binary: "GetPatreonData";
- `FCS_AlterraHub.Mods.PatreonStatue.Mono.PatreonStatueController::Initialize(0)` literals 57% — literals only in binary: "fcs01_BP", "fcs01_BLEC", "fcs01_BDEC";
- `FCS_AlterraHub.Mods.PatreonStatue.Mono.PatreonStatueController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_AlterraHub.Mods.PatreonStatue.Mono.PatreonStatueController::Start(0)` literals 0% — literals only in binary: "AHD", "AlterraHub", "GetPatreonData";
- `FCS_AlterraHub.Mono.BaseManager::AddItemToNetwork(2)` literals 0% — literals only in source: "Trying to add item to network:", "|"; literals only in binary: "Trying to add item to network: ", " | ";
- `FCS_AlterraHub.Mono.BaseManager::AddItemToNetwork(3)` literals 8% — literals only in source: "Trying to add item to network:", "|", "Added item", "to base rack", "to locker"; literals only in binary: "Trying to add item to network: ", " | ", "Added item ", " to base rack ", " to locker ";
- `FCS_AlterraHub.Mono.BaseManager::ConsumeIngredientsFor(1)` literals 33% — literals only in source: "Failed to pull item", "from TakeItem()"; literals only in binary: "Failed to pull item ", " from TakeItem()";
- `FCS_AlterraHub.Mono.BaseManager::CreateNewManager(1)` literals 50% — literals only in source: "Created new base manager with ID"; literals only in binary: "Created new base manager with ID ";
- `FCS_AlterraHub.Mono.BaseManager::FindManagerByFriendlyID(1)` literals 0% — literals only in source: "Found Base:", "with id:"; literals only in binary: "Found Base: ", " with id: ";
- `FCS_AlterraHub.Mono.BaseManager::GetDefaultName(0)` literals 20% — literals only in source: "Cyclops", "Base"; literals only in binary: "Base ", "Cyclops ";
- `FCS_AlterraHub.Mono.BaseManager::TrackFcsStorage(1)` literals 0% — literals only in source: "Failed to add", "at", "because ItemsContainer returned null"; literals only in binary: "Failed to add ", " at ", " because ItemsContainer returned null";
- `FCS_AlterraHub.Mono.ColorItemButton::OnPointerClick(1)` literals 33% — literals only in source: "Clicked Button:"; literals only in binary: "Clicked Button: ";
- `FCS_AlterraHub.Mono.Controllers.NameController::SetCurrentName(1)` literals 0% — literals only in source: "Setting unit name to :"; literals only in binary: "Setting unit name to : ";
- `FCS_AlterraHub.Mono.CustomToggle::OnPointerClick(1)` literals 0% — literals only in source: "Clicked Button:"; literals only in binary: "Clicked Button: ";
- `FCS_AlterraHub.Mono.DSSVehicleDockingManager::TryExtractItems(0)` literals 67% — literals only in source: "Extracting items from", "storage..."; literals only in binary: "Extracting items from ", " storage...";
- `FCS_AlterraHub.Mono.FCSButton::FindButton(0)` literals 0% — literals only in source: "Failed to find Button/Toggle on object", "for FCSButton."; literals only in binary: "Failed to find Button/Toggle on object ", " for FCSButton.";
- `FCS_AlterraHub.Mono.FCSMultiClickButton::FindButton(0)` literals 0% — literals only in binary: "checkMouseDoubleClick";
- `FCS_AlterraHub.Mono.InterfaceButton::OnPointerClick(1)` literals 50% — literals only in source: "Clicked Button:"; literals only in binary: "Clicked Button: ";
- `FCS_AlterraHub.Mono.InterfaceHelpers::CreateButton(9)` literals 0% — literals only in source: "GameObject for button", "is null"; literals only in binary: "GameObject for button ", " is null";
- `FCS_AlterraHub.Mono.InterfaceHelpers::FindGameObject(3)` literals 50% — literals only in source: "A component cant be found.\nMissing Component:"; literals only in binary: "A component cant be found.\nMissing Component: ";
- `FCS_AlterraHub.Mono.InterfaceHelpers::FindGameObject(3)#overload1` literals 0% — literals only in source: "cannot be found"; literals only in binary: " cannot be found";
- `FCS_AlterraHub.Mono.InterfaceHelpers::FindObjectRecursion(2)` literals 71% — literals only in source: "Found:"; literals only in binary: "Found: ";
- `FCS_AlterraHub.Objects.Vec4::ToString(0)` literals 0% — literals only in source: "R:", "||G:", "||B:", "||A:"; literals only in binary: "R:{0}||G:{1}||B:{2}||A:{3}";
- `FCS_AlterraHub.Patches.MissionHUD::ShowNewMessagePopUp(1)` literals 33% — literals only in source: "Message from"; literals only in binary: "Message from ";
- `FCS_AlterraHub.Patches.OreConsumerHUD::UpdateScreen(0)` literals 60% — literals only in binary: "{0}: {1}", ": ";
- `FCS_AlterraHub.Patches.Player_Patches::MoveFcsPdaIntoPosition(1)` literals 50% — literals only in binary: "AlterraHub";
- `FCS_AlterraHub.Patches.SubRoot_Awake::Postfix(1)` literals 67% — literals only in binary: "Awake Called on ";
- `FCS_AlterraHub.QPatch::Patch(0)` literals 52% — literals only in source: "Ency_", "EncyDesc_", "Started patching. Version:"; literals only in binary: "AlterraHub", "fcsalterrahubbundle", "Ency_AlterraHubDepot", "AlterraHub Depot", "EncyDesc_AlterraHubDepot";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::BaseManagerSetup(1)` literals 0% — literals only in source: "Device:", "in mod pack", "has a LargeWorldEntity applied and should be removed!", "Failed to Setup the Base Manager for device", "with prefab id"; literals only in binary: "Device: ", " in mod pack ", " has a LargeWorldEntity applied and should be removed!", "Failed to Setup the Base Manager for device ", " with prefab id ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::BaseManagerSetup(1)#overload1` literals 0% — literals only in source: "Failed to Setup the Base Manager for TechLight"; literals only in binary: "Failed to Setup the Base Manager for TechLight ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::RegisterBase(1)` literals 20% — literals only in source: "Attempting to Register:", "Registering Device:"; literals only in binary: "Attempting to Register: ", "Registering Device: ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::RegisterDevice(3)` literals 71% — literals only in source: "Registering Device:"; literals only in binary: "Registering Device: ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::RegisterEncyclopediaEntries(1)` literals 41% — literals only in source: "Failed to located audio path:", "for entry", "Registering entry", "Failed to Parse TechType", "to unlock Ency entry:"; literals only in binary: "Failed to located audio path: ", " for entry ", "Registering entry ", "Failed to Parse TechType ", " to unlock Ency entry: ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::RegisterEncyclopediaEntry(1)` literals 50% — literals only in source: "No encyclopedia file found for mod pack", "Failed to find"; literals only in binary: "No encyclopedia file found for mod pack ", "Failed to find ";
- `FCS_AlterraHub.Registration.FCSAlterraHubService::RegisterModPack(3)` literals 0% — literals only in source: "Failed to register mod", "because mod is empty", "because assembly is null", "Started patching", "Version:"; literals only in binary: "Failed to register mod ", " because mod is empty", " because assembly is null", "Started patching ", " Version: ";
- `FCS_AlterraHub.Structs.EncyclopediaEntryData::ToString(0)` literals 0% — literals only in source: "Title:", "| Tab Title:"; literals only in binary: "Title: ", " | Tab Title: ";
- `FCS_AlterraHub.Systems.CardSystem::AddFinances(1)` literals 33% — literals only in source: "[AddFinances]:"; literals only in binary: "[AddFinances]: ";
- `FCS_AlterraHub.Systems.CardSystem::Load(1)` literals 60% — literals only in source: "Account already loaded. Canceling load operation for", "Alterra account loaded for player"; literals only in binary: "Account already loaded. Canceling load operation for ", "Alterra account loaded for player ";
- `FCS_AlterraHub.Systems.CardSystem::SaveDetails(0)` literals 0% — literals only in source: "Attempting to save account details"; literals only in binary: "Attempting to save account details ";
- `FCS_AlterraHub.Systems.VoiceNotificationSystem::Start(0)` literals 0% — literals only in binary: "CheckPendingMessages";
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

