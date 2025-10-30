using ConsoleApp70;

Dish dish = new Dish(1, "Baliq", 22);
Dish dish1 = new Dish(2, "Kartof", 12);
Dish dish2 = new Dish(3, "Kifte", 19);


Restaurant restaurant = new Restaurant("SkyInn");
restaurant.AddDishToMenu(dish);
restaurant.AddDishToMenu(dish1);
restaurant.AddDishToMenu(dish2);

