# FCS_LifeSupportSolutions: decompiled vs GitHub source

- Source files compiled (per csproj): 35; decompiled files: 44
- Types: source 44, decompiled 44
- Members: source 484, decompiled 484

## Summary

| Check | Count |
|---|---|
| Types only in source | 0 |
| Types only in binary | 0 |
| Members only in source (shared types) | 0 |
| Members only in binary (shared types) | 0 |
| Method bodies compared | 258 |
| Bodies with identical fingerprint | 201 |
| Bodies whose calls differ | 3 |
| Bodies whose only difference is literals | 54 |

## Types only in source (0)

_none_

## Types only in binary (0)

_none_

## Members only in source (0)

_none_

## Members only in binary (0)

_none_

## Bodies whose calls differ (lowest similarity first) (3)

- `FCS_LifeSupportSolutions.Mods.BaseOxygenTank.Buildable.BaseOxygenTankPatch::get_TrashRecyclerIngredients` calls 50%, literals 0% — calls only in source: `new RecipeData`; calls only in binary: `new TechData`; literals only in source: "_Kit"; literals only in binary: "BaseOxygenTank_Kit";
- `FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono.EnergyPillVendingMachineDisplay::FindAllComponents(0)` calls 92%, literals 100% — calls only in binary: `Combine`;
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::Initialize(0)` calls 94%, literals 58% — calls only in binary: `Combine`; literals only in binary: "fcs01_BP", "fcs01_BS", "UpdateAnimation", "fcs01_BLEC", "fcs01_BDEC";

## Bodies differing only in literals (54)

- `FCS_LifeSupportSolutions.Buildable.ModelPrefab::GetPrefab(1)` literals 0% — literals only in source: "Getting Prefab:"; literals only in binary: "Getting Prefab: ";
- `FCS_LifeSupportSolutions.Buildable.ModelPrefab::Initialize(0)` literals 67% — literals only in binary: "fcslifesupportsolutionsbundle", "oxTank";
- `FCS_LifeSupportSolutions.Buildable.ModelPrefab::LoadAsset(4)` literals 0% — literals only in source: "Prefab Found!", "Prefab Not Found!"; literals only in binary: " Prefab Found!", " Prefab Not Found!";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::Clear(0)` literals 0% — literals only in source: "_Clear"; literals only in binary: "ALS_Clear";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::CostFormat(1)` literals 0% — literals only in source: "_Cost"; literals only in binary: "ALS_Cost";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::HealPlayer(0)` literals 0% — literals only in source: "_HealPlayer"; literals only in binary: "ALS_HealPlayer";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::InvalidItem(0)` literals 0% — literals only in source: "_InvalidItem"; literals only in binary: "ALS_InvalidItem";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::NoCard(0)` literals 0% — literals only in source: "_NoDebitCard"; literals only in binary: "ALS_NoDebitCard";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::NoMedKitsToTake(0)` literals 0% — literals only in source: "_NoMedKitsToTake"; literals only in binary: "ALS_NoMedKitsToTake";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::NotEnoughCredit(0)` literals 0% — literals only in source: "_NotEnoughCredit"; literals only in binary: "ALS_NotEnoughCredit";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::OxygenTankHasAttachment(0)` literals 0% — literals only in source: "_HasPipeAttachment"; literals only in binary: "ALS_HasPipeAttachment";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::Purchase(0)` literals 0% — literals only in source: "_Purchase"; literals only in binary: "ALS_Purchase";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::TakeOxygen(0)` literals 0% — literals only in source: "_TakeOxygen"; literals only in binary: "ALS_TakeOxygen";
- `FCS_LifeSupportSolutions.Configuration.AuxPatchers::TakeOxygenDesc(0)` literals 0% — literals only in source: "_TakeOxygenDesc"; literals only in binary: "ALS_TakeOxygenDesc";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_BaseUtilityUnityClassName` literals 0% — literals only in binary: "BaseUtilityUnit";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_BaseUtilityUnityKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "BaseUtilityUnit_Kit";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_BaseUtilityUnityPrefabName` literals 0% — literals only in binary: "BaseUtilityUnit";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_EnergyPillVendingMachineClassName` literals 0% — literals only in binary: "EnergyPillVendingMachine";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_EnergyPillVendingMachineKitClassID` literals 0% — literals only in source: "_Kit"; literals only in binary: "EnergyPillVendingMachine_Kit";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_MiniMedBayClassName` literals 0% — literals only in binary: "MiniMedBay";
- `FCS_LifeSupportSolutions.Configuration.Mod::get_MiniMedBayPrefabName` literals 0% — literals only in binary: "MiniMedBay";
- `FCS_LifeSupportSolutions.Configuration.Mod::Save(1)` literals 0% — literals only in source: "Saving device:"; literals only in binary: "Saving device: ";
- `FCS_LifeSupportSolutions.Mods.BaseOxygenTank.Buildable.BaseOxygenTankPatch::.ctor(3)` literals 33% — literals only in source: "_Kit"; literals only in binary: "BaseOxygenTank_Kit";
- `FCS_LifeSupportSolutions.Mods.BaseOxygenTank.Buildable.BaseOxygenTankPatch::GetGameObject(0)` literals 67% — literals only in binary: "fcs01_BDEC";
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::OnHandHover(1)` literals 25% — literals only in source: "Unit ID:"; literals only in binary: "Unit ID: ", " ";
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::Start(0)` literals 0% — literals only in binary: "BUU";
- `FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Mono.BaseUtilityUnitController::UpdateAnimation(0)` literals 0% — literals only in binary: "UpdateAnimation";
- `FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono.EnergyPillVendingMachineController::Initialize(0)` literals 0% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC";
- `FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono.EnergyPillVendingMachineController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono.EnergyPillVendingMachineController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono.EnergyPillVendingMachineController::Start(0)` literals 0% — literals only in binary: "EPV";
- `FCS_LifeSupportSolutions.Mods.MiniMedBay.mono.MiniMedBayController::Initialize(0)` literals 33% — literals only in binary: "fcs01_BP", "fcs01_BS", "fcs01_BDEC", "fcs01_BLEC";
- `FCS_LifeSupportSolutions.Mods.MiniMedBay.mono.MiniMedBayController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_LifeSupportSolutions.Mods.MiniMedBay.mono.MiniMedBayController::Start(0)` literals 0% — literals only in binary: "MMB";
- `FCS_LifeSupportSolutions.Mods.OxygenTank.Mono.BaseOxygenTankController::OnHandHover(1)` literals 71% — literals only in source: "-"; literals only in binary: "Base Oxygen Tank - ";
- `FCS_LifeSupportSolutions.Mods.OxygenTank.Mono.BaseOxygenTankController::OnProtoSerialize(1)` literals 20% — literals only in source: "Saving", "Saved"; literals only in binary: "Saving ", "Saved ";
- `FCS_LifeSupportSolutions.Mods.OxygenTank.Mono.BaseOxygenTankController::Save(2)` literals 0% — literals only in source: "Saving ID"; literals only in binary: "Saving ID ";
- `FCS_LifeSupportSolutions.Mods.OxygenTank.Mono.BaseOxygenTankController::Start(0)` literals 0% — literals only in binary: "OXT";
- `FCS_LifeSupportSolutions.Patches.Player_CanBreathe::IsThereAnyBaseUtilityUnitAttached(2)` literals 0% — literals only in binary: "BUU", "OXT";
- `FCS_LifeSupportSolutions.Patches.Player_CanBreathe::TryAddOxygen(2)` literals 67% — literals only in binary: "BUU";
- `FCS_LifeSupportSolutions.QPatch::Patch(0)` literals 71% — literals only in source: "KitType"; literals only in binary: "fcslifesupportsolutionsbundle", "BaseOxygenTankKitType", "BaseOxygenTank";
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

