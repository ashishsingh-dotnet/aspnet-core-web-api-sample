# ASP.NET Core Web API Sample

A clean, beginner-friendly ASP.NET Core Web API demonstrating CRUD endpoints, model validation, Entity Framework Core and Swagger/OpenAPI.

> Original sample code only — no confidential or client data. In-memory/sample data is used for illustration.

## Features

- RESTful `Products` CRUD endpoints (`GET`, `POST`, `PUT`, `DELETE`)
- Data-annotation validation with proper `400` / `404` responses
- Async EF Core queries with `AsNoTracking()` for read paths
- Dependency injection and controller-based routing
- Swagger UI for testing endpoints

## Run locally

```bash
dotnet new webapi -n ProductApi
cd ProductApi
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet run
# Open https://localhost:<port>/swagger
```

## Example: ProductsController

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Products.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products.FindAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        var product = new Product { Name = dto.Name, Price = dto.Price };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record ProductDto(
    [Required, StringLength(100)] string Name,
    [Range(0.01, 1000000)] decimal Price);
```

## API endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` | Get one product |
| POST | `/api/products` | Create product |
| DELETE | `/api/products/{id}` | Delete product |

## Author

Ashish Kumar Singh — .NET & React Developer, Greater Noida.
