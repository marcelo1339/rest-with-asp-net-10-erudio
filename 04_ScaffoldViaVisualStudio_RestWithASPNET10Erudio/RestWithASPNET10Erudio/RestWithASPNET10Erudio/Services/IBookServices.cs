using RestWithASPNET10Erudio.Models;

namespace RestWithASPNET10Erudio.Services;

public interface IBookServices
{

    Book Create(Book book);
    List<Book> ListAll();

    Book FindOne(long id);

    Book Update(Book book);

    void Delete(long id);
}
