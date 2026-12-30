using Microsoft.EntityFrameworkCore;
using RestWithASPNET10Erudio.Models.Base;
using RestWithASPNET10Erudio.Models.Context;

namespace RestWithASPNET10Erudio.Repositories.Implementation;

public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{

    private MSSQLContext _context;
    private DbSet<T> _dataSet;
    public GenericRepository(MSSQLContext context)
    {
        _context = context;
        _dataSet = context.Set<T>();
    }

    public T Create(T item)
    {
        _dataSet.Add(item);
        _context.SaveChanges();

        return item;
    }

    public void Delete(long id)
    {
        var foundItem = FindById(id);
        
        if (foundItem is null)
        {
            throw new KeyNotFoundException("Could not find item to delete.");
        }

        _dataSet.Remove(foundItem);
        _context.SaveChanges();
    }

    public bool Exists(long id)
    {
        return _dataSet.Any(e => e.Id == id);
    }

    public T FindById(long id)
    {
        return _dataSet.Find(id);
    }

    public List<T> FindAll()
    {
        return _dataSet.ToList();
    }

    public T Update(T item)
    {
        var foundItem = FindById(item.Id);

        if (foundItem is null)
        {
            throw new KeyNotFoundException("Could not find item");
        }

        _context.Entry(foundItem).CurrentValues.SetValues(item);
        _context.SaveChanges();

        return item;
    }
}
