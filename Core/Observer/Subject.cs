// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Observer/Subject.cs
namespace BookFair.Core.Observer;

public class Subject
{
    private List<IObserver> _observers;

    public Subject()
    {
        _observers = new List<IObserver>();
    }

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers.ToList())
        {
            observer.Update();
        }
    }
}