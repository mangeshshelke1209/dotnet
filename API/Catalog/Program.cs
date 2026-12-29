using Catalog.Model;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Products> products = new List<Products>
{
   new Products{ Id=125 , Name ="harry_potter" , Price= 756 , Language="English" },  
   new Products{ Id=546 , Name ="Lords of the rings" , Price =1206  , Language="English" }, 
   new Products{ Id=177 , Name ="Mrutyunjay" , Price=450 , Language="Marathi" },  
   new Products{ Id=59 , Name ="Godaan" , Price=698 , Language="Hindi" }  

};

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/products",() =>
{
   return products; 
});

app.MapGet("/api/products/{id}",(int id) =>
{
    var product = products.Find(p => p.Id == id);
    return product is not null
     ? Results.Ok(product) : Results.NotFound("Product is not avilable");

});


app.MapGet("/api/products/name/{name}",(string name) =>
{
    var product = products.Find(p => p.Name == name);
    return products is not null
     ? Results.Ok(product) : Results.NotFound("Product Name is not avilable");

});


app.MapPut("/products/{id}",(int id , Products updateProduct) =>
{
  var product = products.Find(p=>p.Id ==id);
  if (product is null)
    return Results.NotFound("Product is not avilable");
    
    product.Name = updateProduct.Name;
    product.Price = updateProduct.Price;
    product.Language = updateProduct.Language;
    return Results.Ok(product);
}
);


app.MapPost("/products",(Products product ) =>
{
   Console.WriteLine("New Product");
   Console.WriteLine(product.Name + " " + product.Price +" " + product.Language);    
}
);


app.MapPost("/api/products/{id}",(int Id ) =>
{
   var product = products.Find(p => p.Id ==Id );
   if (product is null)
    return Results.NotFound("the product not found");
   products.Remove(product); 
   return Results.Ok("products is successfully deleted"); 
});

app.Run();
