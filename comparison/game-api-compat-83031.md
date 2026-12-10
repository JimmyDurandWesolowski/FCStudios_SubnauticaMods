# Game API compatibility

Game Managed dir: `<game>/Subnautica_Data/Managed`

## Summary

| Mod | Game refs checked | Missing types | Missing members | Broken Harmony targets |
|---|---|---|---|---|
| FCS_AlterraHub | 1199 | 23 | 46 | 1 |
| FCS_EnergySolutions | 511 | 3 | 13 | 0 |
| FCS_HomeSolutions | 757 | 9 | 21 | 0 |
| FCS_LifeSupportSolutions | 254 | 3 | 4 | 0 |
| FCS_ProductionSolutions | 544 | 7 | 15 | 0 |
| FCS_StorageSolutions | 235 | 3 | 7 | 1 |

## FCS_AlterraHub

Checked 1199 references into game/Unity assemblies.

### Missing types (23)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `CachedEnumString`1  [Assembly-CSharp]`
- `CraftData/TechData  [Assembly-CSharp]`
- `FMOD.Channel  [Assembly-CSharp-firstpass]`
- `FMOD.MODE  [Assembly-CSharp-firstpass]`
- `FMOD.RESULT  [Assembly-CSharp-firstpass]`
- `FMOD.Sound  [Assembly-CSharp-firstpass]`
- `IIngredient  [Assembly-CSharp]`
- `Oculus.Newtonsoft.Json.Formatting  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonConvert  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonConverter  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonIgnoreAttribute  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonReader  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonSerializer  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonSerializerSettings  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonTextWriter  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonWriter  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.MissingMemberHandling  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.NullValueHandling  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.Serialization.ErrorContext  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.Serialization.ErrorEventArgs  [Newtonsoft.Json]`

### Missing members (46)

