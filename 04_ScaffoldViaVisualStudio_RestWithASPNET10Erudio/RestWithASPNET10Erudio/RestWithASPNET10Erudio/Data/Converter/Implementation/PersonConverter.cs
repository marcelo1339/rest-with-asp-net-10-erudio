using RestWithASPNET10Erudio.Data.Converter.Contract;
using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Data.DTO;

namespace RestWithASPNET10Erudio.Data.Converter.Implementation;

public class PersonConverter : IParser<Person, PersonDTO>, IParser<PersonDTO, Person>
{
    public Person Parse(PersonDTO origin)
    {
        if (origin is null) return null;
        
        return new Person
        {
            Id = origin.Id,
            FirstName = origin.FirstName,
            LastName = origin.LastName,
            Address = origin.Address,
            Gender = origin.Gender
        };
    }

    public PersonDTO Parse(Person origin)
    {
        if (origin is null) return null;
        
        return new PersonDTO
        {
            Id = origin.Id,
            FirstName = origin.FirstName,
            LastName = origin.LastName,
            Address = origin.Address,
            Gender = origin.Gender
        };
    }

    public List<Person> ParseList(List<PersonDTO> origin)
    {
        if (origin is null) return null;

        return [.. origin.Select(Parse)];
    }

    public List<PersonDTO> ParseList(List<Person> origin)
    {
        if (origin is null) return null;

        return [.. origin.Select(Parse)];
    }
}
