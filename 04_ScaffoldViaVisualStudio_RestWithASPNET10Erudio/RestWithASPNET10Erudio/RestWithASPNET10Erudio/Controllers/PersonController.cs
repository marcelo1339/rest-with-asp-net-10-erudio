using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10Erudio.Data.DTO;
using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Services;

namespace RestWithASPNET10Erudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private IPersonServices _personService;
        private readonly ILogger<PersonController> _logger;

        public PersonController(IPersonServices personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetPersons()
        {
            _logger.LogInformation("Fetching all 'persons' from database");
            return Ok(_personService.FindAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetPerson(long id)
        {
            _logger.LogInformation("Fetching person with id={id}", id);
            var person = _personService.FindById(id);
            if (person == null)
            {
                _logger.LogWarning("Person with id={id} not found", id);
                return NotFound("Person not found");
            }

            return Ok(person);
        }

        [HttpPost]
        public IActionResult CreatePerson([FromBody] PersonDTO person)
        {
            const string errCreatFirstName = "Failed to create person with info (firstname={FirstName})";
            
            _logger.LogInformation("Creating person with info (firstname: {FirstName})", person.FirstName);
            if (person == null)
            {
                _logger.LogError(errCreatFirstName, person.FirstName);
                return BadRequest("Not enough data to create person");
            }

            var createdPerson = _personService.Create(person);

            if (createdPerson == null)
            {
                _logger.LogError(errCreatFirstName, person.FirstName);
                return BadRequest("Not enough data to create person");
            }

            return Ok(createdPerson);
        }

        [HttpPut]
        public IActionResult UpdatePerson([FromBody] PersonDTO person)
        {
           
           const string errMsgFailedUptId = "Failed to update person with id={Id}";
           const string errNotNufData = "Not enough data to update person";

            _logger.LogInformation("Updating person with id={Id})", person.Id);
            if (person == null)
            {
                _logger.LogError(errMsgFailedUptId, person.Id);
                return BadRequest(errNotNufData);
            }

            var updatedPerson = _personService.Update(person);

            if (updatedPerson == null)
            {   
                _logger.LogError(errMsgFailedUptId, person.Id);
                return BadRequest(errNotNufData);
            }

            _logger.LogDebug("Person updated successfully (firstname={FirstName})", updatedPerson.FirstName);
            return Ok(updatedPerson);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePerson(long id)
        {
            _logger.LogInformation("Deleting person with id={id}", id);
            _personService.Delete(id);

            _logger.LogDebug("Person with id={id} deleted successfully", id);
            return NoContent();
        }
    }
}