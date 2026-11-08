using System.Collections.Generic;
using Nautilus.Crafting;
using Nautilus.Handlers;
#if SUBNAUTICA
#endif
namespace FCS_ProductionSolutions.Mods.AutoCrafter.Helpers
{
    public static class CrafterLogicHelper
    {
        public static List<TechType> BlackList = new List<TechType>() { TechType.Titanium, TechType.Copper };

        public static bool IsItemUnlocked(TechType techType, bool useDefault = false)
        {
#if DEBUG
            QuickLogger.Debug($"Checking if {Language.main.Get(techType)} is unlocked");
#endif
            if (useDefault)
            {
                return CrafterLogic.IsCraftRecipeUnlocked(techType);
            }


            if (GameModeUtils.RequiresBlueprints())
            {
                if (!FCS_AlterraHub.Compat.ModServices.ModPresent("UITweaks"))
                {
                    RecipeData data = GetData(techType);
                    int ingredientCount = data?.ingredientCount ?? 0;
                    for (int i = 0; i < ingredientCount; i++)
                    {
                        Ingredient ingredient = data.Ingredients[i];
                        if (!BlackList.Contains(techType) && !CrafterLogic.IsCraftRecipeUnlocked(ingredient.techType))
                        {
#if DEBUG
                            QuickLogger.Debug($"{Language.main.Get(ingredient.techType)} is locked");
#endif
                            return false;
                        }
                    }
                }
                else
                {
                    // 2.0+: recipes live in TechData (CraftData.techData/IIngredient were removed).
                    var ingredients = TechData.GetIngredients(techType);
                    if (ingredients != null)
                    {
                        foreach (Ingredient ingredient in ingredients)
                        {
                            if (!BlackList.Contains(techType) &&
                                !CrafterLogic.IsCraftRecipeUnlocked(ingredient.techType))
                            {
#if DEBUG
                                QuickLogger.Debug($"{Language.main.Get(techType)} is locked");
#endif
                                return false;
                            }
                        }
                    }
                }
            }

#if DEBUG
            QuickLogger.Debug($"{Language.main.Get(techType)} is unlocked");
#endif
            return true;
        }

        internal static RecipeData GetData(TechType techType)
        {
            return CraftDataHandler.GetRecipeData(techType);
        }

        public static void Inc<T>(this Dictionary<T, int> dictionary, T key, int value = 1)
        {
            int num;
            dictionary.TryGetValue(key, out num);
            dictionary[key] = num + value;
        }
    }
}
