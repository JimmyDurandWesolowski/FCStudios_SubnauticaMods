# FCS_StorageSolutions: decompiled vs GitHub source

- Source files compiled (per csproj): 59; decompiled files: 69
- Types: source 73, decompiled 73
- Members: source 1030, decompiled 1029

## Summary

| Check | Count |
|---|---|
| Types only in source | 0 |
| Types only in binary | 0 |
| Members only in source (shared types) | 1 |
| Members only in binary (shared types) | 0 |
| Method bodies compared | 564 |
| Bodies with identical fingerprint | 409 |
| Bodies whose calls differ | 31 |
| Bodies whose only difference is literals | 124 |

## Types only in source (0)

_none_

## Types only in binary (0)

_none_

## Members only in source (1)

- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.TransceiverData::.ctor(2)`

## Members only in binary (0)

_none_

## Bodies whose calls differ (lowest similarity first) (31)

- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.ItemDisplay.DSSItemDisplayController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.BaseListController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.TransceiverPageController::OnDestroy(0)` calls 33%, literals 100% — calls only in binary: `Remove`, `new Action`;
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::UpdateStorageCount(0)` calls 50%, literals 100% — calls only in binary: `GetValueOrDefault`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.ItemDisplay.DSSItemDisplayController::Start(0)` calls 50%, literals 0% — calls only in binary: `Combine`, `new Action`; literals only in binary: "DSS";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Spawnable.DSSServerSpawnable::.ctor(0)` calls 50%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Patches.Player_Update_Patch::Postfix(1)` calls 50%, literals 100% — calls only in source: `CleanDummyServers`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Spawnable.DSSTransceiver::.ctor(0)` calls 67%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::Start(0)` calls 75%, literals 40% — calls only in binary: `Combine`, `new Action`; literals only in source: "UNIT ID:"; literals only in binary: "DSS", "UNIT ID: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalController::Start(0)` calls 75%, literals 0% — calls only in binary: `Combine`, `new Action`; literals only in binary: "DTC";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.MoonPoolDialog::Initialize(2)` calls 78%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSInventoryItem::Set(2)` calls 80%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.FilterSettingDialog::Initialize(2)` calls 80%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.FilterDisplayItem::Initialize(1)` calls 83%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.CraftingPageController::Initialize(1)` calls 83%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.BaseListController::Initialize(2)` calls 85%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.TransceiverPageController::Initialize(1)` calls 85%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.FilterItems::Initialize(0)` calls 86%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalDisplayManager::FindAllComponents(0)` calls 87%, literals 100% — calls only in binary: `Combine`, `new Action`, `new Func`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DeviceTransceiverDialog::Initialize(0)` calls 88%, literals 94% — calls only in binary: `Combine`, `new Action`; literals only in binary: "DSS";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalController::Initialize(0)` calls 88%, literals 20% — calls only in binary: `Combine`; literals only in source: "[Terminal -", "] IPCMessage:"; literals only in binary: "fcs01_BP", "fcs01_BS", "[Terminal - ", "] IPCMessage: ", "fcs01_BDEC";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.MoonPoolPageController::Initialize(1)` calls 88%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::Initialize(0)` calls 89%, literals 67% — calls only in binary: `Combine`, `new Action`; literals only in binary: "fcs01_BO_Exterior", "fcs01_BDEC", "RefreshUI";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.RackConfigurationPageController::FindAllComponents(0)` calls 89%, literals 100% — calls only in binary: `Combine`, `new Action`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSSlotController::Initialize(5)` calls 90%, literals 100% — calls only in binary: `Combine`, `new Func`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.RackConfigurationPageController::Setup(1)` calls 90%, literals 100% — calls only in binary: `Combine`;
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSListItemController::Initialize(0)` calls 90%, literals 67% — calls only in binary: `Combine`; literals only in binary: "UpdateState";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.ItemDisplay.DSSItemDisplayController::Initialize(0)` calls 91%, literals 55% — calls only in binary: `Combine`, `new Func`; literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC", "Refresh", "UpdateScreenState";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.TransceiverPageController::OnTransceiverGrid(1)` calls 94%, literals 20% — calls only in source: `OrderBy`; literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";

## Bodies differing only in literals (124)

