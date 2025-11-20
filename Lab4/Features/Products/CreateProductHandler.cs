using System.Diagnostics;
using AutoMapper;
using FluentValidation;
using Lab4.DTOs;
using Lab4.Logging;
using Lab4.Persistence;
using Lab4.Validators;
using Microsoft.EntityFrameworkCore;

namespace Lab4.Features.Products;

public class CreateProductHandler(ProductManagementContext dbContext, ILogger<CreateProductHandler> logger, IValidator<CreateProductProfileRequest> validator, IMapper mapper)
{
    
    public async Task<IResult> Handle(CreateProductProfileRequest request)
    {
        var operationID = Guid.NewGuid().ToString("N").Substring(0, 8);
        var startTime = DateTime.UtcNow;
        Stopwatch validationStopwatch = null;
        Stopwatch dbStopWatch = null;
        
        using (logger.BeginScope("OperationID: {OperationID}", operationID))
        {
            logger.LogInformation(eventId:(int)LogEvents.ProductCreationStarted ,"Creating new product wtih Name: {ProductName}, Brand: {Brand}, Category: {Category}, SKU: {SKU}", request.Name
                , request.Brand, request.Category, request.SKU);
        
            validationStopwatch = Stopwatch.StartNew();
            var validationResult = await validator.ValidateAsync(request);
            validationStopwatch.Stop();
            if (!validationResult.IsValid)
            {
                logger.LogWarning(eventId: (int)LogEvents.ProductCreationFailed, "Validation failed for product creation: {Errors}", validationResult.Errors);
                throw new ValidationException(validationResult.Errors);
            }
        
            bool skuExists = await dbContext.Products.AnyAsync(p => p.SKU == request.SKU);
            logger.LogInformation(eventId: (int)LogEvents.SKUValidationPerformed, "SKU validation performed for SKU: {SKU}, Exists: {Exists}", request.SKU, skuExists);
            
            if (skuExists)
            {
                return Results.Conflict($"Product with SKU {request.SKU} already exists");
            }
        
            dbStopWatch = Stopwatch.StartNew();
            
            var newProduct = mapper.Map<Product>(request);
            
            logger.LogInformation(eventId: (int)LogEvents.DatabaseOperationStarted, "Starting database operation to add new product: {ProductName}", newProduct.Name);
            
            dbContext.Products.Add(newProduct);
            await dbContext.SaveChangesAsync();
            
            dbStopWatch.Stop();
            
            logger.LogInformation(eventId:(int)LogEvents.DatabaseOperationCompleted, "Database operation completed for product: {ProductName}", newProduct.Name);

            var totalDuration = DateTime.UtcNow - startTime;
            
            var productCreationMetrics = new ProductCreationMetrics
            (
                operationID,
                newProduct.Name,
                newProduct.SKU,
                newProduct.Category,
                validationStopwatch.Elapsed,
                dbStopWatch.Elapsed,
                totalDuration,
                true,
                null
            );
            
            logger.LogProductCreationMetrics(productCreationMetrics);
            
            var dto = mapper.Map<ProductProFileDto>(newProduct);
            
            return Results.Created($"/products/{newProduct.Id}", dto);
        }
            
    }
}

