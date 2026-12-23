namespace Kerstlijst.Domain.Models;

public class Geschenk
{
    private string _titel = string.Empty; // Begint met lege stringwaarde, veiliger dan null
    private decimal? _prijs; // Mag leeg zijn
    
    public Guid Id { get; init; }

    public string Titel
    {
        get => _titel;
        set
        {
            // Leeg of alleen spaties mag niet
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Titel is verplicht.");
            _titel = value.Trim();
        }
    }

    public decimal? Prijs
    {
        get => _prijs;
        set
        {
            if (value < 0) throw new ArgumentException("Prijs mag niet negatief zijn.");
            _prijs = value;
        }
    }
    
    // Optionele velden
    public string Omschrijving { get; set; } = string.Empty;
    public string AfbeeldingUrl { get; set; } = string.Empty;
    
    // ID ontvanger, null want niemand kan nog gekozen worden
    public Guid? OntvangerId { get; set; }
    
    // Nieuw geschenk heeft dus minstens titel nodig
    public Geschenk(string titel)
    {
        Id = Guid.NewGuid();
        Titel = titel;
    }
}