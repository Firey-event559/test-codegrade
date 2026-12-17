static class DishUtils
{
    public static Dish[] GetThreeMostExpensiveDishes(Dish[] dishes)
    {
        return [.. dishes
            .OrderByDescending(d => d.Price)
            .Take(3)];
    }

    public static string[] GetFilteredDishNames(Dish[] dishes, Func<Dish, bool> predicate)
    {
        return [.. dishes
            .Where(predicate)
            .Select(dish => dish.Name)];
    }

    public static void DishUpdater(Dish[] dishes, Action<Dish> updateAction)
    {
        Array.ForEach(dishes, updateAction);
    }

    public static Func<Dish[], Dish[]> GetCategoryFilter(Category category)
    {
        return dishes => [.. dishes.Where(d => d.Category == category)];
    }

    public static void PrintGroups(Dish[] dishes)
    {
        foreach (var group in dishes.GroupBy(d => d.Category))
        {
            Console.WriteLine($"Category: {group.Key}");
            foreach (var dish in group
                .OrderBy(dish => dish.Price)
                .ThenBy(dish => dish.Name))
            {
                Console.WriteLine($" - {dish}");
            }
        }
    }
}