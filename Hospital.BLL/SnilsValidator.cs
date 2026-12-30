using System.Text.RegularExpressions;

namespace Hospital.BLL;

public static class SnilsValidator
{
    // Проверка формата XXX-XXX-XXX YY и контрольного числа
    public static bool IsValid(string snils, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(snils))
        {
            errorMessage = "СНИЛС не может быть пустым.";
            return false;
        }

        // Проверяем строгий формат XXX-XXX-XXX YY
        if (!Regex.IsMatch(snils, @"^\d{3}-\d{3}-\d{3} \d{2}$"))
        {
            errorMessage = "Неверный формат СНИЛС. Ожидается: XXX-XXX-XXX YY";
            return false;
        }

        // Оставляем только 11 цифр
        string digits = snils.Replace("-", "").Replace(" ", "");
        string numberPart = digits.Substring(0, 9);
        int controlNumber = int.Parse(digits.Substring(9, 2));

        // СНИЛС меньше или равный 001-001-998 не проверяется по контрольному числу
        if (long.Parse(numberPart) <= 1001998)
            return true;

        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int digit = numberPart[i] - '0';
            sum += digit * (9 - i);
        }

        int calculatedControl = sum % 101;
        if (calculatedControl == 100)
            calculatedControl = 0;

        if (calculatedControl != controlNumber)
        {
            errorMessage = $"Некорректное контрольное число СНИЛС (ожидалось {calculatedControl:D2}).";
            return false;
        }

        return true;
    }
}