- `FCS_StorageSolutions.Configuration.AuxPatchers::AddFilter(0)` literals 0% — literals only in source: "_AddFilter"; literals only in binary: "ASS_AddFilter";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddFilterDesc(0)` literals 0% — literals only in source: "_AddFilterDesc"; literals only in binary: "ASS_AddFilterDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddItemToItemDisplay(0)` literals 0% — literals only in source: "_AddItemToItemDisplay"; literals only in binary: "ASS_AddItemToItemDisplay";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddItemToItemDisplayDesc(0)` literals 0% — literals only in source: "_AddItemToItemDisplayDesc"; literals only in binary: "ASS_AddItemToItemDisplayDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddItemToNetwork(0)` literals 0% — literals only in source: "_AddItemToNetwork"; literals only in binary: "ASS_AddItemToNetwork";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddItemToNetworkDesc(0)` literals 0% — literals only in source: "_AddItemToNetworkDesc"; literals only in binary: "ASS_AddItemToNetworkDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddServer(0)` literals 0% — literals only in source: "_AddServer"; literals only in binary: "ASS_AddServer";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AddToBlackList(0)` literals 0% — literals only in source: "_AddToBlackList"; literals only in binary: "ASS_AddToBlackList";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AllItemsNotAvailableToCraft(0)` literals 0% — literals only in source: "_AllItemsNotAvailableToCraft"; literals only in binary: "ASS_AllItemsNotAvailableToCraft";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AlterraStorageAmountFormat(2)` literals 0% — literals only in source: "_StorageAmountFormat"; literals only in binary: "ASS_StorageAmountFormat";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AlterraStorageDumpContainerTitle(0)` literals 0% — literals only in source: "_AlterraStorageDumpContainerTitle"; literals only in binary: "ASS_AlterraStorageDumpContainerTitle";
- `FCS_StorageSolutions.Configuration.AuxPatchers::AmountIsZero(1)` literals 0% — literals only in source: "_AmountIsZero"; literals only in binary: "ASS_AmountIsZero";
- `FCS_StorageSolutions.Configuration.AuxPatchers::CloseServerRack(0)` literals 0% — literals only in source: "_CloseServerRack"; literals only in binary: "ASS_CloseServerRack";
- `FCS_StorageSolutions.Configuration.AuxPatchers::CraftFormatted(1)` literals 0% — literals only in source: "_CraftFormatted"; literals only in binary: "ASS_CraftFormatted";
- `FCS_StorageSolutions.Configuration.AuxPatchers::CurrentBase(0)` literals 0% — literals only in source: "_CurrentBase"; literals only in binary: "ASS_CurrentBase";
- `FCS_StorageSolutions.Configuration.AuxPatchers::DiskConfigButtonInformation(0)` literals 0% — literals only in source: "_DiskConfigButton"; literals only in binary: "ASS_DiskConfigButton";
- `FCS_StorageSolutions.Configuration.AuxPatchers::DiskEjectButtonInformation(0)` literals 0% — literals only in source: "_DiskEjectButton"; literals only in binary: "ASS_DiskEjectButton";
- `FCS_StorageSolutions.Configuration.AuxPatchers::EnterAmount(0)` literals 0% — literals only in source: "_EnterAmount"; literals only in binary: "ASS_EnterAmount";
- `FCS_StorageSolutions.Configuration.AuxPatchers::FilterCategoryNameFormat(1)` literals 0% — literals only in source: "_FilterCategoryName"; literals only in binary: "ASS_FilterCategoryName";
- `FCS_StorageSolutions.Configuration.AuxPatchers::FilterItemNameFormat(1)` literals 0% — literals only in source: "_FilterItemName"; literals only in binary: "ASS_FilterItemName";
- `FCS_StorageSolutions.Configuration.AuxPatchers::Filters(0)` literals 0% — literals only in source: "_Filters"; literals only in binary: "ASS_Filters";
- `FCS_StorageSolutions.Configuration.AuxPatchers::FormattingMachineAddServerDesc(0)` literals 0% — literals only in source: "_AddServerDesc"; literals only in binary: "ASS_AddServerDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::GlobalNetwork(0)` literals 0% — literals only in source: "_GlobalNetwork"; literals only in binary: "ASS_GlobalNetwork";
- `FCS_StorageSolutions.Configuration.AuxPatchers::GlobalNetworkDesc(0)` literals 0% — literals only in source: "_GlobalNetworkDesc"; literals only in binary: "ASS_GlobalNetworkDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::IsFormatted(0)` literals 0% — literals only in source: "_IsFormatted"; literals only in binary: "ASS_IsFormatted";
- `FCS_StorageSolutions.Configuration.AuxPatchers::ItemDisplayResetDesc(0)` literals 0% — literals only in source: "_ItemDisplayResetDesc"; literals only in binary: "ASS_ItemDisplayResetDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::MaxTransceiverOperations(0)` literals 0% — literals only in source: "_MaxTransceiverOperations"; literals only in binary: "ASS_MaxTransceiverOperations";
- `FCS_StorageSolutions.Configuration.AuxPatchers::MoonpoolSettings(0)` literals 0% — literals only in source: "_MoonpoolSettings"; literals only in binary: "ASS_MoonpoolSettings";
- `FCS_StorageSolutions.Configuration.AuxPatchers::Multiplier(0)` literals 0% — literals only in source: "_Multiplier"; literals only in binary: "ASS_Multiplier";
- `FCS_StorageSolutions.Configuration.AuxPatchers::MultiplierDesc(0)` literals 0% — literals only in source: "_MultiplierDesc"; literals only in binary: "ASS_MultiplierDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::NoItemToTake(0)` literals 0% — literals only in source: "_NoItemToTake"; literals only in binary: "ASS_NoItemToTake";
- `FCS_StorageSolutions.Configuration.AuxPatchers::OpenAlterraStorage(0)` literals 0% — literals only in source: "_OpenAlterraStorage"; literals only in binary: "ASS_OpenAlterraStorage";
- `FCS_StorageSolutions.Configuration.AuxPatchers::OpenItemTransferUnit(0)` literals 0% — literals only in source: "_OpenItemTransferUnit"; literals only in binary: "ASS_OpenItemTransferUnit";
- `FCS_StorageSolutions.Configuration.AuxPatchers::OpenServerRack(0)` literals 0% — literals only in source: "_OpenServerRack"; literals only in binary: "ASS_OpenServerRack";
- `FCS_StorageSolutions.Configuration.AuxPatchers::PleaseSelectAnItemToCraft(0)` literals 0% — literals only in source: "_PleaseSelectAnItemToCraft"; literals only in binary: "ASS_PleaseSelectAnItemToCraft";
- `FCS_StorageSolutions.Configuration.AuxPatchers::PowerOnOff(0)` literals 0% — literals only in source: "_PowerButton"; literals only in binary: "ASS_PowerButton";
- `FCS_StorageSolutions.Configuration.AuxPatchers::RackCountFormat(1)` literals 0% — literals only in source: "_RackCountFormat"; literals only in binary: "ASS_RackCountFormat";
- `FCS_StorageSolutions.Configuration.AuxPatchers::RackNotEmpty(0)` literals 0% — literals only in source: "_RackNotEmpty"; literals only in binary: "ASS_RackNotEmpty";
- `FCS_StorageSolutions.Configuration.AuxPatchers::RemoteBase(0)` literals 0% — literals only in source: "_RemoteBase"; literals only in binary: "ASS_RemoteBase";
- `FCS_StorageSolutions.Configuration.AuxPatchers::Rename(0)` literals 0% — literals only in source: "_Rename"; literals only in binary: "ASS_Rename";
- `FCS_StorageSolutions.Configuration.AuxPatchers::RenameAlterraStorage(0)` literals 0% — literals only in source: "_RenameRemoteStorage"; literals only in binary: "ASS_RenameRemoteStorage";
- `FCS_StorageSolutions.Configuration.AuxPatchers::RenameDesc(0)` literals 0% — literals only in source: "_RenameDesc"; literals only in binary: "ASS_RenameDesc";
- `FCS_StorageSolutions.Configuration.AuxPatchers::Reset(0)` literals 0% — literals only in source: "_Reset"; literals only in binary: "ASS_Reset";
- `FCS_StorageSolutions.Configuration.AuxPatchers::SearchForItemsMessage(0)` literals 0% — literals only in source: "_SearchItem"; literals only in binary: "ASS_SearchItem";
- `FCS_StorageSolutions.Configuration.AuxPatchers::ServerCountFormat(1)` literals 0% — literals only in source: "_ServerCountFormat"; literals only in binary: "ASS_ServerCountFormat";
- `FCS_StorageSolutions.Configuration.AuxPatchers::TakeFormatted(1)` literals 0% — literals only in source: "_TakeFormat"; literals only in binary: "ASS_TakeFormat";
- `FCS_StorageSolutions.Configuration.AuxPatchers::TotalItemsFormat(2)` literals 0% — literals only in source: "_TotalItemFormat"; literals only in binary: "ASS_TotalItemFormat";
- `FCS_StorageSolutions.Configuration.AuxPatchers::TotalItemsFormat2(1)` literals 0% — literals only in source: "_TotalItemFormat2"; literals only in binary: "ASS_TotalItemFormat2";
- `FCS_StorageSolutions.Configuration.AuxPatchers::TransceiversCantFilter(0)` literals 0% — literals only in source: "_TransceiversCantFilter"; literals only in binary: "ASS_TransceiversCantFilter";
- `FCS_StorageSolutions.Configuration.Mod::get_AlterraStorageKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "AlterraStorage_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSAntennaKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSAntenna_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSFloorServerRackKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSFloorServerRack_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSFormattingStationKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSFormattingStation_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSItemDisplayKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSItemDisplay_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSTerminalKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSTerminalMonitor_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_DSSWallServerRackKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "DSSWallServerRack_Kit";
- `FCS_StorageSolutions.Configuration.Mod::get_ItemTransferUnitIngredients` literals 0% — literals only in binary: "ItemTransferUnit_Kit";
- `FCS_StorageSolutions.Configuration.Mod::GetDSSServerTechType(0)` literals 0% — literals only in binary: "DSSServer";
- `FCS_StorageSolutions.Configuration.Mod::GetTransceiverTechType(0)` literals 0% — literals only in binary: "DSSTransceiver";
- `FCS_StorageSolutions.Configuration.Mod::RegisterServer(1)` literals 0% — literals only in source: "Registered Server Tool:"; literals only in binary: "Registered Server Tool: ";
- `FCS_StorageSolutions.Configuration.Mod::Save(1)` literals 50% — literals only in source: "Saving device:"; literals only in binary: "Saving device: ";
- `FCS_StorageSolutions.Configuration.ModelPrefab::GetPrefab(1)` literals 0% — literals only in source: "Getting Prefab:"; literals only in binary: "Getting Prefab: ";
- `FCS_StorageSolutions.Configuration.ModelPrefab::Initialize(0)` literals 20% — literals only in binary: "fcsstoragesolutionsbundle", "AlterraStorage", "DSS_ServerDataDisc", "DSS_TerminalMonitor", "DSS_WallServerRack";
- `FCS_StorageSolutions.Helpers.TransferHelpers::AddItemToRack(3)` literals 0% — literals only in source: "Failed to add item to server:", "in rack", "Added item to server:"; literals only in binary: "Failed to add item to server: ", " in rack ", "Added item to server: ";
- `FCS_StorageSolutions.Mods.AlterraStorage.Buildable.AlterraStoragePatch::.ctor(0)` literals 50% — literals only in binary: "Remote Storage Unit";
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::OnLoadItemsGrid(1)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_StorageSolutions.Mods.AlterraStorage.Mono.AlterraStorageController::Start(0)` literals 0% — literals only in binary: "AS";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Buildable.DSSFloorServerRackPatch::.ctor(0)` literals 50% — literals only in binary: "Floor Server Rack";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Buildable.DSSFloorServerRackPatch::GetGameObject(0)` literals 75% — literals only in binary: "DSSFloorServerRack";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Buildable.DSSWallServerRackPatch::.ctor(0)` literals 50% — literals only in binary: "Wall Server Rack";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Buildable.DSSWallServerRackPatch::GetGameObject(0)` literals 75% — literals only in binary: "DSSWallServerRack";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Antenna.DSSAntennaController::Initialize(0)` literals 40% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Antenna.DSSAntennaController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Antenna", "Saved Antenna";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Antenna.DSSAntennaController::Start(0)` literals 0% — literals only in binary: "DSS";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.ItemDisplay.DSSItemDisplayController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Terminal S23", "Saved Terminal S23";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.ItemDisplay.DSSItemDisplayController::Save(2)` literals 11% — literals only in source: "In device", "save", "Adding device", "to"; literals only in binary: "In device ", " save", "Adding device ", " to DSSItemDisplayDataEntries save";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSFloorServerRackController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::CreateColorManager(0)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BLEC";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::Initialize(0)` literals 67% — literals only in binary: "fcs01_BDEC", "fcs01_BLEC", "RegisterServers", "UpdateScreenState";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::OnServerAddedToStorage(1)` literals 0% — literals only in source: "Server Added"; literals only in binary: "Server Added ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSRackBase::Save(2)` literals 50% — literals only in source: "Failed to save"; literals only in binary: "Failed to save ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSSlotController::GetFiltersString(0)` literals 50% — literals only in binary: " ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSSlotController::MountServerToRack(1)` literals 40% — literals only in source: "Valid Server,", "Mounting a transmitter in", "in serverRack"; literals only in binary: "Valid Server, ", "Mounting a transmitter in ", " in serverRack ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.DSSWallServerRackController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.RackConfigurationPageController::OnLoadFilterGrid(1)` literals 71% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack.RackConfigurationPageController::OnLoadItemsGrid(1)` literals 33% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Server.DSSServerController::DockServer(2)` literals 0% — literals only in source: "DockServer:"; literals only in binary: "DockServer: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Server.DSSServerController::Initialize(0)` literals 0% — literals only in binary: "DSV", "FindBaseManager";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Server.DSSServerController::OnProtoDeserialize(1)` literals 50% — literals only in source: "De-Serializing Server:"; literals only in binary: "De-Serializing Server: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Server.DSSServerController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Server.DSSServerController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.BaseListController::OnLoadItemsGrid(1)` literals 67% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.CraftingPageController::OnLoadCraftersGrid(1)` literals 33% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.CraftingPageController+CrafterListItem::Initialize(0)` literals 0% — literals only in binary: "UpdateStatus";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.CraftingPageController+CrafterListItem::UpdateStatus(0)` literals 0% — literals only in source: "-"; literals only in binary: " - ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DeviceTransceiverDialog::OnTransceiverGrid(1)` literals 20% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSListItemController::ChangeIcon(1)` literals 50% — literals only in source: "Icon Index Name:"; literals only in binary: "Icon Index Name: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalController::OnProtoSerialize(1)` literals 0% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving Terminal C48", "Saved Terminal C48";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalDisplayManager::OnLoadItemsGrid(1)` literals 43% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalDisplayManager::Setup(1)` literals 0% — literals only in binary: "UpdateDisplay";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalDisplayManager::ToolTipStringDelegate(0)` literals 83% — literals only in binary: "Remote Storage Unit";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.DSSTerminalDisplayManager::UpdateDisplay(0)` literals 60% — literals only in source: "-"; literals only in binary: " - ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.MoonPoolDialog::OnLoadItemsGrid(1)` literals 69% — literals only in source: "Error Message:", "Error StackTrace:"; literals only in binary: "Error Message: ", "Error StackTrace: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.TransceiverPageController::IpcMessage(1)` literals 33% — literals only in source: "Transciever Message:"; literals only in binary: "Transciever Message: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.VehicleButton::ChangeIcon(1)` literals 50% — literals only in source: "Icon Index Name:"; literals only in binary: "Icon Index Name: ";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal.VehicleButton::Initialize(0)` literals 50% — literals only in binary: "UpdateState";
- `FCS_StorageSolutions.Mods.DataStorageSolutions.Spawnable.DSSServerSpawnable::GetGameObject(0)` literals 0% — literals only in binary: "DSSServer";
- `FCS_StorageSolutions.Patches.VehicleDockingBayPatcher+VehicleDockingBayPatcher_OnDestroy::Postfix(1)` literals 0% — literals only in source: "Message:", "| StackTrace:"; literals only in binary: "Message: ", " | StackTrace: ";
- `FCS_StorageSolutions.Patches.VehicleDockingBayPatcher+VehicleDockingBayPatcher_Start::Postfix(1)` literals 0% — literals only in source: "Message:", "| StackTrace:"; literals only in binary: "Message: ", " | StackTrace: ";
- `FCS_StorageSolutions.QPatch::Patch(0)` literals 75% — literals only in binary: "fcsstoragesolutionsbundle";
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

