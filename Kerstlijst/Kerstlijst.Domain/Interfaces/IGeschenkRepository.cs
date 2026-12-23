using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Interfaces;

public interface IGeschenkRepository
{
    IReadOnlyList<Geschenk> GetAll(); // Alle geschenken
    Geschenk? GetById(Guid id); // 1 geschenk opzoeken (? = niet gevonden)
    void Add(Geschenk geschenk); // Nieuw geschenk toevoegen
    bool Update(Geschenk geschenk); // Bestaand geschenk aanpassen (false = niet gevonden)
}