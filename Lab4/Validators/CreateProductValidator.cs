using FluentValidation;
using Lab4.Features;

namespace Lab4.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductProfileRequest>
{
    
    private readonly ILogger<CreateProductValidator> _logger;
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty")
            .MinimumLength(1).WithMessage("Name must be at least 1 characters long")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");
        RuleFor(x => x.Brand).NotEmpty().WithMessage("Brand cannot be empty")
            .MinimumLength(2).WithMessage("Brand must be at least 2 characters long");
        RuleFor(x => x.SKU).NotEmpty().WithMessage("SKU cannot be empty");
        RuleFor(x => x.Category).IsInEnum().WithMessage("Category must be a valid category");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0$")
            .LessThan(10000).WithMessage("Price must be less than 10000$");
        RuleFor(x => x.ReleaseDate).Must(date => date <= DateTime.UtcNow).WithMessage("Date cannot be in the future")
            .Must(date => date.Year >= 1900).WithMessage("Date cannot be before 1900");
        RuleFor(x => x.StockQuantity).Must(quantity => quantity > 0).WithMessage("Stock quantity cannot be negative")
            .LessThan(100000).WithMessage("Stock quantity must be less than 100000");
        //RuleFor(x => x.ImageUrl)
        
    }
    
    //Implementare functii custom pentru validare 
}

