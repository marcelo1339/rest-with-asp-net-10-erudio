namespace RestWithASPNET10Erudio.utils;

public class NumericUsefuls
{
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

    public static bool IsLessThanZero(string strNumber)
    {
        decimal number = ConvertToDecimal(strNumber);
        return number < 0;
    }
}
