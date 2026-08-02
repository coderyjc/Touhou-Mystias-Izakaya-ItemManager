using System;
using System.Reflection;
using GameData.Core.Collections.DaySceneUtility.Collections;
using GameData.CoreLanguage;

[assembly: AssemblyVersion("0.0.0.0")]

namespace GameData.Core.Collections.DaySceneUtility.Collections
{
    public class Product : Il2CppSystem.Object
    {
        public enum ProductType
        {
            Food = 0,
            Ingredient = 1,
            Beverage = 2,
            Money = 3,
            Mission = 4,
            Item = 5,
            Recipe = 6,
            Izakaya = 7,
            Cooker = 8,
            Partner = 9,
            Badge = 10,
            Trophy = 11
        }

        public Product()
        {
        }

        public Product(IntPtr pointer)
            : base(pointer)
        {
        }

        public Product(ProductType productType, int productId, int productAmount, string productLabel)
        {
        }
    }
}

namespace GameData.Core.Collections
{
    public class DataBaseCore : Il2CppSystem.Object
    {
        public DataBaseCore(IntPtr pointer)
            : base(pointer)
        {
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllEffectiveAndNotIgnoredIngredients()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllFoods()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllBeverages()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllRecipes()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllCookers()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllItems()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllItemsExceptDefaultClothes()
        {
            return null;
        }

        public static Il2CppSystem.Collections.Generic.IEnumerable<int> GetAllBadges()
        {
            return null;
        }
    }
}

namespace GameData.CoreLanguage.Collections
{
    public class DataBaseLanguage : Il2CppSystem.Object
    {
        public DataBaseLanguage(IntPtr pointer)
            : base(pointer)
        {
        }

        public static ObjectLanguageBase GetItemLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetBadgeLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetIngredientLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetBeverageLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetFoodLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetFoodToRecipeLang(int id)
        {
            return null;
        }

        public static ObjectLanguageBase GetCookerLang(int id)
        {
            return null;
        }
    }
}

namespace GameData.RunTime.Common
{
    public class RunTimeStorage : Il2CppSystem.Object
    {
        public RunTimeStorage(IntPtr pointer)
            : base(pointer)
        {
        }

        public static void SendToStorage(Product product, bool suppressCallbacks)
        {
        }

        public static int GetFoodCountById(int id)
        {
            return 0;
        }

        public static int GetBeverageCountById(int id)
        {
            return 0;
        }

        public static int GetIngredientCountById(int id)
        {
            return 0;
        }

        public static int GetCookerCountById(int id)
        {
            return 0;
        }

        public static int GetItemCountById(int id)
        {
            return 0;
        }

        public static bool HasBadge(int id)
        {
            return false;
        }

        public static bool HaveRecipe(int id)
        {
            return false;
        }
    }
}
