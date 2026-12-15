namespace RestWithASPNET10Erudio.services;

public static class MathService
{
    public static decimal Sum(string[] strNumbers)
    {
        decimal sum = 0;
        foreach(string n in strNumbers)
        {
            sum += ConvertToDecimal(n);
        }
        return sum;
    }

    public static decimal Subtract(string firstNumber, string secondNumber)
    {
        return ConvertToDecimal(firstNumber) - ConvertToDecimal(secondNumber);
    }

    public static decimal Multiply(string firstNumber, string secondNumber)
    {
        return ConvertToDecimal(firstNumber) * ConvertToDecimal(secondNumber);
    }

    public static decimal Divide(string firstNumber, string secondNumber)
    {
        return ConvertToDecimal(firstNumber) / ConvertToDecimal(secondNumber);
    }

    public static decimal Mean(string[] strNumbers)
    {
        decimal sum = Sum(strNumbers);
        return sum / strNumbers.Length;
    }

    public static decimal SquareRoot(string strNumber)
    {
        return (decimal) Math.Sqrt((double) ConvertToDecimal(strNumber));
    }

    private static bool IsNumeric(string strNumber)
    {
        bool isNumber = double.TryParse(
            strNumber,
            System.Globalization.NumberStyles.Any,
            System.Globalization.NumberFormatInfo.InvariantInfo,
            out _
        );

        return isNumber;
    }

    public static decimal ConvertToDecimal(string strNumber)
    {
        decimal decimalValue;
        bool canBeConverted = decimal.TryParse(
            strNumber,
            System.Globalization.NumberStyles.Any,
            System.Globalization.NumberFormatInfo.InvariantInfo,
            out decimalValue
        );

        if (canBeConverted)
        {
            return decimalValue; 
        }

        return -1M;
    }

    public static bool AreNumbers(string[] strNumbers)
    {
        foreach (string n in strNumbers)
        {
            if (!IsNumeric(n))
            {
                return false;
            }
        }
        return true;
    }
}
