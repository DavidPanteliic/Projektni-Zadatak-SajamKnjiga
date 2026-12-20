// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Serialization;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class AuthorController
{
    private readonly AuthorDAO _authorDao;
    private readonly AddressDAO _addressDao;
    private readonly VisitorDAO _visitorDao;
    private readonly BookAuthorDAO _bookAuthorDao;
    private readonly PublisherDAO _publisherDao;

    public AuthorController(BookFairContext context)
    {
        _authorDao = context.AuthorDao;
        _addressDao = context.AddressDao;
        _visitorDao = context.VisitorDao;
        _bookAuthorDao = context.BookAuthorDao;
        _publisherDao = context.PublisherDao;
    }

    public List<Author> GetAllAuthors()
    {
        return _authorDao.GetAllAuthors();
    }

    public Author? GetAuthorById(int id)
    {
        return _authorDao.GetAuthorById(id);
    }

    public Author Add(Author author, Address address)
    {
        if (_authorDao.GetAuthorByIdCardNumber(author.IdCardNumber) is not null)
        {
            throw new InvalidOperationException("Autor sa ovim brojem licne karte vec postoji.");
        }

        CheckSerialization(author, address);

        author.AddressId = _addressDao.AddAddress(address).Id;
        return _authorDao.AddAuthor(author);
    }

    public Author? Update(Author author, Address address)
    {
        Author? oldAuthor = _authorDao.GetAuthorById(author.Id);
        if (oldAuthor is null)
        {
            return null;
        }

        if (_authorDao.GetAllAuthors().Any(a => a.Id != author.Id && a.IdCardNumber == author.IdCardNumber))
        {
            throw new InvalidOperationException("Autor sa ovim brojem licne karte vec postoji.");
        }

        CheckHeadAuthorExperience(author);
        CheckSerialization(author, address);

        author.AddressId = SaveAddress(oldAuthor, address);
        return _authorDao.UpdateAuthor(author);
    }

    public Author? Delete(int id)
    {
        if (_authorDao.GetAuthorById(id) is null)
        {
            return null;
        }

        CheckAuthorNotInUse(id);
        return _authorDao.RemoveAuthor(id);
    }

    public void Subscribe(IObserver observer)
    {
        _authorDao.AuthorSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _authorDao.AuthorSubject.Unsubscribe(observer);
    }

    private int SaveAddress(Author oldAuthor, Address address)
    {
        Address? oldAddress = _addressDao.GetAddressById(oldAuthor.AddressId);
        if (oldAddress is not null && IsSameAddress(oldAddress, address))
        {
            return oldAddress.Id;
        }

        if (oldAddress is null || IsAddressShared(oldAddress.Id, oldAuthor.Id))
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

    private bool IsAddressShared(int addressId, int authorId)
    {
        bool usedByAuthor = _authorDao.GetAllAuthors().Any(a => a.Id != authorId && a.AddressId == addressId);
        bool usedByVisitor = _visitorDao.GetAllVisitors().Any(v => v.AddressId == addressId);
        return usedByAuthor || usedByVisitor;
    }

    private void CheckSerialization(Author author, Address address)
    {
        new Serializer<Author>().Validate(author);
        new Serializer<Address>().Validate(address);
    }

    private void CheckHeadAuthorExperience(Author author)
    {
        List<Publisher> headOf = _publisherDao.GetAllPublishers().FindAll(p => p.HeadAuthorId == author.Id);
        if (headOf.Count == 0 || author.YearsOfExperience >= PublisherService.MinHeadAuthorExperience)
        {
            return;
        }

        string names = string.Join(", ", headOf.Select(p => p.Name));
        throw new InvalidOperationException(
            $"Autor je sef izdavaca ({names}) i mora imati najmanje {PublisherService.MinHeadAuthorExperience} godina iskustva.");
    }

    private void CheckAuthorNotInUse(int authorId)
    {
        int bookCount = _bookAuthorDao.GetBookAuthorsByAuthorId(authorId).Count;
        int publisherCount = _publisherDao.GetAllPublishers().FindAll(p => p.HeadAuthorId == authorId).Count;
        if (bookCount == 0 && publisherCount == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Autor ne moze da se obrise jer je povezan sa drugim podacima (knjige: {bookCount}, sef izdavaca: {publisherCount}).");
    }
}