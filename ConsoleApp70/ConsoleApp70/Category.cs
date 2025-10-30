
namespace ConsoleApp70;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string Description { get; set; }

    public Dish[] dishes { get; set; }

    public Category(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
