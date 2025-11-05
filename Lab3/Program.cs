using Lab3.Dtos;
using Lab3.Models;
using Lab3.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Lab3 API", Version = "v1" });
});

builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/products", (IProductService svc) => Results.Ok(svc.GetAll()))
    .WithTags("Products");

app.MapGet("/products/{id}", (int id, IProductService svc) =>
{
    var p = svc.GetById(id);
    return p is not null ? Results.Ok(p) : Results.NotFound();
}).WithTags("Products");

app.MapPost("/products", (Product product, IProductService svc) =>
{
    var created = svc.Add(product);
    return Results.Created($"/products/{created.Id}", created);
}).WithTags("Products");

app.MapPut("/products/{id}", (int id, Product product, IProductService svc) =>
{
    var updated = svc.Update(id, product);
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
}).WithTags("Products");

app.MapDelete("/products/{id}", (int id, IProductService svc) =>
{
    return svc.Delete(id) ? Results.NoContent() : Results.NotFound();
}).WithTags("Products");

app.MapGet("/orders", (IOrderService svc) => Results.Ok(svc.GetAll()))
    .WithTags("Orders");

app.MapGet("/orders/{id}", (int id, IOrderService svc) =>
{
    var o = svc.GetById(id);
    return o is not null ? Results.Ok(o) : Results.NotFound();
}).WithTags("Orders");

app.MapPost("/orders", (CreateOrderRequest req, IOrderService svc) =>
{
    var created = svc.Add(req.CustomerName, req.ProductIds);
    return Results.Created($"/orders/{created.Id}", created);
}).WithTags("Orders");

app.MapDelete("/orders/{id}", (int id, IOrderService svc) =>
{
    return svc.Delete(id) ? Results.NoContent() : Results.NotFound();
}).WithTags("Orders");

app.Run();
