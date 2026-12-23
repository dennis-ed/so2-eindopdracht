using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Interfaces;

public interface IGeschenkService
{
    IReadOnlyList<Geschenk> GetAll();
    Geschenk? GetById(Guid id);
    void Add(Geschenk persoon);
    void Update(Geschenk persoon);
}