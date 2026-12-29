using Microsoft.AspNetCore.Mvc;
using Catalogmvc.Models;

namespace Catalogmvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController: ControllerBase
{

    [HttpGet]
    public IActionResult GetAll()
    {
        List<Product> products = new List<Product>()
        {
           new Product { Id=125 , Name ="harry_potter" , Price= 756 , Language="English" },  
           new Product { Id=546 , Name ="Lords of the rings" , Price =1206  , Language="English" }, 
           new Product { Id=177 , Name ="Mrutyunjay" , Price=450 , Language="Marathi" },  
           new Product { Id=59 , Name ="Godaan" , Price=698 , Language="Hindi" }  

        };
        return Ok(products);
    }

    [HttpPost]
    public IActionResult Insert(Product product)
    {
        Console.WriteLine("Product inserted");
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id,Product producttoUpdate)
    {

        Console.WriteLine("Product updated");
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Remove(int id)
    {

        Console.WriteLine("Product removed");
        return Ok();
    }

}