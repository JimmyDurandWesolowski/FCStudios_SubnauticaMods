// Compatibility layer: re-creates the small part of the SMLHelper 2.x "Assets" API that the
// FCStudios mods are built on (ModPrefab / Spawnable / PdaItem / Buildable / Craftable / Equipable),
// implemented on top of Nautilus. Behaviour mirrors SMLHelper 2.13 so the existing prefab classes
// keep working with only namespace changes.
//
// Public so the dependent FCS mods (which reference FCS_AlterraHub) can use it too.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FCSCommon.Utilities;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using UWE;

namespace FCS_AlterraHub.Compat
{
    /// <summary>Base for every FCS prefab. Mirrors SMLHelper.V2.Assets.ModPrefab.</summary>
    public abstract class ModPrefab
    {
        public string ClassID { get; protected set; }
        public string PrefabFileName { get; protected set; }
        public TechType TechType { get; protected set; }

        /// <summary>The Nautilus prefab this object is registered through (null until patched).</summary>
        public CustomPrefab NautilusPrefab { get; protected set; }

        protected ModPrefab(string classId, string prefabFileName, TechType techType = TechType.None)
        {
            ClassID = classId;
            PrefabFileName = prefabFileName;
            TechType = techType;
        }

        /// <summary>Synchronous prefab factory (what the SN1 "stable" code paths override).</summary>
        public virtual GameObject GetGameObject() => null;

        /// <summary>Asynchronous prefab factory. Defaults to the synchronous one.</summary>
        public virtual IEnumerator GetGameObjectAsync(IOut<GameObject> gameObject)
        {
            gameObject.Set(GetGameObject());
            yield break;
        }

        internal IEnumerator GetGameObjectForNautilus(IOut<GameObject> gameObject)
        {
            var result = new TaskResult<GameObject>();
            IEnumerator routine = null;
            try
            {
                routine = GetGameObjectAsync(result);
            }
            catch (Exception e)
            {
                QuickLogger.Error($"[{ClassID}] prefab factory threw: {e}");
            }

            // Step the factory by hand instead of `yield return routine`: a nested coroutine costs at
            // least one frame, and FCS factories return an *active* clone. During that frame the clone
            // would run Start() as a live world object (FCS device init errors, and LargeWorldEntity
            // registering it as a stray entity that can end up in the save). Synchronous factories now
            // complete in the same frame, and the clone is deactivated before anything else runs.
            while (routine != null)
            {
                bool moved;
                try
                {
                    moved = routine.MoveNext();
                }
                catch (Exception e)
                {
                    QuickLogger.Error($"[{ClassID}] prefab factory threw: {e}");
                    break;
                }

                if (!moved) break;

                var partial = result.Get();
                if (partial != null && partial.scene.IsValid()) partial.SetActive(false);
                yield return routine.Current;
            }

            var go = result.Get();
            if (go == null)
            {
                QuickLogger.Error($"[{ClassID}] prefab factory returned null.");
                yield break;
            }

            // Scene instances (not bundle assets) must be inactive before Nautilus caches them; Nautilus
            // re-enables them under its inactive cache root, so they never become live world objects.
            if (go.scene.IsValid()) go.SetActive(false);
            gameObject.Set(go);
        }
    }

    /// <summary>Mirrors SMLHelper.V2.Assets.Spawnable.</summary>
    public abstract class Spawnable : ModPrefab
    {
        public delegate void PatchEvent();

        public record SpawnLocation(Vector3 position, Vector3 eulerAngles = default);

        private static readonly Vector2int DefaultSize = new(1, 1);

        protected PatchEvent OnStartedPatching;
        internal PatchEvent CorePatchEvents;
        protected PatchEvent OnFinishedPatching;

        private readonly string _modFolderLocation;

        public virtual string AssetsFolder => _modFolderLocation;
        public virtual string IconFileName => ClassID + ".png";
        public string FriendlyName { get; protected set; }
        public string Description { get; protected set; }
        public bool IsPatched { get; private set; }
        public virtual Vector2int SizeInInventory { get; } = DefaultSize;
        public virtual List<SpawnLocation> CoordinatedSpawns { get; }
        public virtual List<LootDistributionData.BiomeData> BiomesToSpawnIn { get; }
        public virtual WorldEntityInfo EntityInfo { get; }
        public virtual bool HasSprite => false;

