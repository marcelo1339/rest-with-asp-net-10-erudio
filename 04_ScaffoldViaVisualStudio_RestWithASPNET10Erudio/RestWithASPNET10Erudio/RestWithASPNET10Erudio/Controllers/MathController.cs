using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10Erudio.Services;
using RestWithASPNET10Erudio.numErrors;
using RestWithASPNET10Erudio.utils;

namespace RestWithASPNET10Erudio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {

        private readonly MathService _service;

        public MathController(MathService service)
        {
            _service = service;
        }

        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult GetSum(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var sum = _service.Sum(new string[] { firstNumber, secondNumber });
                return Ok(sum);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("subtract/{firstNumber}/{secondNumber}")]
        public IActionResult GetSubtract(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var subtraction = _service.Subtract(firstNumber, secondNumber);
                return Ok(subtraction);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("multiply/{firstNumber}/{secondNumber}")]
        public IActionResult GetMultiply(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var multiplication = _service.Multiply(firstNumber, secondNumber);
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
                var division = _service.Divide(firstNumber, secondNumber);
                return Ok(division);
            }

            return BadRequest(NumErrors.InvalidInput);
        }

        [HttpGet("mean/{firstNumber}/{secondNumber}")]
        public IActionResult GetMean(string firstNumber, string secondNumber)
        {
            if (NumericUsefuls.AreNumbers(new string[] { firstNumber, secondNumber }))
            {
                var mean = _service.Mean(new string[] { firstNumber, secondNumber });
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
                var sqrt = _service.SquareRoot(number);

                return Ok(sqrt);
            }

            return BadRequest(NumErrors.InvalidInput);
        }
    }
}