- `Atlas/Sprite SpriteManager::get_defaultSprite()` — used by IngredientItem.Reset
- `Atlas/Sprite SpriteManager::Get(SpriteManager/Group,System.String)` — used by PingMapIcon_Patch.Prefix, PowercellSlot.OnHandClick
- `Atlas/Sprite SpriteManager::Get(TechType)` — used by CartItem.Start, FCSGuiToggle.Reset, FCSGuiToggle.Set, IngredientItem.Set, ShipmentTracker.Initialize, StorageInventoryButton.Reset (+4)
- `DeferredSpawner/Task DeferredSpawner::InstantiateAsync(UnityEngine.GameObject,UnityEngine.Vector3,UnityEngine.Quaternion,System.Boolean,System.Boolean)` — used by <SpawnPrefabByClassID>d__3.MoveNext, <SpawnUWEPrefab>d__4.MoveNext, <SpawnUWEPrefab>d__5.MoveNext
- `Language Language::main` — used by <>c.<InitializeFilters>b__7_1, <>c.<InitializeFilters>b__7_3, AlterraHub.GetLanguage, AlterraHub.InventoryFull, AlterraHub.NotEmpty, AlterraHub.Submit (+34)
- `Pickupable Pickupable::Pickup(System.Boolean)` — used by AsyncExtensions.ToInventoryItemLegacy, BaseManager.PerformOperations
- `PrefabSpawn Player::pdaSpawn` — used by <>c__DisplayClass20_0.<CreateFcsPda>b__0, <CreateFcsPda>d__20.MoveNext
- `System.Boolean EndCreditsManager::fadeLogo` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Boolean LiveMixinData::explodeOnDestroy` — used by CustomLiveMixinData.Get, UniqueLiveMixinData.Create
- `System.Boolean PDA::Open(PDATab,UnityEngine.Transform,PDA/OnClose,System.Single)` — used by DSSVehicleDockingManager.OpenContainer, DumpContainer.OpenStorage, DumpContainerSimplified.OpenStorage, EquipmentConfiguration.RefreshPDA, FCSPDAController.Deactivated
- `System.Boolean PDAEncyclopedia/EntryData::timeCapsule` — used by EncyclopediaTabController.Add, FCSAlterraHubService.RegisterEncyclopediaEntries
- `System.Boolean PlatformUtils::get_isPS4Platform()` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Collections.Generic.Dictionary`2<TechType,CraftData/TechData> CraftData::techData` — used by WorldHelpers.IsItemUnlocked
- `System.Collections.Generic.Dictionary`2<TechType,TechType> CraftData::cookedCreatureList` — used by BaseManager.IsAllowedToAdd
- `System.Int32 EndCreditsManager::scrollMaxValue` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Single EndCreditsManager::secondsUntilScrollComplete` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Single EndCreditsManager::startFadeTime` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Single LiveMixin::initialHealth` — used by ElectricalBox.Fix, ElectricalBox.MakeDirty, SecurityGateController.Lock
- `System.Single Ocean::GetDepthOf(UnityEngine.GameObject)` — used by OreConsumerController.GetDepth, WorldHelpers.GetDepth
- `System.Single Ocean::GetOceanLevel()` — used by WorldHelpers.GetOceanDepth
- `System.String EndCreditsManager::ps4CreditsCenter` — used by EndCreditsManager_Start_Patch.Prefix
- `System.String EndCreditsManager::ps4CreditsLeft` — used by EndCreditsManager_Start_Patch.Prefix
- `System.String EndCreditsManager::ps4CreditsRight` — used by EndCreditsManager_Start_Patch.Prefix
- `System.Void DeferredSpawner::ReturnTask(DeferredSpawner/Task)` — used by <SpawnPrefabByClassID>d__3.MoveNext, <SpawnUWEPrefab>d__4.MoveNext, <SpawnUWEPrefab>d__5.MoveNext
- `System.Void FMOD_CustomEmitter::Stop()` — used by AudioManager.StopAudio, ThrusterController.ChangeThrusterState
- `System.Void HandReticle::SetInteractText(System.String,System.String,System.Boolean,System.Boolean,System.Boolean)` — used by PowercellSlot.OnHandHover
- `System.Void HandReticle::SetInteractText(System.String,System.String)` — used by DoorController.OnHandHover, OnScreenButton.Update
- `System.Void HandReticle::SetInteractText(System.String)` — used by CinematicLadderController.OnHandHover, DoorController.OnHandHover, LadderController.OnHandHover, OnScreenButton.Update, PowercellSlot.OnHandHover, SecurityScreenController.OnPointerHover
- `System.Void HandReticle::SetInteractTextRaw(System.String,System.String)` — used by CustomInputField.Update, ElectricalBox.OnHandHover, OnScreenButton.Update, SearchField.Update, SecurityGateController.OnHandHover, StringHelpers.HandHoverPDAHelper (+1)
- `System.Void HandReticle::SetUseTextRaw(System.String,System.String)` — used by OnScreenButton.Update
- `System.Void Subtitles::Add(System.String,System.Object[])` — used by VoiceNotificationSystem.ShowSubtitle
- `System.Void TooltipFactory::BuildTech(TechType,System.Boolean,System.String&,System.Collections.Generic.List`1<TooltipIcon>)` — used by FCSToolTip.GetTooltip
- `System.Void uGUI_Icon::set_sprite(Atlas/Sprite)` — used by CartItem.Start, FCSGuiToggle.Reset, FCSGuiToggle.Set, ImageSelectorItem_uGUI.Initialize, IngredientItem.Reset, IngredientItem.Set (+8)
- `System.Void uGUI_ItemSelector::Initialize(IItemSelectorManager,Atlas/Sprite,System.Collections.Generic.List`1<IItemsContainer>)` — used by PowercellSlot.OnHandClick
- `UnityEngine.GameObject CraftData::GetPrefabForTechType(TechType,System.Boolean)` — used by AlterraDronePortController.SpawnDrone, AsyncExtensions.ToInventoryItemLegacy, SpawnHelper.SpawnTechType
- `UnityEngine.GameObject CraftData::InstantiateFromPrefab(TechType,System.Boolean)` — used by AsyncExtensions.ToPickupable
- `UnityEngine.GameObject DeferredSpawner/Task::result` — used by <SpawnPrefabByClassID>d__3.MoveNext, <SpawnUWEPrefab>d__4.MoveNext, <SpawnUWEPrefab>d__5.MoveNext
- `UnityEngine.GameObject GrowingPlant::grownModelPrefab` — used by FCSGrowingPlant.Initialize
- `UnityEngine.GameObject PDA::screen` — used by FCSPDAController.FindPDA, FCSPDAController.SetRequiredParametersToOpenPDA
- `UnityEngine.UI.Text EndCreditsManager::centerText` — used by EndCreditsManager_Start_Patch.Prefix
- `UnityEngine.UI.Text EndCreditsManager::leftText` — used by EndCreditsManager_Start_Patch.Prefix
- `UnityEngine.UI.Text EndCreditsManager::rightText` — used by EndCreditsManager_Start_Patch.Prefix
- `UnityEngine.UI.Text uGUI_ListEntry::text` — used by AlterraHub.AddComponentsToEncyclopediaEntry
- `UnityEngine.UI.Text uGUI_PowerIndicator::text` — used by FCSHUD.Move
- `UnityEngine.Vector3 EndCreditsManager::goToPos` — used by EndCreditsManager_Start_Patch.Prefix
- `Vector2int CraftData::GetItemSize(TechType)` — used by AlterraHubDepotController.OnButtonClick, CheckOutPopupDialogWindow.MakePurchase, FCSFridge.RemoveItem, FCSPDAController.GetSizes, TechDataHelpers.GetItemSize

### Harmony patch targets not found (1)

- `FCS_AlterraHub.Patches.Constructable_Deconstruct_Patch` → `Constructable.Deconstruct` not found

## FCS_EnergySolutions

Checked 511 references into game/Unity assemblies.

### Missing types (3)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`

