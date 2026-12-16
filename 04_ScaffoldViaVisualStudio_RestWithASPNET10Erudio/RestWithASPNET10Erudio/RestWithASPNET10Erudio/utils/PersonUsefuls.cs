using RestWithASPNET10Erudio.Models;
namespace RestWithASPNET10Erudio.utils;

public class PersonUsefuls
{
    public static Person MockPerson(int i)
    {
        return new Person
        {
            Id= new Random().Next(1, 1000),
            FirstName=$"Marcelo {i}",
            LastName="Amaral",
            Address="São Paulo, Brasil",
            Gender="Male"
        };
    }
}
