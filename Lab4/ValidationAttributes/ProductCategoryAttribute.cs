using System.ComponentModel.DataAnnotations;

namespace Lab4.ValidationAttributes;

public class ProductCategoryAttribute : ValidationAttribute
{
    private readonly ProductCategory[] _allowed;

    public ProductCategoryAttribute(ProductCategory[] allowed)
    {
        _allowed = allowed;
        ErrorMessage = $"Category must be one of the following: {string.Join(", ", allowed)}";
    } 

    public override bool IsValid(object value)
    {
        if (value is ProductCategory category)
        {
            return _allowed.Contains(category);
        }
        
        return false;   
    }
}