// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class VisitorController
{
    private readonly VisitorDAO _visitorDao;
    private readonly AddressDAO _addressDao;
    private readonly AuthorDAO _authorDao;
    private readonly PurchaseDAO _purchaseDao;
    private readonly WishlistItemDAO _wishlistItemDao;

    public VisitorController(BookFairContext context)
    {
        _visitorDao = context.VisitorDao;
        _addressDao = context.AddressDao;
        _authorDao = context.AuthorDao;
        _purchaseDao = context.PurchaseDao;
        _wishlistItemDao = context.WishlistItemDao;
    }

    public List<Visitor> GetAllVisitors()
    {
        return _visitorDao.GetAllVisitors();
    }

    public Visitor? GetVisitorById(int id)
    {
        return _visitorDao.GetVisitorById(id);
    }

    public Visitor Add(Visitor visitor, Address address)
    {
        if (_visitorDao.GetVisitorByCardNumber(visitor.CardNumber) is not null)
        {
            throw new InvalidOperationException("Posetilac sa ovim brojem clanske karte vec postoji.");
        }

        visitor.AddressId = _addressDao.AddAddress(address).Id;
        return _visitorDao.AddVisitor(visitor);
    }

    public Visitor? Update(Visitor visitor, Address address)
    {
        Visitor? oldVisitor = _visitorDao.GetVisitorById(visitor.Id);
        if (oldVisitor is null)
        {
            return null;
        }

        Visitor? sameCard = _visitorDao.GetVisitorByCardNumber(visitor.CardNumber);
        if (sameCard is not null && sameCard.Id != visitor.Id)
        {
            throw new InvalidOperationException("Posetilac sa ovim brojem clanske karte vec postoji.");
        }

        visitor.AddressId = SaveAddress(oldVisitor, address);
        return _visitorDao.UpdateVisitor(visitor);
    }

    public Visitor? Delete(int id)
    {
        if (_visitorDao.GetVisitorById(id) is null)
        {
            return null;
        }

        CheckVisitorNotInUse(id);
        return _visitorDao.RemoveVisitor(id);
    }

    public void Subscribe(IObserver observer)
    {
        _visitorDao.VisitorSubject.Subscribe(observer);
        _addressDao.AddressSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _visitorDao.VisitorSubject.Unsubscribe(observer);
        _addressDao.AddressSubject.Unsubscribe(observer);
    }

    private int SaveAddress(Visitor oldVisitor, Address address)
    {
        Address? oldAddress = _addressDao.GetAddressById(oldVisitor.AddressId);
        if (oldAddress is not null && IsSameAddress(oldAddress, address))
        {
            return oldAddress.Id;
        }

        if (oldAddress is null || IsAddressShared(oldAddress.Id, oldVisitor.Id))
        {
            return _addressDao.AddAddress(address).Id;
        }

        address.Id = oldAddress.Id;
        _addressDao.UpdateAddress(address);
        return oldAddress.Id;
    }

    private bool IsSameAddress(Address first, Address second)
    {
        return first.Street == second.Street
            && first.Number == second.Number
            && first.City == second.City
            && first.Country == second.Country;
    }

    private bool IsAddressShared(int addressId, int visitorId)
    {
        bool usedByVisitor = _visitorDao.GetAllVisitors().Any(v => v.Id != visitorId && v.AddressId == addressId);
        bool usedByAuthor = _authorDao.GetAllAuthors().Any(a => a.AddressId == addressId);
        return usedByVisitor || usedByAuthor;
    }

    private void CheckVisitorNotInUse(int visitorId)
    {
        int purchaseCount = _purchaseDao.GetPurchasesByVisitorId(visitorId).Count;
        int wishlistCount = _wishlistItemDao.GetWishlistItemsByVisitorId(visitorId).Count;
        if (purchaseCount == 0 && wishlistCount == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Posetilac ne moze da se obrise jer je povezan sa drugim podacima (kupovine: {purchaseCount}, lista zelja: {wishlistCount}).");
    }
}
