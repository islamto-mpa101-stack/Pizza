using System.Collections.Generic;
using System.Data.SqlClient;
using PizzaMizza.Models;

namespace PizzaMizza.Data
{
    public class PizzaDB
    {
        private string connectionString =
            "Server=.;Database=PizzaMizzaDB;Trusted_Connection=True;";

        public List<Pizza> GetAll()
        {
            List<Pizza> pizzas = new List<Pizza>();

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command =
                new SqlCommand("SELECT * FROM Pizzas", connection);

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                pizzas.Add(new Pizza
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Price = (decimal)reader["Price"],
                    IngredientCount = (int)reader["IngredientCount"]
                });
            }

            return pizzas;
        }

        public void Add(Pizza pizza)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand(
                "INSERT INTO Pizzas VALUES (@name, @price, @count)", connection);

            command.Parameters.AddWithValue("@name", pizza.Name);
            command.Parameters.AddWithValue("@price", pizza.Price);
            command.Parameters.AddWithValue("@count", pizza.IngredientCount);

            command.ExecuteNonQuery();
        }

        public bool Delete(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command =
                new SqlCommand("DELETE FROM Pizzas WHERE Id=@id", connection);

            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