        protected Spawnable(string classId, string friendlyName, string description)
            : base(classId, classId + "Prefab")
        {
            if (string.IsNullOrEmpty(classId))
                throw new ArgumentException("ClassID for Spawnables must be a non-empty value.");

            _modFolderLocation = Path.GetDirectoryName(GetType().Assembly.Location);
            FriendlyName = friendlyName;
            Description = description;

            CorePatchEvents += () =>
            {
                var sprite = GetItemSprite();
                if (sprite != null) SpriteHandler.RegisterSprite(TechType, sprite);

                if (!SizeInInventory.Equals(DefaultSize))
                    CraftDataHandler.SetItemSize(TechType, SizeInInventory);

                if (EntityInfo != null)
                {
                    if (BiomesToSpawnIn != null)
                        LootDistributionHandler.AddLootDistributionData(ClassID, PrefabFileName, BiomesToSpawnIn, EntityInfo);
                    else
                        WorldEntityDatabaseHandler.AddCustomInfo(ClassID, EntityInfo);
                }

                if (CoordinatedSpawns != null)
                {
                    foreach (var location in CoordinatedSpawns)
                        CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, location.position, location.eulerAngles));
                }
            };
        }

        /// <summary>Registers the TechType, the prefab and all the item data with Nautilus.</summary>
        public void Patch()
        {
            if (IsPatched) return;

            OnStartedPatching?.Invoke();

            var info = PrefabInfo.WithTechType(ClassID, FriendlyName, Description,
                unlockAtStart: UnlockAtStartForTechType, techTypeOwner: GetType().Assembly);
            TechType = info.TechType;
            PrefabFileName = info.PrefabFileName;

            NautilusPrefab = new CustomPrefab(info);
            NautilusPrefab.SetGameObject(GetGameObjectForNautilus);
            NautilusPrefab.Register();

            CorePatchEvents?.Invoke();
            IsPatched = true;
            OnFinishedPatching?.Invoke();
        }

        internal virtual bool UnlockAtStartForTechType => false;

        protected virtual Sprite GetItemSprite()
        {
            var path = Path.Combine(AssetsFolder ?? _modFolderLocation, IconFileName);
            if (File.Exists(path))
                return ImageUtils.LoadSpriteFromFile(path, TextureFormat.BC7);

            if (HasSprite)
                QuickLogger.Error($"Sprite for '{PrefabFileName}' not found at '{path}'");

            return SpriteManager.defaultSprite;
        }
    }

    /// <summary>Mirrors SMLHelper.V2.Assets.PdaItem.</summary>
    public abstract class PdaItem : Spawnable
    {
        public virtual TechType RequiredForUnlock => TechType.None;
        public virtual List<TechType> CompoundTechsForUnlock => null;
        public virtual bool AddScannerEntry => false;
        public virtual int FragmentsToScan => 1;
        public virtual float TimeToScanFragment => 2f;
        public virtual bool DestroyFragmentOnScan => false;
        public virtual PDAEncyclopedia.EntryData EncyclopediaEntryData => null;
        public virtual TechGroup GroupForPDA => TechGroup.Uncategorized;
        public virtual TechCategory CategoryForPDA => TechCategory.Misc;
        public virtual bool UnlockedAtStart => RequiredForUnlock == TechType.None && CompoundTechsForUnlock == null;
        public virtual string DiscoverMessage => null;

        internal override bool UnlockAtStartForTechType => UnlockedAtStart;

        protected PdaItem(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
            CorePatchEvents += PatchTechDataEntry;
        }

        protected abstract RecipeData GetBlueprintRecipe();

        private void PatchTechDataEntry()
        {
            var recipe = GetBlueprintRecipe();
            if (recipe != null) CraftDataHandler.SetRecipeData(TechType, recipe);

            if (GroupForPDA != TechGroup.Uncategorized)
            {
                var categories = new List<TechCategory>();
                CraftData.GetBuilderCategories(GroupForPDA, categories);
                if (categories.Contains(CategoryForPDA))
                    CraftDataHandler.AddToGroup(GroupForPDA, CategoryForPDA, TechType);
                else
                    QuickLogger.Error($"Failed to add {TechType} to {GroupForPDA}/{CategoryForPDA} as it is not a registered combination.");
            }

            if (EncyclopediaEntryData != null)
                PDAHandler.AddEncyclopediaEntry(EncyclopediaEntryData);

            if (UnlockedAtStart) return;

            var unlockKey = RequiredForUnlock == TechType.None ? TechType : RequiredForUnlock;
            var message = DiscoverMessage != null ? $"{TechType.AsString()}_DiscoverMessage" : "NotificationBlueprintUnlocked";
            if (DiscoverMessage != null) LanguageHandler.SetLanguageLine(message, DiscoverMessage);
            KnownTechHandler.SetAnalysisTechEntry(unlockKey, new[] { TechType }, message);

            if (CompoundTechsForUnlock is { Count: > 0 })
                KnownTechHandler.SetCompoundUnlock(TechType, CompoundTechsForUnlock);

            if (AddScannerEntry)
            {
                var entry = new PDAScanner.EntryData
                {
                    key = unlockKey,
                    blueprint = TechType,
                    destroyAfterScan = DestroyFragmentOnScan,
                    isFragment = true,
                    locked = true,
                    scanTime = TimeToScanFragment,
                    totalFragments = FragmentsToScan
                };
                if (EncyclopediaEntryData != null) entry.encyclopedia = EncyclopediaEntryData.key;
                PDAHandler.AddCustomScannerEntry(entry);
            }
        }
    }

    /// <summary>Mirrors SMLHelper.V2.Assets.Buildable.</summary>
    public abstract class Buildable : PdaItem
    {
        public virtual string HandOverText => null;

        protected Buildable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
            CorePatchEvents += () => CraftDataHandler.AddBuildable(TechType);
        }
    }

    /// <summary>Mirrors SMLHelper.V2.Assets.Craftable.</summary>
    public abstract class Craftable : PdaItem
    {
        public virtual CraftTree.Type FabricatorType => CraftTree.Type.None;
        public virtual string[] StepsToFabricatorTab => null;
        public virtual float CraftingTime => 0f;

        protected Craftable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
            CorePatchEvents += PatchCraftingData;
        }

        private void PatchCraftingData()
        {
            if (FabricatorType != CraftTree.Type.None)
            {
                if (StepsToFabricatorTab == null || StepsToFabricatorTab.Length == 0)
                    CraftTreeHandler.AddCraftingNode(FabricatorType, TechType);
                else
                    CraftTreeHandler.AddCraftingNode(FabricatorType, TechType, StepsToFabricatorTab);
            }

            if (CraftingTime > 0f)
                CraftDataHandler.SetCraftingTime(TechType, CraftingTime);
        }
    }

    /// <summary>Mirrors SMLHelper.V2.Assets.Equipable.</summary>
    public abstract class Equipable : Craftable
    {
        public abstract EquipmentType EquipmentType { get; }
        public virtual QuickSlotType QuickSlotType => QuickSlotType.None;

        protected Equipable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
            CorePatchEvents += () =>
            {
                CraftDataHandler.SetEquipmentType(TechType, EquipmentType);
                if (QuickSlotType != QuickSlotType.None)
                    CraftDataHandler.SetQuickSlotType(TechType, QuickSlotType);
            };
        }
    }

    /// <summary>The handful of SMLHelper TechTypeHandler calls the FCS mods use.</summary>
    public static class TechTypeHandler
    {
        public static TechType AddTechType(string internalName, string displayName, string tooltip, bool unlockAtStart = false)
        {
            return EnumHandler.AddEntry<TechType>(internalName, Assembly.GetCallingAssembly())
                .WithPdaInfo(displayName, tooltip, unlockAtStart: unlockAtStart);
        }

        public static bool TryGetModdedTechType(string internalName, out TechType techType)
            => EnumHandler.TryGetValue(internalName, out techType);

        public static bool ModdedTechTypeExists(string internalName)
            => EnumHandler.ModdedEnumExists<TechType>(internalName);
    }
}

namespace FCS_AlterraHub.Compat
{
    /// <summary>Replacement for QModManager's QModServices.Main.ModPresent under BepInEx.</summary>
    public static class ModServices
    {
        /// <summary>True if a BepInEx plugin with this GUID or name is loaded.</summary>
        public static bool ModPresent(string idOrName)
        {
            foreach (var plugin in BepInEx.Bootstrap.Chainloader.PluginInfos.Values)
            {
                var meta = plugin.Metadata;
                if (string.Equals(meta.GUID, idOrName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(meta.Name, idOrName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(meta.Name?.Replace(" ", ""), idOrName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}

namespace FCS_AlterraHub.Compat
{
    /// <summary>SMLHelper's BioReactorHandler (Nautilus has no equivalent).</summary>
    public static class BioReactorHandler
    {
        public static void SetBioReactorCharge(TechType techType, float charge)
        {
            BaseBioReactor.charge[techType] = charge;
        }
    }
}
