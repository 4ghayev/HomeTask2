
namespace ConsoleApp70;

public class Restaurant
{
    public string Name { get; set; }
    public string Address { get; set; }

    public Dish[] Menu { get; set; }

    public Order[] Orders { get; set; }


    public Restaurant(string name)
    {
        Name = name;
        Menu = [];
        Orders = [];
    }
    public void AddDishToMenu(Dish dish)
    {
        Dish[] newMenu = new Dish[Menu.Length + 1];

        for (int i = 0; i < Menu.Length; i++)
        {
            newMenu[i] = Menu[i];
        }
        newMenu[newMenu.Length - 1] = dish;
        Menu = newMenu;
    }
    public void PlaceOrder(Order order)
    {
        Order[] newOrder = new Order[Orders.Length + 1];
        for (int i = 0; i < Orders.Length; i++)
        {
            newOrder[i] = Orders[i];
        }
        newOrder[newOrder.Length-1] = order;
        Orders = newOrder;
    }
}
