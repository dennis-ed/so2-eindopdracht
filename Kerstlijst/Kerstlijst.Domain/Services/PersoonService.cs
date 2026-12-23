using CommunityToolkit.Mvvm.Messaging;
using Kerstlijst.Domain.Interfaces;
using Kerstlijst.Domain.Messages;
using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Services;

public class PersoonService : IPersoonService
{
    private readonly IPersoonRepository _repository; // Opslag
    private readonly IMessenger _messenger; // Messages
    
    // Repository & messenger meegegeven
    public PersoonService(IPersoonRepository repository, IMessenger messenger)
    {
        _repository = repository;
        _messenger = messenger;
    }
    
    // Doorvragen aan repository
    public IReadOnlyList<Persoon> GetAll()
    {
        return _repository.GetAll();
    }
    public Persoon? GetById (Guid id) {
        return _repository.GetById(id);
    }

    // Eerst bewaren, daarna message
    public void Add(Persoon persoon)
    {
        _repository.Add(persoon);
        _messenger.Send(new PersonenGewijzigdMessage());
    }
    public void Update(Persoon persoon)
    {
        _repository.Update(persoon);
        _messenger.Send(new PersonenGewijzigdMessage());
    }
}