### Missing members (13)

- `Atlas/Sprite SpriteManager::Get(TechType)` — used by AlterraGenDisplayManager.OnLoadItemsGrid
- `Language Language::main` — used by <AddPlatform>d__70.MoveNext, AlterraGenBuildable.Active, AlterraGenBuildable.BatteryPercentageLBL, AlterraGenBuildable.BreakerStateLBL, AlterraGenBuildable.InActive, AlterraGenBuildable.ItemCounterFormat (+10)
- `System.Single Ocean::GetDepthOf(UnityEngine.GameObject)` — used by AlterraSolarClusterPowerManager.GetDepthScalar, JetStreamT242Controller.GetDepth
- `System.Void FMOD_CustomEmitter::Stop()` — used by PowerStorageController.OnConstructedChanged
- `System.Void HandReticle::SetInteractText(System.String)` — used by ScreenTrigger.OnPointerHover
- `System.Void HandReticle::SetInteractTextRaw(System.String,System.String)` — used by WindSurferPowerController.OnHandHover
- `System.Void Player::SetCurrentSub(SubRoot)` — used by InteriorTrigger.OnTriggerEnter, InteriorTrigger.OnTriggerExit
- `System.Void uGUI_Icon::set_sprite(Atlas/Sprite)` — used by AlterraGenDisplayManager.OnLoadItemsGrid
- `UnityEngine.GameObject CraftData::GetPrefabForTechType(TechType,System.Boolean)` — used by AlterraGenBuildable.GetGameObject, AlterraSolarClusterBuildable.GetGameObject, JetStreamT242Patcher.GetGameObject, PowerStoragePatcher.GetGameObject, TelepowerPylonBuildable.GetGameObject, WindSurferOperatorBuildable.GetGameObject
- `UnityEngine.RectTransform uGUI_InputGroup::get_rt()` — used by ScreenTrigger.Update
- `UnityEngine.UI.Text Charger::uiUnpoweredText` — used by BatteryCharger.Initialize, PowercellCharger.Initialize
- `UnityEngine.UI.Text Charger/SlotDefinition::text` — used by BatteryCharger.Initialize, PowercellCharger.RefreshSlots
- `Vector2int CraftData::GetItemSize(TechType)` — used by AlterraGenPowerManager.GetMultiplier

### Harmony patch targets not found (0)


## FCS_HomeSolutions

Checked 757 references into game/Unity assemblies.

### Missing types (9)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `FMOD.Channel  [Assembly-CSharp-firstpass]`
- `FMOD.MODE  [Assembly-CSharp-firstpass]`
- `FMOD.RESULT  [Assembly-CSharp-firstpass]`
- `FMOD.Sound  [Assembly-CSharp-firstpass]`
- `FMOD.VECTOR  [Assembly-CSharp-firstpass]`
- `Oculus.Newtonsoft.Json.JsonConvert  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`

### Missing members (21)

