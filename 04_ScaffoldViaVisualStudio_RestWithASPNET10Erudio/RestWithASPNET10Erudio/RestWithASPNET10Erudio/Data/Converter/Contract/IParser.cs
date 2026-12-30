using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace RestWithASPNET10Erudio.Data.Converter.Contract;

// Responvável pela conversão entidade <> DTO
public interface IParser<O, D>
{
    D Parse(O origin);

    List<D> ParseList(List<O> origin);
}
