using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Kerstlijst.ViewModels;

// Object wordt hier niet gemaakt, andere ViewModels erven hiervan, deze klasse heeft alleen gemeenschappelijk code die elke ViewModel nodig heeft
// INotifyPropertyChanged gaat melden als een waarde verandert
public abstract class ViewModelBase : INotifyPropertyChanged
{
    // Scherm luistert naar event en reageert door veranderde waarde te lezen en tonen
    public event PropertyChangedEventHandler PropertyChanged;

    // CallerMemberName gaat zelf naam property invullen
    public void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        // Scherm weet welke waarde tonen, bv. "Titel"
        PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Nieuwe waarde bewaren en melden
    // Elke type mogelijk, echte veld wordt aangepast (niet kopie) naar nieuwe waarde
    public bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;

        // Nieuwe waarde opslaan
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}