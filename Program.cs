using FluentValidation;
using FluentValidation.AspNetCore;
using ShoppingCart.Middleware;
using ShoppingCart.Models.Validators;
using ShoppingCart.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();

// Register your ShoppingCart service
builder.Services.AddSingleton<IShoppingCartService,ShoppingCartService>();
builder.Services.AddSingleton<ICartTotalCalculator,DefaultCartCalculator>();

// Register validators
builder.Services.AddValidatorsFromAssemblyContaining<CartItemValidator>();

// Swagger/OpenAPI setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use the custom global exception handler
app.UseGlobalExceptionHandler();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();