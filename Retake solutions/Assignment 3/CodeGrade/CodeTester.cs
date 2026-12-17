// Do not modify this file

static class CodeTester
{
    public static readonly Dish[][] AllMenus = Menus.All;

    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "MostExpensive": TestMostExpensive(); return;
            case "FilteredNames": TestGetFilteredNames(); return;
            case "Updater": TestDishUpdater(); return;
            case "ReqFilter": TestGetRequirementsFilter(); return;
            case "Groups": TestPrintGroups(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    public static void TestMostExpensive()
    {
        Console.WriteLine("====== Top 3 most expensive dishes ======");

        static void PrintMostExpensive(Dish[] dishes)
        {
            Array.ForEach(dishes, d => Console.WriteLine($" - {d}"));
        }

        int counter = 0;
        foreach (Dish[] menu in AllMenus)
        {
            Console.WriteLine($"=== Menu #{++counter} ===");
            PrintMostExpensive(DishAnalytics.GetThreeMostExpensiveDishes(menu));
            Console.WriteLine();
        }
    }

    public static void TestGetFilteredNames()
    {
        Action<Dish[]>[] getNamesMethods = [
            GetNames_MinPrice,
            GetNames_NonVegetarian,
            GetNames_Drinks,
        ];

        foreach (var method in getNamesMethods)
        {
            Console.WriteLine($"====== Testing {method.Method.Name} ======");
            Array.ForEach(
                AllMenus,
                (dynamic)(Action<Dish[]>)(menu =>
                {
                    method(menu);
                    Console.WriteLine();
                }));
        }
    }

    private static void GetNames_MinPrice(Dish[] dishes)
    {
        int minPrice = 10;
        string[] filteredNames = DishAnalytics.GetFilteredDishNames(dishes, d => d.Price > minPrice);
        Console.WriteLine($"Dishes with a minimum price of {minPrice}:");
        Array.ForEach(filteredNames, d => Console.WriteLine($" - {d}"));
    }

    private static void GetNames_NonVegetarian(Dish[] dishes)
    {
        string[] filteredNames = DishAnalytics.GetFilteredDishNames(dishes, d => d.DietaryType != Diet.NonVegetarian);
        Console.WriteLine($"Non-vegetarian dishes:");
        Array.ForEach(filteredNames, d => Console.WriteLine($" - {d}"));
    }

    private static void GetNames_Drinks(Dish[] dishes)
    {
        string[] filteredNames = DishAnalytics.GetFilteredDishNames(dishes, d => d.Category == Category.Drink);
        Console.WriteLine($"Drinks:");
        Array.ForEach(filteredNames, d => Console.WriteLine($" - {d}"));
    }

    public static void TestDishUpdater()
    {
        Console.WriteLine("====== Increase all prices by 5 ======");
        foreach (Dish[] menu in AllMenus)
        {
            // Use 'dynamic' so that the program still compiles
            // if the student didn't get the type right
            DishAnalytics.DishUpdater(
                menu,
                (dynamic)(Action<Dish>)(d => d.Price += 5));
            Array.ForEach(menu, Console.WriteLine);
            Console.WriteLine();
        }

        Console.WriteLine("\n====== Update all names ======");
        foreach (Dish[] menu in AllMenus)
        {
            DishAnalytics.DishUpdater(
                menu,
                (dynamic)(Action<Dish>)(d => d.Name = $">{d.Name}<"));
            Array.ForEach(menu, Console.WriteLine);
            Console.WriteLine();
        }

        void UpdatePriceThenPrint(Dish[] dishes, int priceChange)
        {
            Array.ForEach(
                dishes,
                (dynamic)(Action<Dish>)(d =>
                {
                    d.Price += priceChange;
                    Console.WriteLine($" - {d}");
                }));
        }

        Console.WriteLine("\n=== Decrease Menu 1 prices by 1 ===");
        UpdatePriceThenPrint(AllMenus[0], -1);

        Console.WriteLine("\n=== Decrease Menu 2 prices by 2 ===");
        UpdatePriceThenPrint(AllMenus[1], -2);
    }

    public static void TestGetRequirementsFilter()
    {
        static void RequirementsFilterHelper(Category category)
        {
            int counter = 0;
            foreach (Dish[] menu in AllMenus)
            {
                // Use 'dynamic' so that the program still compiles
                // if the student didn't get the type right
                dynamic filter = DishAnalytics.GetCategoryFilter(category);
                Dish[] filtered = filter(menu);

                Console.WriteLine($"\n=== Menu #{++counter} ===");
                Array.ForEach(filtered, d => Console.WriteLine($" - {d}"));
            }
        }

        Console.WriteLine("====== Drinks only ======");
        RequirementsFilterHelper(Category.Drink);

        Console.WriteLine("\n====== Food only ======");
        RequirementsFilterHelper(Category.Food);
    }

    public static void TestPrintGroups()
    {
        int counter = 0;
        foreach (Dish[] menu in AllMenus)
        {
            Console.WriteLine($"====== Grouped menu #{++counter} ======");
            DishAnalytics.PrintGroups(menu);
            Console.WriteLine();
        }
    }
}