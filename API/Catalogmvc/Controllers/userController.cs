using Microsoft.AspNetCore.Mvc;
using Catalogmvc.Models;
using MySql.Data.MySqlClient;
// using System.Reflection.Metadata;
namespace Catalogmvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController: ControllerBase
{
    string connectionString = "Server = localhost; Database = product; Uid = root; Pwd = Klaus@1864";
    [HttpGet]
    public IActionResult GetAll()
    {
        List<User> users = new List<User>();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string query = "SELECT Id, Name, Price, Language From products";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                using (MySqlDataReader reader =(MySqlDataReader) command.ExecuteReader()){
                    while (reader.Read())
                    {
                        User u = new User
                        {
                            Id  = reader.GetInt32("Id"),
                            Name = reader.GetString("Name"),
                            Price = reader.GetDouble("Price"),
                            Language = reader.GetString("Language")
                        };

                    users.Add(u);
                }
            }
        }
    }

    return Ok(users);

}
    

    [HttpPost]

    public IActionResult Insert(User user)
{
   using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO PRODUCT (Id, Name, Price, Language) VALUES (@Id, @Name, @Price, @Language)";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id",user.Id);
                command.Parameters.AddWithValue("@Name",user.Name);
                command.Parameters.AddWithValue("@Price",user.Price);
                command.Parameters.AddWithValue("@Language",user.Language);

                int rowsAfftected = command.ExecuteNonQuery();
                if (rowsAfftected > 0 )
                {
                return Ok("Insert is successful");
            }
        }
    }

    return BadRequest("Insert failed");
}

    [HttpPut]

    public IActionResult Update(User user)
{
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string query = "UPDATE PRODUCT SET Name=@Name, Price=@Price, Language = @Language Where Id=@Id";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id",user.Id);
                command.Parameters.AddWithValue("@Name",user.Name);
                command.Parameters.AddWithValue("@Price",user.Price);
                command.Parameters.AddWithValue("@Language",user.Language);

                int rowsAfftected = command.ExecuteNonQuery();
                if (rowsAfftected > 0)
                {
                    return Ok("update is successfull");
                }  

            }
        }
    return BadRequest("Update didn't happended");
}

    [HttpDelete]

    public IActionResult Delete(User user)
{
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string query = "DELETE FROM PRODUCT WHERE Id = @Id";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
               command.Parameters.AddWithValue("@Id", user.Id);

               int rowsAfftected = command.ExecuteNonQuery();
               if (rowsAfftected > 0)
                {
                    return Ok("the id is deleted ");
                }   
            }
        }
    return BadRequest("Delete process did't happedend");
}
}