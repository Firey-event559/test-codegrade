// Do not modify this file

class Dish
{
    public string Name { get; set; }
    public int Price { get; set; }
    public int Calories { get; set; }
    public Category Category { get; set; }
    public Diet DietaryType { get; set; }

    public Dish(string name, int price, int calories, Category category, Diet dietaryType)
    {
        Name = name;
        Price = price;
        Calories = calories;
        Category = category;
        DietaryType = dietaryType;
    }

    public override string ToString()
    {
        return $"{Name} (${Price}, {Calories} cal, {Category}, {DietaryType})";
    }
}