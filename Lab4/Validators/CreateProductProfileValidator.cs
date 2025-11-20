using System.Text.RegularExpressions;
using FluentValidation;
using Lab4.Features;
using Lab4.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab4.Validators;

public class CreateProductProfileValidator : AbstractValidator<CreateProductProfileRequest>
{
    private readonly ILogger<CreateProductProfileValidator> _logger;
    private readonly ProductManagementContext _context;
    
    private readonly string[] _inappropriateWords = new[]
    {
        "bad",
        "illegal",
        "unlawful"
    };
    
    private readonly string[] _technologyKeywords = new[]
    {
        "computer",
        "laptop",
        "smartphone",
        "tablet",
        "camera",
        "headphones",
        "smartwatch",
        "monitor",
        "printer",
        "router"
    };
    
    private readonly string[] _inappropriateForHomeWords = new[]
    {
        "weapon",
        "explosive",
        "dangerous"
    };
    
    public CreateProductProfileValidator(ILogger<CreateProductProfileValidator> logger, ProductManagementContext context)
    {
        _logger = logger;
        _context = context;
        
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty")
            .MinimumLength(1)
            .MaximumLength(200)
            .Must(BeValidName).WithMessage("Name contains inappropriate content.")
            .MustAsync(BeUniqueName).WithMessage("Name must be unique");
        
        
        RuleFor(x => x.Brand).NotEmpty().WithMessage("Brand cannot be empty")
            .MinimumLength(2)
            .MaximumLength(100)
            .Must(BeValidBrand).WithMessage("Brand contains invalid characters.");
        
            
        
        
        RuleFor(x => x.SKU).NotEmpty().WithMessage("SKU cannot be empty")
            .Must(BeValidSKU).WithMessage("SKU format is invalid")
            .MustAsync(BeUniqueSKU).WithMessage("SKU must be unique");
        
        RuleFor(x => x.Category).IsInEnum().WithMessage("Category must be a valid category");
        
        
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0$")
            .LessThan(10000).WithMessage("Price must be less than 10000$");
        
        
        RuleFor(x => x.ReleaseDate).Must(date => date <= DateTime.UtcNow).WithMessage("Date cannot be in the future")
            .Must(date => date.Year >= 1900).WithMessage("Date cannot be before 1900");
        
        
        RuleFor(x => x.StockQuantity).Must(quantity => quantity > 0).WithMessage("Stock quantity cannot be negative")
            .LessThan(100000).WithMessage("Stock quantity must be less than 100000");
        
        RuleFor(x => x.ImageUrl)
            .Must(BeValidImageUrl).When(x => !string.IsNullOrEmpty(x.ImageUrl)).WithMessage("ImageUrl must be a valid image url");
        
        RuleFor(x => x)
            .MustAsync(PassBusinessRules).WithMessage("Business rules validation failed.");
        
        When(x => x.Category == ProductCategory.Electronics, () =>
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(50)
                .WithMessage("Electronics products must be at least $50");
            
            RuleFor(x => x.Name)
                .Must(ContainTechnologyKeywords)
                .WithMessage("Electronics products must contain technology-related keywords in the name.");
            
            RuleFor(x => x.ReleaseDate)
                .Must(date => date >= DateTime.UtcNow.AddYears(-5))
                .WithMessage("Electronics products must be released within the last 5 years.");
        });

        When(x => x.Category == ProductCategory.Home, () =>
        {
            RuleFor(x => x.Price)
                .LessThanOrEqualTo(200)
                .WithMessage("Home products must be at least $200");
            
            RuleFor(x => x.Name)
                .Must(BeApproproiateForHome)
                .WithMessage("Home products cannot contain inappropriate words in the name.");
        });

        When(x => x.Category == ProductCategory.Clothing, () =>
        {
            RuleFor(x => x.Brand)
                .MinimumLength(3)
                .WithMessage("Clothing brand names must be at least 3 characters long.");
        });
        
        RuleFor(x => x)
            .Must(x => x.Price <= 100 || x.StockQuantity <= 20)
            .WithMessage("Products priced above $100 cannot have stock quantities exceeding 20 units.");
    }

    private bool ContainTechnologyKeywords(string name)
    {
        return _technologyKeywords.Any(keyword => name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase));
    }
    
    private bool BeApproproiateForHome(string name)
    {
        return !_inappropriateForHomeWords.Any(word => name.Contains(word, StringComparison.InvariantCultureIgnoreCase));
    }
    
    private bool BeValidName(string name)
    {
        return !_inappropriateWords.Any(word => name.Contains(word, StringComparison.InvariantCultureIgnoreCase));
    }
    
    private async Task<bool> BeUniqueName(CreateProductProfileRequest request, string  name, CancellationToken cancellationToken)
    {
        return !await _context.Products.AnyAsync(p => p.Name == name && p.Brand == request.Brand, cancellationToken);
    }
    
    private bool BeValidBrand(string brand)
    {
        return Regex.IsMatch(brand, @"^[a-zA-Z0-9 .'-]+$");
    }

    private bool BeValidSKU(string sku)
    {
        return Regex.IsMatch(sku, @"^[A-Za-z0-9\-]{5,20}$");
    }

    private async Task<bool> BeUniqueSKU(string sku, CancellationToken cancellationToken)
    {
        return !await _context.Products.AnyAsync(p => p.SKU == sku, cancellationToken);
    }

    private bool BeValidImageUrl(string? url)
    {
        if (string.IsNullOrEmpty(url))
        {
            return true;
        }
        
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && 
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
               (url.EndsWith(".jpg") || url.EndsWith(".jpeg") || url.EndsWith(".png") ||
                url.EndsWith(".gif") || url.EndsWith(".webp"));
    }
    
    private async Task<bool> PassBusinessRules(CreateProductProfileRequest request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var todayCnt = await _context.Products.CountAsync(p => p.CreatedAt.Date == today, cancellationToken);

        if (todayCnt >= 500)
        {
            _logger.LogWarning("Daily product creation limit reached: {Count} products created today", todayCnt);
            return false;
        }

        if (request.Category == ProductCategory.Electronics && request.Price < 50)
        {
            _logger.LogWarning("Electronics product price too low: {Price}", request.Price);
            return false;
        }
        
        //restricted words for home

        if (request.Price > 500 && request.StockQuantity > 10)
        {
            _logger.LogWarning("Home product exceeds price and stock limits: Price {Price}, Stock {StockQuantity}", request.Price, request.StockQuantity);
            return false;
        }
        
        return true;
    }
}

