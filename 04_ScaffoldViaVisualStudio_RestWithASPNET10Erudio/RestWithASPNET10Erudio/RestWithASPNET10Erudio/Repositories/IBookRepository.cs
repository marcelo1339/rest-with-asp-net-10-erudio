using RestWithASPNET10Erudio.Models;

namespace RestWithASPNET10Erudio.Repositories;

public interface IBookRepository
{
    Book Create(Book book);

    List<Book> GetAll();

    Book FindById(long id);

    Book Update(Book book);

    void Delete(long id);
}
