using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Repositories;
using RestWithASPNET10Erudio.Data.DTO;
using Mapster;

namespace RestWithASPNET10Erudio.Services.Implementations;

public class BookServices : IBookServices
{
    private IRepository<Book> _bookRepository;

    public BookServices(IRepository<Book> bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public BookDTO Create(BookDTO book)
    {
        var convertedBook = book.Adapt<Book>();
        convertedBook =_bookRepository.Create(convertedBook);
    
        return convertedBook.Adapt<BookDTO>();
    }

    public void Delete(long id)
    {
        _bookRepository.Delete(id);
    }

    public BookDTO FindOne(long id)
    {
        return _bookRepository.FindById(id).Adapt<BookDTO>();
    }

    public List<BookDTO> ListAll()
    {
        return _bookRepository.FindAll().Adapt<List<BookDTO>>();
    }

    public BookDTO Update(BookDTO book)
    {
        var convertedBook = book.Adapt<Book>();
        convertedBook =_bookRepository.Update(convertedBook);
    
        return convertedBook.Adapt<BookDTO>();
    }
}