- `Atlas/Sprite SpriteManager::Get(TechType)` — used by PeeperLoungeBarController.UpdateSelection, SeaBreezeDisplay.CreateFoodItem, TrashCollectorItem.UpdateItem
- `Language Language::main` — used by <>c.<OnLoadDisplay>b__26_1, AuxPatchers.GetLanguage, CabinetController.CanDeconstruct, DisplayScreenController.QueryTemperature, FCSElevatorController.OnHandHover, ItemButton.set_Type (+37)
- `System.Boolean Builder::CheckAsSubModule()` — used by OSubmarinHelper.UpdateAllowed_Postfix
- `System.Boolean CraftData::GetCraftTime(TechType,System.Single&)` — used by Cooker.GetCookingTime, CookerController.GetCookingTime
- `System.Boolean PDA::Open(PDATab,UnityEngine.Transform,PDA/OnClose,System.Single)` — used by FireExtinguisherRefuelerController.OnHandClick, MFFStorageManager.OpenStorage
- `System.Boolean uGUI::get_isLoading()` — used by PeeperLoungeBarController.OnConstructedChanged, PeeperLoungeBarController.Update
- `System.Collections.Generic.Dictionary`2<TechType,System.Single> CraftData::craftingTimes` — used by CookingQueue..ctor
- `System.Collections.Generic.Dictionary`2<TechType,TechType> CraftData::cookedCreatureList` — used by CookerController.GetCookingItemData, StoveController.GetAllowedTech, StoveController.GetCookingItemData
- `System.Int32 LayerID::get_Player()` — used by StairsController.GetFloorDistance
- `System.String CraftData::GetPickupSound(TechType)` — used by MFFStorageManager.GivePlayerBottle
- `System.String GameInput::GetBindingName(GameInput/Button,GameInput/BindingSet,System.Boolean)` — used by CurtainController.OverrideCustomUseText, FCSElevatorController.OnHandHover, LedLightController.OnHandHover, PaintToolController.CreateCustomUseMessage, RugController.OverrideCustomUseText
- `System.Void FMOD_CustomEmitter::Stop()` — used by MiniFountainFilterController.ToggleEffectsAndSound, ReleaseEventPrefix_Patch.ReleaseEventPrefix, TeleportManager.CheckTeleportationComplete
- `System.Void HandReticle::SetInteractText(System.String)` — used by CabinetController.OnHandHover, DoorController.OnHandHover, ScreenController.OnPointerHover, ShowerController.OnHandHover, TrashReceptacleController.OnHandHover
- `System.Void HandReticle::SetInteractTextRaw(System.String,System.String)` — used by OnScreenButton.Update, TvVideoButton.OnPointerHover
- `System.Void Player::SetCurrentSub(SubRoot)` — used by TeleportManager.CheckTeleportationComplete
- `System.Void Subtitles::Add(System.String,System.Object[])` — used by PeeperLoungeBarController.PlayAudioTrack
- `System.Void uGUI_Icon::set_sprite(Atlas/Sprite)` — used by CurtainItem.Initialize, PeeperLoungeBarController.UpdateSelection, SeaBreezeDisplay.CreateFoodItem, TrashCollectorItem.UpdateItem
- `System.Void Vehicle::TeleportVehicle(UnityEngine.Vector3,UnityEngine.Quaternion)` — used by TeleportManager.SetWarpPosition
- `UnityEngine.GameObject CraftData::GetPrefabForTechType(TechType,System.Boolean)` — used by CrewBunkBedPatcher.GetGameObject, Sofa1Buildable.GetGameObject, SofaBase.CreateGameObject
- `UnityEngine.GameObject EnergyMixin::GetBattery()` — used by Recycler.Recycle
- `Vector2int CraftData::GetItemSize(TechType)` — used by FireExtinguisherRefuelerBuildable.GetGameObject

### Harmony patch targets not found (0)


## FCS_LifeSupportSolutions

Checked 254 references into game/Unity assemblies.

### Missing types (3)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`

### Missing members (4)

- `Language Language::main` — used by AuxPatchers.GetLanguage, AuxPatchers.NoInventorySpace, AuxPatchers.TakeMedKit
- `System.Void FMOD_CustomEmitter::Stop()` — used by AudioManager.StopMachineAudio, AudioManager.StopScanAudio
- `System.Void HandReticle::SetInteractTextRaw(System.String,System.String)` — used by BaseOxygenTankController.OnHandHover, MedKitDispenser.OnHandHover
- `Vector2int CraftData::GetItemSize(TechType)` — used by MiniMedBayContainer.RemoveSingleKit

### Harmony patch targets not found (0)


## FCS_ProductionSolutions

Checked 544 references into game/Unity assemblies.

### Missing types (7)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `CraftData/TechData  [Assembly-CSharp]`
- `HandReticle/Hand  [Assembly-CSharp]`
- `IIngredient  [Assembly-CSharp]`
- `Oculus.Newtonsoft.Json.JsonIgnoreAttribute  [Newtonsoft.Json]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`

### Missing members (15)

