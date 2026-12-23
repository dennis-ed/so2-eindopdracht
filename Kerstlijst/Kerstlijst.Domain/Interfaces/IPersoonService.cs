using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Interfaces;

// Scherm applicatie vraagt iets, service regelt het
public interface IPersoonService
{
    IReadOnlyList<Persoon> GetAll();
    Persoon? GetById(Guid id);
    void Add(Persoon persoon);
    void Update(Persoon persoon);
}