using AutoMapper;
using FluentValidation;
using Lab4.DTOs;
using Lab4.Persistence;
using Lab4.Validators;
using Microsoft.EntityFrameworkCore;

namespace Lab4.Features.Products;

public class CreateProductHandler(ProductManagementContext dbContext, ILogger<CreateProductHandler> logger, IValidator<CreateProductProfileRequest> validator, IMapper mapper)
{
    
    public async Task<IResult> Handle(CreateProductProfileRequest request)
    {
        logger.LogInformation("Creating new product wtih Name: {ProductName}, Brand: {Brand}, Category: {Category}, SKU: {SKU}", request.Name
        , request.Brand, request.Category, request.SKU);
        
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        bool skuExists = await dbContext.Products.AnyAsync(p => p.SKU == request.SKU);
        if (skuExists)
        {
            return Results.Conflict($"Product with SKU {request.SKU} already exists");
        }
        
        var newProduct = mapper.Map<Product>(request);
        dbContext.Products.Add(newProduct);
        await dbContext.SaveChangesAsync();

        var dto = mapper.Map<ProductProFileDto>(newProduct);
        
        logger.LogInformation("Created new product {ProductName}", newProduct.Name);
        
        return Results.Created($"/products/{newProduct.Id}", dto);
    }
}