- `Atlas/Sprite SpriteManager::get_defaultSprite()` — used by SlotItemTab.Initialize
- `Atlas/Sprite SpriteManager::Get(TechType)` — used by AutoCrafterCrateController.SetIcon, DisplayManager.LoadKnownSamples, DNASampleItem.Set, DrillInventoryButton.RefreshIcon, FcsGlassCraftable.GetItemSprite, MatterAnalyzerController.OnStorageOnContainerAddItem (+7)
- `EquipmentType CraftData::GetEquipmentType(TechType)` — used by CrafterCraftingState.CheckIfInvalidEquipmentType, FCSDeepDrillerPowerHandler.CanBeStored
- `Language Language::main` — used by AutocrafterHUD.<GenerateCraftables>b__51_0, AuxPatchers.ClickToEdit, AuxPatchers.GetLanguage, AuxPatchers.InventoryFull, CrafterCraftingState._IsCraftRecipeFulfilledAdvanced, CrafterCraftingState._IsCraftRecipeFulfilledAdvanced1 (+16)
- `System.Boolean Builder::CheckAsSubModule()` — used by OSubmarinHelper.UpdateAllowed_Postfix
- `System.Collections.Generic.Dictionary`2<TechType,CraftData/TechData> CraftData::techData` — used by CrafterLogicHelper.IsItemUnlocked
- `System.Single Ocean::GetDepthOf(UnityEngine.GameObject)` — used by DrillSystem.GetDepth, FCSDeepDrillerPowerHandler.GetDepthScalar
- `System.String GameInput::GetBindingName(GameInput/Button,GameInput/BindingSet,System.Boolean)` — used by DrillSystem.OnHandHover, FCSDeepDrillerController.OnHandHover
- `System.Void FMOD_CustomEmitter::Stop()` — used by AudioManager.StopMachineAudio
- `System.Void HandReticle::SetInteractText(System.String,System.Boolean,HandReticle/Hand)` — used by FCSDeepDrillerSolarController.OnHandHover
- `System.Void HandReticle::SetInteractText(System.String,System.String,System.Boolean,System.Boolean,HandReticle/Hand)` — used by DrillSystem.OnHandHover, FCSDeepDrillerController.OnHandHover
- `System.Void uGUI_Icon::set_sprite(Atlas/Sprite)` — used by AutoCrafterCrateController.SetIcon, DisplayManager.LoadKnownSamples, DNASampleItem.Set, DrillInventoryButton.RefreshIcon, MatterAnalyzerController.OnStorageOnContainerAddItem, ReplicatorController.<LoadKnownSamples>b__26_0 (+7)
- `UnityEngine.GameObject CraftData::InstantiateFromPrefab(TechType,System.Boolean)` — used by FcsGlassCraftable.GetGameObject
- `UnityEngine.GameObject GrowingPlant::grownModelPrefab` — used by MatterAnalyzerStorage.AddItemToContainer, MatterAnalyzerStorage.GetPickPrefab
- `Vector2int CraftData::GetItemSize(TechType)` — used by <>c__DisplayClass51_0.<Initialize>b__1, <>c__DisplayClass51_0.<Initialize>b__3

### Harmony patch targets not found (0)


## FCS_StorageSolutions

Checked 235 references into game/Unity assemblies.

### Missing types (3)

- `Atlas  [Assembly-CSharp]`
- `Atlas/Sprite  [Assembly-CSharp]`
- `Oculus.Newtonsoft.Json.JsonPropertyAttribute  [Newtonsoft.Json]`

### Missing members (7)

- `Atlas/Sprite SpriteManager::get_defaultSprite()` — used by DSSItemDisplayController.Initialize, DSSItemDisplayController.Reset, FilterItems.Initialize
- `Atlas/Sprite SpriteManager::Get(TechType)` — used by DeviceItem.Reset, DeviceItem.Set, DSSInventoryItem.Reset, DSSInventoryItem.Set, DSSItemDisplayController.Refresh, FilterItems.Set (+2)
- `Language Language::main` — used by AuxPatchers.ContainerNotEmpty, AuxPatchers.GetLanguage, AuxPatchers.Submit, DeviceTransceiverDialog.<OnTransceiverGrid>b__19_0, DeviceTransceiverDialog.OnTransceiverGrid, DSSItemDisplayController.GetAdditionalString (+9)
- `System.Boolean PDA::Open(PDATab,UnityEngine.Transform,PDA/OnClose,System.Single)` — used by VehicleItemButton.OnPointerClick
- `System.Void HandReticle::SetInteractText(System.String)` — used by AlterraStorageController.OnHandHover, DSSServerController.OnHandHover
- `System.Void HandReticle::SetInteractTextRaw(System.String,System.String)` — used by DSSRackBase.OnHandHover
- `System.Void uGUI_Icon::set_sprite(Atlas/Sprite)` — used by DeviceItem.Reset, DeviceItem.Set, DSSInventoryItem.Reset, DSSInventoryItem.Set, DSSItemDisplayController.Initialize, DSSItemDisplayController.Refresh (+5)

### Harmony patch targets not found (1)

- `FCS_StorageSolutions.Patches.StorageContainerOnConstructedChangedPatcher` → `StorageContainer.OnConstructedChanged` not found

