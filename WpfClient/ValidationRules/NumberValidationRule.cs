using System.Globalization;
using System.Windows.Controls;

namespace BookFair.WpfClient.ValidationRules;

public class NumberValidationRule : ValidationRule
{
    public bool AllowDecimal { get; set; }

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string text = (value as string ?? string.Empty).Trim();

        if (AllowDecimal)
        {
            if (decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _))
            {
                return ValidationResult.ValidResult;
            }

            return new ValidationResult(false, "Unesite broj, sa tačkom za decimale (npr. 1250.50).");
        }

        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _))
        {
            return ValidationResult.ValidResult;
        }

        return new ValidationResult(false, "Unesite ceo broj.");
    }
}
