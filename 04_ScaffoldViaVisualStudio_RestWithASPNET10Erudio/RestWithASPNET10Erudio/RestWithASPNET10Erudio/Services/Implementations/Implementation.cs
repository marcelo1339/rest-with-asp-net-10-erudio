using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.utils;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class PersonServicesImplementation : IPersonServices
{
    public Person FindById(long id)
    {
        return PersonUsefuls.MockPerson((int)id);
    }

    public List<Person> FindAll()
    {
        List<Person> persons = new List<Person>();
        for (int i = 0; i < 8; i++)
        {
            persons.Add(PersonUsefuls.MockPerson(i));
        }
    
        return persons;
    }

    public Person Create(Person person)
    {
        person.Id = new Random().Next(1, 1000);
        return person;
    }

    public Person Update(Person person)
    {
        return person;
    }

    public void Delete(long id)
    {
        // No implementation needed for mock
    }


}
