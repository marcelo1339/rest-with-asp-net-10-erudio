using RestWithASPNET10Erudio.Models.Base;

namespace RestWithASPNET10Erudio.Repositories;

// O where T : BaseEntity indica uma restrição onde o tipo implementado deve
//ser do tipo Base Entity
public interface IRepository<T> where T : BaseEntity
{
    T Create(T item);

    List<T> FindAll();

    T FindById(long id);

    T Update(T item);

    void Delete(long id);

    bool Exists(long id);
}
