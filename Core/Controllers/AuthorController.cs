// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class AuthorController
{
    private readonly AuthorDAO _authorDao;
    private readonly AddressDAO _addressDao;
    private readonly BookAuthorDAO _bookAuthorDao;
    private readonly PublisherDAO _publisherDao;

    public AuthorController(BookFairContext context)
    {
        _authorDao = context.AuthorDao;
        _addressDao = context.AddressDao;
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

    public Author Add(Author author)
    {
        CheckAddress(author.AddressId);
        return _authorDao.AddAuthor(author);
    }

    public Author? Update(Author author)
    {
        if (_authorDao.GetAuthorById(author.Id) is null)
        {
            return null;
        }

        CheckAddress(author.AddressId);
        CheckHeadAuthorExperience(author);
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

    private void CheckAddress(int addressId)
    {
        if (_addressDao.GetAddressById(addressId) is null)
        {
            throw new InvalidOperationException($"Adresa sa ID {addressId} ne postoji.");
        }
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