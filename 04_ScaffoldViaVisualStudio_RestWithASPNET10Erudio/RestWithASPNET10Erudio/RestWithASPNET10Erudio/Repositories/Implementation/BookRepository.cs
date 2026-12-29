using RestWithASPNET10Erudio.Models;
using RestWithASPNET10Erudio.Models.Context;

namespace RestWithASPNET10Erudio.Repositories.Implementation;

public class BookRepository : IBookRepository
{
    private MSSQLContext _context;

    public BookRepository(MSSQLContext context)
    {
        _context = context;
    }
    
    public Book Create(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();

        return book;
    }

    public void Delete(long id)
    {
        var foundBook = FindById(id);

        if (foundBook == null)
        {
            throw new KeyNotFoundException("Could not find book to delete.");
        }

        _context.Books.Remove(foundBook);
        _context.SaveChanges();

    }

    public Book FindById(long id)
    {
        return _context.Books.Find(id);
    }

    public List<Book> GetAll()
    {
        return _context.Books.ToList();
    }

    public Book Update(Book book)
    {
        var foundBook = FindById(book.Id);

        if (foundBook == null)
        {
            throw new KeyNotFoundException("Could not find book to delete.");
        }

        _context.Books.Entry(foundBook).CurrentValues.SetValues(book);
        _context.SaveChanges();

        return book;

    }
}
