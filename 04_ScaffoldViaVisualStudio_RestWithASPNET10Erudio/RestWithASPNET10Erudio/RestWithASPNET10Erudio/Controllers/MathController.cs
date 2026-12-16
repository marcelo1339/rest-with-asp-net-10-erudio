using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10Erudio.services;
using RestWithASPNET10Erudio.numErrors;
using RestWithASPNET10Erudio.utils;

namespace RestWithASPNET10Erudio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult GetSum(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var sum = MathService.Sum(new string[] { firstNumber, secondNumber });
                return Ok(sum);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("subtract/{firstNumber}/{secondNumber}")]
        public IActionResult GetSubtract(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var subtraction = MathService.Subtract(firstNumber, secondNumber);
                return Ok(subtraction);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("multiply/{firstNumber}/{secondNumber}")]
        public IActionResult GetMultiply(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var multiplication = MathService.Multiply(firstNumber, secondNumber);
                return Ok(multiplication);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("divide/{firstNumber}/{secondNumber}")]
        public IActionResult GetDivide(string firstNumber, string secondNumber)
        {

            if (NumericUsefuls.ConvertToDecimal(secondNumber) == 0)
            {
                return BadRequest(NumErrors.DivisionByZero);
            }

            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var division = MathService.Divide(firstNumber, secondNumber);
                return Ok(division);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("mean/{firstNumber}/{secondNumber}")]
        public IActionResult GetMean(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var mean = MathService.Mean(new string[] { firstNumber, secondNumber });
                return Ok(mean);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("sqrt/{number}")]
        public IActionResult GetSqrt(string number)
        {
            if (NumericUsefuls.IsLessThanZero(number))
            {
                return BadRequest(NumErrors.NegativeNumber);
            }

            if (NumericUsefuls.AreNumbers(new string[] { number }))
            {
                var sqrt = MathService.SquareRoot(number);

                return Ok(sqrt);
            }

            return BadRequest(NumErrors.InvalidInput);
        }
    }
}