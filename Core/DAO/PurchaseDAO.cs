using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Storage;

namespace BookFair.Core.DAO;

// Source: OISISI, Vezbe 3, CRUDExample (DAO pattern)

// Klasa za pristup podacima o kupovinama.
// Cuva listu kupovina i koristi Storage za ucitavanje i cuvanje u fajl.
public class PurchaseDAO
{
    private const int MinRating = 1;
    private const int MaxRating = 5;

    private readonly List<Purchase> _purchases;
    private readonly Storage<Purchase> _storage;
    private int _nextId;

    public Subject PurchaseSubject;

    public PurchaseDAO()
    {
        _storage = new Storage<Purchase>("purchases.txt");
        _purchases = _storage.Load();
        _nextId = _purchases.Count == 0 ? 0 : _purchases.Max(p => p.Id) + 1;
        PurchaseSubject = new Subject();
    }

    private int GenerateId()
    {
        return _nextId++;
    }

    public Purchase AddPurchase(Purchase purchase)
    {
        _storage.Validate(purchase);
        CheckRating(purchase.Rating);

        purchase.Id = GenerateId();
        _purchases.Add(purchase);
        _storage.Save(_purchases);
        PurchaseSubject.NotifyObservers();
        return purchase;
    }

    public Purchase? UpdatePurchase(Purchase purchase)
    {
        Purchase? oldPurchase = GetPurchaseById(purchase.Id);
        if (oldPurchase is null)
        {
            return null;
        }

        _storage.Validate(purchase);
        CheckRating(purchase.Rating);

        oldPurchase.VisitorId = purchase.VisitorId;
        oldPurchase.BookId = purchase.BookId;
        oldPurchase.PurchaseDate = purchase.PurchaseDate;
        oldPurchase.Rating = purchase.Rating;
        oldPurchase.Comment = purchase.Comment;

        _storage.Save(_purchases);
        PurchaseSubject.NotifyObservers();
        return oldPurchase;
    }

    public Purchase? RemovePurchase(int id)
    {
        Purchase? purchase = GetPurchaseById(id);
        if (purchase is null)
        {
            return null;
        }

        _purchases.Remove(purchase);
        _storage.Save(_purchases);
        PurchaseSubject.NotifyObservers();
        return purchase;
    }

    public Purchase? GetPurchaseById(int id)
    {
        return _purchases.Find(p => p.Id == id);
    }

    public List<Purchase> GetAllPurchases()
    {
        return _purchases;
    }

    // Kupovine jednog posetioca
    public List<Purchase> GetPurchasesByVisitorId(int visitorId)
    {
        return _purchases.FindAll(p => p.VisitorId == visitorId);
    }

    // Kupovine jedne knjige
    public List<Purchase> GetPurchasesByBookId(int bookId)
    {
        return _purchases.FindAll(p => p.BookId == bookId);
    }

    private static void CheckRating(int rating)
    {
        if (rating < MinRating || rating > MaxRating)
        {
            throw new ArgumentOutOfRangeException(nameof(rating), $"Ocena mora biti od {MinRating} do {MaxRating}.");
        }
    }
}
