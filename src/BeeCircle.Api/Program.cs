using BeeCircle.Api.Features.Health;
using BeeCircle.Api.Features.Circles;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var api = app.MapGroup("/api");

var circles = new List<Circle> {
    new Circle { Id = 1, Name = "Circle 1", Description = "Description for Circle 1" },
    new Circle { Id = 2, Name = "Circle 2", Description = "Description for Circle 2" }
};

api.MapGet("/health", () =>
{
    var response = new HealthResponse("ok", DateTimeOffset.UtcNow);
    return TypedResults.Ok(response);
}).WithName("GetHealth");

api.MapGet("/circles", () =>
{
    return TypedResults.Ok(circles);
}).WithName("GetCircles");

api.MapGet("/circles/{id}", (int id) =>
{
    var circle = circles.FirstOrDefault(c => c.Id == id);
     if (circle is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(circle);
}).WithName("GetCircleById");

api.MapPost("/circles", (CreateCircleRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Name is required.");
    }
    if (request.Name.Length > 100)
    {
        return Results.BadRequest("Name cannot exceed 100 characters.");
    }

    var newCircle = new Circle
    {
        Id = circles.Max(c => c.Id) + 1,
        Name = request.Name,
        Description = request.Description
    };
    
    circles.Add(newCircle);
    return Results.Created($"/api/circles/{newCircle.Id}", newCircle);
}).WithName("CreateCircle");


api.MapPatch("/circles/{id}", (int id, UpdateCircleRequest request) =>
{
    var circle = circles.FirstOrDefault(c => c.Id == id);

    if (circle is null)
    {
        return Results.NotFound();
    }

    if (request.Name is not null)
    {
        circle.Name = request.Name;
    }

    if (request.Description is not null)
    {
        circle.Description = request.Description;
    }

    return Results.Ok(circle);
}).WithName("UpdateCircle");

app.Run();
