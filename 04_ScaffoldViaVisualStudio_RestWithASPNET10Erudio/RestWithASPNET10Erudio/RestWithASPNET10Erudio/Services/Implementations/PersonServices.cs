using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Repositories;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class PersonServicesImplementation : IPersonServices
{
    private IRepository<Person> _personRepository;

    public PersonServicesImplementation(IRepository<Person> repository)
    {
        _personRepository = repository;
    }

    public List<Person> FindAll()
    {
        return _personRepository.FindAll();
    }

    public Person FindById(long id)
    {
        return _personRepository.FindById(id);
    }

    public Person Create(Person person)
    {
        return _personRepository.Create(person);
    }

    public Person Update(Person person)
    {
        return _personRepository.Update(person);
    }

    public void Delete(long id)
    {
        _personRepository.Delete(id);
    }


}
