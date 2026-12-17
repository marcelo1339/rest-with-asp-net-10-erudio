using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Services;

namespace RestWithASPNET10Erudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private IPersonServices _personService;

        public PersonController(IPersonServices personService)
        {
            _personService = personService;
        }

        [HttpGet]
        public IActionResult GetPersons()
        {
            return Ok(_personService.FindAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetPerson(long id)
        {
            var person = _personService.FindById(id);
            if (person == null)
            {
                return NotFound("Person not found");
            }

            return Ok(person);
        }

        [HttpPost]
        public IActionResult CreatePerson([FromBody] Person person)
        {
            if (person == null)
            {
                return BadRequest("Not enough data to create person");
            }

            var createdPerson = _personService.Create(person);
            return Ok(createdPerson);
        }

        [HttpPut]
        public IActionResult UpdatePerson([FromBody] Person person)
        {
            if (person == null)
            {
                return BadRequest("Not enough data to update person");
            }

            var updatedPerson = _personService.Update(person);
            return Ok(updatedPerson);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePerson(long id)
        {
            _personService.Delete(id);
            return NoContent();
        }
    }
}