// Do not modify this file

static class Menus
{
    public static readonly Dish[] Menu1 = [
        new("Burger", 10, 500, Category.Food, Diet.NonVegetarian),
        new("Steak", 25, 700, Category.Food, Diet.NonVegetarian),
        new("Salad", 8, 200, Category.Food, Diet.Vegan),
        new("Wine", 40, 150, Category.Drink, Diet.Vegan),
        new("Pizza", 15, 550, Category.Food, Diet.Vegetarian),
    ];

    public static readonly Dish[] Menu2 = [
        new("Burger", 10, 500, Category.Food, Diet.NonVegetarian),
        new("Salad", 8, 200, Category.Food, Diet.Vegan),
        new("Water", 2, 0, Category.Drink, Diet.Vegan),
        new("Juice", 6, 120, Category.Drink, Diet.Vegan),
        new("Beer", 6, 150, Category.Drink, Diet.Vegan),
    ];

    public static readonly Dish[] Menu3 = [
        new("Juice", 6, 120, Category.Drink, Diet.Vegan),
        new("Gold Steak", 100, 900, Category.Food, Diet.NonVegetarian),
        new("Luxury Pizza", 80, 800, Category.Food, Diet.Vegetarian),
        new("Wine", 40, 150, Category.Drink, Diet.Vegan),
        new("Truffle Pasta", 80, 700, Category.Food, Diet.Vegetarian),
        new("Water", 2, 0, Category.Drink, Diet.Vegan),
        new("Soup", 10, 200, Category.Food, Diet.Vegan),
        new("Beer", 6, 150, Category.Drink, Diet.Vegan),
        new("Steak", 25, 700, Category.Food, Diet.NonVegetarian),
        new("Burger", 10, 500, Category.Food, Diet.NonVegetarian),
    ];

    public static readonly Dish[] Menu4 = [
        new("Burger", 10, 500, Category.Food, Diet.NonVegetarian),
        new("Steak", 25, 700, Category.Food, Diet.NonVegetarian),
    ];

    public static readonly Dish[][] All = [Menu1, Menu2, Menu3, Menu4];
}