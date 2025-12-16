using System;
using PizzaMizza.Data;
using PizzaMizza.Models;

namespace PizzaMizza
{
    class Program
    {
        static void Main()
        {
            PizzaDB repository = new PizzaDB();

            while (true)
            {
                Console.WriteLine("1. View pizzas");
                Console.WriteLine("2. Add pizza");
                Console.WriteLine("3. Delete pizza");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    foreach (var pizza in repository.GetAll())
                    {
                        Console.WriteLine(
                            $"{pizza.Id} {pizza.Name} {pizza.Price} {pizza.IngredientCount}");
                    }
                }
                else if (choice == "2")
                {
                    Pizza pizza = new Pizza();

                    Console.Write("Name: ");
                    pizza.Name = Console.ReadLine();

                    Console.Write("Price: ");
                    pizza.Price = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("Ingredient count: ");
                    pizza.IngredientCount = Convert.ToInt32(Console.ReadLine());

                    repository.Add(pizza);
                }
                else if (choice == "3")
                {
                    Console.Write("Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    repository.Delete(id);
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}
