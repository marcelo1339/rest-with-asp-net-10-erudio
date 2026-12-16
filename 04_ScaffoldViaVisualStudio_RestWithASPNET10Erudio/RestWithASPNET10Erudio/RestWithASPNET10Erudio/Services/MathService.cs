using RestWithASPNET10Erudio.utils;
using RestWithASPNET10Erudio.numErrors;

namespace RestWithASPNET10Erudio.services;

public static class MathService
{
    public static decimal Sum(string[] strNumbers)
    {
        decimal sum = 0;
        foreach(string n in strNumbers)
        {
            sum += NumericUsefuls.ConvertToDecimal(n);
        }
        return sum;
    }

    public static decimal Subtract(string firstNumber, string secondNumber)
    {
        return NumericUsefuls.ConvertToDecimal(firstNumber) - NumericUsefuls.ConvertToDecimal(secondNumber);
    }

    public static decimal Multiply(string firstNumber, string secondNumber)
    {
        return NumericUsefuls.ConvertToDecimal(firstNumber) * NumericUsefuls.ConvertToDecimal(secondNumber);
    }

    public static decimal Divide(string firstNumber, string secondNumber)
    {
        if (NumericUsefuls.ConvertToDecimal(secondNumber) == 0)
        {
            throw new DivideByZeroException(NumErrors.DivisionByZero);
        }
        return NumericUsefuls.ConvertToDecimal(firstNumber) / NumericUsefuls.ConvertToDecimal(secondNumber);
    }

    public static decimal Mean(string[] strNumbers)
    {
        decimal sum = Sum(strNumbers);
        return sum / strNumbers.Length;
    }

    public static decimal SquareRoot(string strNumber)
    {
        if (NumericUsefuls.IsLessThanZero(strNumber))
        {
            throw new ArgumentException(NumErrors.NegativeNumber);
        }
        return (decimal) Math.Sqrt((double) NumericUsefuls.ConvertToDecimal(strNumber));
    }
}
