
namespace ConsoleApp70;

public class Order
{
    public int Id { get; set; }
    public Dish[] Dishes { get; set; }
    public int TotalAmount { get; set; }

    public Order(int id)
    {
        this.Id = id;
        
    }
}
