using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10Erudio.Data.DTO;
using RestWithASPNET10Erudio.Services;

namespace RestWithASPNET10Erudio.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController: ControllerBase
{

    private IBookServices _bookService;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookServices bookServices, ILogger<BookController> logger)
    {
        _bookService = bookServices;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("Fetching all books from db.");
        return Ok(_bookService.ListAll());
    }

    [HttpPost]
    public IActionResult Create([FromBody] BookDTO book)
    {
                
        if (string.IsNullOrEmpty(book.Title))
        {
            return BadRequest("Book title is required.");
        }
        
        if (string.IsNullOrEmpty(book.Author))
        {
            return BadRequest("Book author is required.");
        }
        
        if (string.IsNullOrEmpty(book.Price.ToString()) || book.Price < 0)
        {
            return BadRequest("Book price is required and must be >= 0.");
        }

        if (string.IsNullOrEmpty(book.LaunchDate.ToString()))
        {
            return BadRequest("Book launch date is required.");
        }

        _logger.LogInformation($"Creating book '{book.Title}'.");

        return Ok(_bookService.Create(book));
    }

    [HttpPut]
    public IActionResult Update([FromBody] BookDTO book)
    {
                        
        if (string.IsNullOrEmpty(book.Title))
        {
            return BadRequest("Book title is required.");
        }
        
        if (string.IsNullOrEmpty(book.Author))
        {
            return BadRequest("Book author is required.");
        }
        
        if (string.IsNullOrEmpty(book.Price.ToString()) || book.Price < 0)
        {
            return BadRequest("Book price is required and must be >= 0.");
        }

        if (string.IsNullOrEmpty(book.LaunchDate.ToString()))
        {
            return BadRequest("Book launch date is required.");
        }
        
        _logger.LogInformation($"Updating book '{book.Title}'.");
        
        return Ok(_bookService.Update(book));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] long id)
    {
        _logger.LogInformation($"Attempting to delete book with id: {id}.");

        _bookService.Delete(id);

        _logger.LogInformation($"Book with id: {id} deleted.");

        return NoContent();
    }

    [HttpGet("{id}")]
    public IActionResult GetBook([FromRoute] long id)
    {
        _logger.LogInformation($"Fething book with id: {id}.");
        return Ok(_bookService.FindOne(id));
    }
}
