using RestWithASPNET10Erudio.Data.Converter.Implementation;
using RestWithASPNET10Erudio.Data.DTO;
using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Repositories;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class PersonServicesImplementation : IPersonServices
{
    private IRepository<Person> _personRepository;
    private readonly PersonConverter _converter;

    public PersonServicesImplementation(IRepository<Person> repository)
    {
        _personRepository = repository;
        _converter = new PersonConverter();
    }

    public List<PersonDTO> FindAll()
    {
        return _converter.ParseList(_personRepository.FindAll());
    }

    public PersonDTO FindById(long id)
    {
        return _converter.Parse(_personRepository.FindById(id));
    }

    public PersonDTO Create(PersonDTO person)
    {
        var convertedPerson = _converter.Parse(person);
        convertedPerson = _personRepository.Create(convertedPerson);
        return _converter.Parse(convertedPerson);
    }

    public PersonDTO Update(PersonDTO person)
    {
        var convertedPerson = _converter.Parse(person);
        convertedPerson = _personRepository.Update(convertedPerson);
        return _converter.Parse(convertedPerson);
    }

    public void Delete(long id)
    {
        _personRepository.Delete(id);
    }


}
