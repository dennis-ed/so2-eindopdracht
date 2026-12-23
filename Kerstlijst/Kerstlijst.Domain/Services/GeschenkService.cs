using CommunityToolkit.Mvvm.Messaging;
using Kerstlijst.Domain.Interfaces;
using Kerstlijst.Domain.Messages;
using Kerstlijst.Domain.Models;

namespace Kerstlijst.Domain.Services;

public class GeschenkService : IGeschenkService
{
    private readonly IGeschenkRepository _repository;
    private readonly IMessenger _messenger;

    public GeschenkService(IGeschenkRepository repository, IMessenger messenger)
    {
        _repository = repository;
        _messenger = messenger;
    }

    public IReadOnlyList<Geschenk> GetAll()
    {
        return _repository.GetAll();
    }
    public Geschenk? GetById(Guid id)
    {
        return _repository.GetById(id);
    }

    public void Add(Geschenk geschenk)
    {
        _repository.Add(geschenk);
        _messenger.Send(new GeschenkGewijzigdMessage());
    }

    public void Update(Geschenk geschenk)
    {
        _repository.Add(geschenk);
        _messenger.Send(new GeschenkGewijzigdMessage());
    }
}