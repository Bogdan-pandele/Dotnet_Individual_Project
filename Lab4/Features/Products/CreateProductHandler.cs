using Lab4.Persistence;
using Lab4.Validators;

namespace Lab4.Features.Products;

public class CreateProductHandler(ProductManagementContext dbContext, ILogger<CreateProductHandler> logger)
{
    private readonly ProductManagementContext  _dbContext = dbContext;
    
    public async Task<IResult> Handle(CreateProductProfileRequest request)
    {
        logger.LogInformation("Creating new product wtih Name: {ProductName}, Brand: {Brand}, Category: {Category}, SKU: {SKU}", request.Name
        , request.Brand, request.Category, request.SKU);
        
        var validator = new CreateProductValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        var newProduct = new Product
        (
            Name: request.Name,
            Brand :request.Brand,
            Price : request.Price,
            SKU : request.SKU,
            Category : request.Category,
            ReleaseDate : request.ReleaseDate,
            ImageUrl : request.ImageUrl,
            IsAvailable : request.StockQuantity > 0,
            StockQuantity : request.StockQuantity
        );

        _dbContext.Products.Add(newProduct);
        await _dbContext.SaveChangesAsync();
        logger.LogInformation("Created new product {ProductName}", newProduct.Name);
        
        return Results.Created($"/products/{newProduct.Name}", newProduct);
    }
}

