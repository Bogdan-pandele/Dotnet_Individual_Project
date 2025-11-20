using System.ComponentModel.DataAnnotations;

namespace Lab4.ValidationAttributes;

public class PriceRangeAttribute : ValidationAttribute
{
    private readonly decimal _minPrice;
    private readonly decimal _maxPrice;
    public PriceRangeAttribute(double minPrice, double maxPrice)
    {
        _minPrice = (decimal)minPrice;
        _maxPrice = (decimal)maxPrice;
        
        ErrorMessage = $"Price must be between {_minPrice:C2} and {_maxPrice:C2}";
    }
    
    public override bool IsValid(object value)
    {
        if (value is decimal price)
        {
            return price >= _minPrice && price <= _maxPrice;
        }

        return false;
    }
}