using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lab4.ValidationAttributes;

public class ValidSKUAttribute : ValidationAttribute, IClientModelValidator
{
    public override bool IsValid(object? value)
    {
        if (value is not string sku)
        {
            return true;
        }
        
        sku.Replace(" ", "");
        
        return Regex.IsMatch(sku, @"^[A-Za-z0-9\-]{5,20}+$");
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.Add("data-val", "true");
        context.Attributes.Add("data-val-validsku", "SKU invalid");
        context.Attributes.Add("data-val-validsku-pattern", @"^[A-Za-z0-9\-]{5,20}$");
    }
}