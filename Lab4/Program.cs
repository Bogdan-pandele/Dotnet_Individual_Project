using FluentValidation;
using FluentValidation.AspNetCore;
using Lab4.Features;
using Lab4.Features.Products;
using Lab4.Mappings;
using Lab4.Persistence;
using Lab4.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<ProductManagementContext>(options =>
    options.UseSqlite("Data Source=productmanagement.db"));


builder.Services.AddAutoMapper( cfg => cfg.AddProfile<AdvancedProductMappingProfile>(),typeof(AdvancedProductMappingProfile));
builder.Services.AddScoped<IValidator<CreateProductProfileRequest>, CreateProductProfileValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductProfileValidator>();

builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        "v1", 
        new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Product Management API", 
            Version = "v1",
            Description = "Api for managing products",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "API Support",
                Email = "support@example.com"
            }
            
        });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductManagementContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI
    (c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Management API v1");
            c.RoutePrefix = string.Empty;
            c.DisplayRequestDuration();
            
        }
    );
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/products", async (CreateProductProfileRequest request, CreateProductHandler handler) =>
    await handler.Handle(request)).WithName("CreateProduct").WithTags("Products").WithSummary("Creates a new product profile");

app.Run();