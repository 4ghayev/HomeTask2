
namespace ConsoleApp70;

public class Dish
{
    public int ID { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public Category category { get; set; }

    public Dish(int id, string name, int price)
    {
        ID = id;
        Name = name;
        Price = price;
    }
    public Dish[] FindDishesByCategoryId(int id, Dish[] dishes)
    {
        Dish[] specialDish = new Dish[dishes.Length];
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].category.Id == id)
            {
                specialDish[i] = dishes[i];
            }
        }
        return specialDish;
    }
}
