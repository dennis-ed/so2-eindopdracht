using Kerstlijst.Domain.Interfaces;
using Kerstlijst.Domain.Models;
using LiteDB;

namespace Kerstlijst.Persistence.Repositories;

public class LiteDbGeschenkRepository : IGeschenkRepository
{
    private readonly ILiteCollection<Geschenk> _geschenken;

    public LiteDbGeschenkRepository(LiteDatabase database)
    {
        _geschenken = database.GetCollection<Geschenk>("geschenken");
    }

    public IReadOnlyList<Geschenk> GetAll()
    {
        return _geschenken.FindAll().ToList().AsReadOnly();
    }

    public Geschenk? GetById(Guid id)
    {
        return _geschenken.FindById(id);
    }

    public void Add(Geschenk geschenk)
    {
        _geschenken.Insert(geschenk);
    }

    public bool Update(Geschenk geschenk)
    {
        return _geschenken.Update(geschenk);
    }
}