using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Storage;

namespace BookFair.Core.DAO;

// Source: OISISI, Vezbe 3, CRUDExample (DAO pattern)

// Klasa za pristup podacima o adresama.
// Cuva listu adresa i koristi Storage za ucitavanje i cuvanje u fajl.
public class AddressDAO
{
    private readonly List<Address> _addresses;
    private readonly Storage<Address> _storage;
    private int _nextId;

    public Subject AddressSubject;

    public AddressDAO()
    {
        _storage = new Storage<Address>("addresses.txt");
        _addresses = _storage.Load();
        _nextId = _addresses.Count == 0 ? 0 : _addresses.Max(a => a.Id) + 1;
        AddressSubject = new Subject();
    }

    private int GenerateId()
    {
        return _nextId++;
    }

    public Address AddAddress(Address address)
    {
        _storage.Validate(address);

        address.Id = GenerateId();
        _addresses.Add(address);
        _storage.Save(_addresses);
        AddressSubject.NotifyObservers();
        return address;
    }

    public Address? UpdateAddress(Address address)
    {
        Address? oldAddress = GetAddressById(address.Id);
        if (oldAddress is null)
        {
            return null;
        }

        _storage.Validate(address);

        oldAddress.Street = address.Street;
        oldAddress.Number = address.Number;
        oldAddress.City = address.City;
        oldAddress.Country = address.Country;

        _storage.Save(_addresses);
        AddressSubject.NotifyObservers();
        return oldAddress;
    }

    public Address? RemoveAddress(int id)
    {
        Address? address = GetAddressById(id);
        if (address is null)
        {
            return null;
        }

        _addresses.Remove(address);
        _storage.Save(_addresses);
        AddressSubject.NotifyObservers();
        return address;
    }

    public Address? GetAddressById(int id)
    {
        return _addresses.Find(a => a.Id == id);
    }

    public List<Address> GetAllAddresses()
    {
        return _addresses;
    }
}
