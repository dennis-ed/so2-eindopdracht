namespace Kerstlijst.Domain.Models;

public class Persoon
{
    // Verborgen velden met de waarden
    private string _voornaam = string.Empty;
    private DateTime _geboortedatum;
    
    // Uniek ID om personen uit elkaar te houden (niet meer aanpasbaar)
    public Guid Id { get; init; }

    // Voornaam (verplicht)
    public string Voornaam
    {
        get => _voornaam;
        set
        {
            // Leeg of alleen spaties mag niet
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Voornaam is verplicht.");
            _voornaam = value.Trim();
        }
    }
    
    // Achternaam (optioneel)
    public string Achternaam { get; set; }
    
    // Geboortedatum (verplicht)
    public DateTime Geboortedatum
    {
        get => _geboortedatum;
        set
        {
            // Geboortedatum mag niet in de toekomst liggen
            if (value > DateTime.Today) throw new ArgumentException("Geboortedatum mag niet in de toekomst liggen.");
            _geboortedatum = value;
        }
    }
    
    // Constructor (uitgevoerd bij new Persoon(...)
    public Persoon(string voornaam, string achternaam, DateTime geboortedatum)
    {
        Id = Guid.NewGuid();
        Voornaam = voornaam;
        Achternaam = achternaam;
        Geboortedatum = geboortedatum;
    }
    
    // Leeftijd in volledige jaren
    public int BerekenLeeftijd()
    {
        // Verschil tussen jaartallen is de leeftijd
        int leeftijd = DateTime.Today.Year - Geboortedatum.Year;
        return leeftijd;
    }
}