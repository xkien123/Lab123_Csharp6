using System.Reflection;
using Lab2.Models;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Lab2 API", Version = "v1" });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

var products = new List<Product>
{
    new Product { Id = 1, Name = "Bút bi", Price = 5000 },
    new Product { Id = 2, Name = "Vở 100 trang", Price = 12000 },
    new Product { Id = 3, Name = "Thước kẻ", Price = 8000 }
};
int nextId = products.Max(p => p.Id) + 1;

// Lấy danh sách sản phẩm
app.MapGet("/api/products", () => Results.Ok(products))
    .WithName("GetProducts").WithTags("Product");

// Lấy sản phẩm theo Id
app.MapGet("/api/products/{id}", (int id) =>
{
    var p = products.FirstOrDefault(x => x.Id == id);
    return p is not null ? Results.Ok(p) : Results.NotFound();
}).WithName("GetProductById").WithTags("Product");

// Tạo mới sản phẩm
app.MapPost("/api/products", (Product product) =>
{
    var newProduct = new Product { Id = nextId++, Name = product.Name, Price = product.Price };
    products.Add(newProduct);
    return Results.Created($"/api/products/{newProduct.Id}", newProduct);
}).WithName("CreateProduct").WithTags("Product");

// Cập nhật sản phẩm
app.MapPut("/api/products/{id}", (int id, Product input) =>
{
    var idx = products.FindIndex(x => x.Id == id);
    if (idx == -1) return Results.NotFound();
    products[idx] = new Product { Id = id, Name = input.Name, Price = input.Price };
    return Results.Ok(products[idx]);
}).WithName("UpdateProduct").WithTags("Product");

// Xoá sản phẩm
app.MapDelete("/api/products/{id}", (int id) =>
{
    var idx = products.FindIndex(x => x.Id == id);
    if (idx == -1) return Results.NotFound();
    products.RemoveAt(idx);
    return Results.NoContent();
}).WithName("DeleteProduct").WithTags("Product");

app.Run();
