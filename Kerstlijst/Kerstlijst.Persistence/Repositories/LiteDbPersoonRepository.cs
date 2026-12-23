using Kerstlijst.Domain.Interfaces;
using Kerstlijst.Domain.Models;
using LiteDB;

namespace Kerstlijst.Persistence.Repositories;

public class LiteDbPersoonRepository : IPersoonRepository
{
    // Tabel met personen in DB
    private readonly ILiteCollection<Persoon> _personen;

    // Uitgevoerd bij maken van repository
    public LiteDbPersoonRepository(LiteDatabase database)
    {
        // Collectie personen nemen, als het niet bestaat dan maakt LiteDB ze bij de eerste persoon
        _personen = database.GetCollection<Persoon>("personen");
    }

    // Alle personen uit DB, omzetten naar lijst, niet aanpasbaar
    public IReadOnlyList<Persoon> GetAll()
    {
        return _personen.FindAll().ToList().AsReadOnly();
    }

    public Persoon? GetById(Guid id)
    {
        return _personen.FindById(id);
    }

    public void Add(Persoon persoon)
    {
        _personen.Insert(persoon);
    }

    public bool Update(Persoon persoon)
    {
        // Overschrijft persoon met zelfde ID
        return _personen.Update(persoon);
    }
}