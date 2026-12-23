using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Interfaces;

public interface IPersoonRepository
{
    IReadOnlyList<Persoon> GetAll(); // Alle personen
    Persoon? GetById(Guid id); // 1 persoon opzoeken (? = niet gevonden)
    void Add(Persoon persoon); // Nieuwe persoon toevoegen
    bool Update(Persoon persoon); // Bestaande persoon aanpassen (false = niet gevonden)
}