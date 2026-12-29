using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Repositories;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class BookServices : IBookServices
{
    private IBookRepository _bookRepository;

    public BookServices(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public Book Create(Book book)
    {
        return _bookRepository.Create(book);
    }

    public void Delete(long id)
    {
        _bookRepository.Delete(id);
    }

    public Book FindOne(long id)
    {
        return _bookRepository.FindById(id);
    }

    public List<Book> ListAll()
    {
        return _bookRepository.GetAll();
    }

    public Book Update(Book book)
    {
        return _bookRepository.Update(book);
    }
}
