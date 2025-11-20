using AutoMapper;
using FluentValidation;
using Lab4;
using Lab4.DTOs;
using Lab4.Features;
using Lab4.Features.Products;
using Lab4.Mappings;
using Lab4.Persistence;
using Lab4.Validators;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace ProductManagement.Tests;

public class CreateProductProfileTests : IDisposable
{
    private readonly ProductManagementContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateProductProfileRequest> _validator;
    private readonly Mock<ILogger<CreateProductHandler>> _loggerMock;
    private readonly CreateProductHandler _handler;
    
    public CreateProductProfileTests()
    {
        
        var options = new DbContextOptionsBuilder<ProductManagementContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new ProductManagementContext(options);

        var configExpression = new MapperConfigurationExpression();
        configExpression.AddProfile<AdvancedProductMappingProfile>();
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AdvancedProductMappingProfile>(); 
        }, loggerFactory);
        
        _mapper = new Mapper(mapperConfig);

        _validator = new CreateProductProfileValidator(
            new Mock<ILogger<CreateProductProfileValidator>>().Object,
            _dbContext
        );    

        _loggerMock = new Mock<ILogger<CreateProductHandler>>();

        _handler = new CreateProductHandler(_dbContext, _loggerMock.Object, _validator, _mapper);    
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    [Fact]
    public async Task Handle_ValidElectronicsProductRequest_CreatesProductWithCorrectMappings()
    {
        var request = new CreateProductProfileRequest(
            Name: "Smartphone X",
            Brand: "Tech Brand",
            SKU: "TBX-1000",
            Category: ProductCategory.Electronics,
            Price: 999.99m,
            ReleaseDate: new DateTime(2023, 1, 15),
            CreatedAt: DateTime.UtcNow.AddYears(-1),
            UpdatedAt: DateTime.UtcNow,
            ImageUrl: "http://example.com/smartphone.jpg",
            StockQuantity: 5
        );
        
        
        var result = await _handler.Handle(request);
        
        var createdResult = Assert.IsType<Created<ProductProFileDto>>(result);
        var dto = Assert.IsType<ProductProFileDto>(createdResult.Value);
        Assert.Equal("Electronics & Technology", dto.CategoryDisplayName);
        Assert.Equal("TE", dto.BrandInitials); 
        Assert.StartsWith("$", dto.FormattedPrice);
        Assert.True(dto.IsAvailable);

        _loggerMock.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()
            ),
            Times.AtLeastOnce
        );
    }

    [Fact]
    public async Task Handle_DuplicateSKU_ThrowsValidationExceptionWithLogging()
    {
        var existingProduct = new Product(
            Id: Guid.NewGuid(),
            Name: "Existing Product",
            Brand: "Existing Brand",
            SKU: "DUP-1000",
            Category: ProductCategory.Books,
            Price: 29.99m,
            ReleaseDate: DateTime.UtcNow.AddMonths(-6),
            CreatedAt: DateTime.UtcNow.AddMonths(-6),
            UpdatedAt: null,
            ImageUrl: null,
            IsAvailable: true,
            StockQuantity: 10
        );
        _dbContext.Products.Add(existingProduct);
        await _dbContext.SaveChangesAsync();

        var request = new CreateProductProfileRequest(
            Name: "New Product",
            Brand: "New Brand",
            SKU: "DUP-1000", 
            Category: ProductCategory.Books,
            Price: 39.99m,
            ReleaseDate: DateTime.UtcNow,
            CreatedAt: DateTime.UtcNow,
            UpdatedAt: null,
            ImageUrl: null,
            StockQuantity: 5
        );

        var exception = await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(request));

        Assert.Contains("SKU must be unique", exception.Message);

        _loggerMock.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Warning),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Validation failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()
            ),
            Times.AtLeastOnce
        );
    }

    [Fact]
    public async Task Handle_HomeProductRequest_AppliesDiscountAndConditionalMapping()
    {
        var request = new CreateProductProfileRequest(
            Name: "Vacuum Cleaner",
            Brand: "Home Brand",
            SKU: "HB-2000",
            Category: ProductCategory.Home,
            Price: 150.00m,
            ReleaseDate: new DateTime(2022, 5, 10),
            CreatedAt: DateTime.UtcNow.AddYears(-1),
            UpdatedAt: DateTime.UtcNow,
            ImageUrl: null,
            StockQuantity: 3
        );
        var result = await _handler.Handle(request);
        
        var createdResult = Assert.IsType<Created<ProductProFileDto>>(result);
        var dto = Assert.IsType<ProductProFileDto>(createdResult.Value);
        Assert.Equal("Home & Garden", dto.CategoryDisplayName);
        Assert.Equal(135m, dto.Price);    
        Assert.Null(dto.ImageUrl);
    }
}