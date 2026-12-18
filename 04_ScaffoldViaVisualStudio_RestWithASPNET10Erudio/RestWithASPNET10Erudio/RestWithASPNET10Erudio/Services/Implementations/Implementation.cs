using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Models.Context;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class PersonServicesImplementation : IPersonServices
{
    private MSSQLContext _context;

    public PersonServicesImplementation(MSSQLContext context)
    {
        _context = context;
    }

    public List<Person> FindAll()
    {
        return _context.Persons.ToList();
    }

    public Person FindById(long id)
    {
        return _context.Persons.Find(id);
    }

    public Person Create(Person person)
    {
        _context.Persons.Add(person);
        _context.SaveChanges();

        return person;
    }

    public Person Update(Person person)
    {
        var foundPerson = FindById(person.Id);

        if (foundPerson == null)
        {
            throw new KeyNotFoundException("Could not find person");
        }

        // Entrando na entidade, pegando os valores atuais e trocando para os novos
        _context.Entry(foundPerson).CurrentValues.SetValues(person);
        _context.SaveChanges();

        return person;
    }

    public void Delete(long id)
    {
        var foundPerson = FindById(id);

        if (foundPerson == null)
        {
            throw new KeyNotFoundException("Could not find person to delete");
        }

        _context.Remove(foundPerson);
        _context.SaveChanges();
    }


}
