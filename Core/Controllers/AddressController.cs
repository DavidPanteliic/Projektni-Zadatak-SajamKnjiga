// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class AddressController
{
    private readonly AddressDAO _addressDao;

    public AddressController(BookFairContext context)
    {
        _addressDao = context.AddressDao;
    }

    public List<Address> GetAllAddresses()
    {
        return _addressDao.GetAllAddresses();
    }

    public Address? GetAddressById(int id)
    {
        return _addressDao.GetAddressById(id);
    }

    public Address Add(Address address)
    {
        return _addressDao.AddAddress(address);
    }

    public Address? Update(Address address)
    {
        return _addressDao.UpdateAddress(address);
    }

    public void Subscribe(IObserver observer)
    {
        _addressDao.AddressSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _addressDao.AddressSubject.Unsubscribe(observer);
    }
}