using RestWithASPNET10Erudio.Data.DTO;
using RestWithASPNET10Erudio.Models;

namespace RestWithASPNET10Erudio.Services;

public interface IBookServices
{

    BookDTO Create(BookDTO book);
    List<BookDTO> ListAll();

    BookDTO FindOne(long id);

    BookDTO Update(BookDTO book);

    void Delete(long id);
}
