// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class BookController
{
    private readonly BookDAO _bookDao;
    private readonly PublisherDAO _publisherDao;
    private readonly BookAuthorDAO _bookAuthorDao;
    private readonly PurchaseDAO _purchaseDao;
    private readonly WishlistItemDAO _wishlistItemDao;

    public BookController(BookFairContext context)
    {
        _bookDao = context.BookDao;
        _publisherDao = context.PublisherDao;
        _bookAuthorDao = context.BookAuthorDao;
        _purchaseDao = context.PurchaseDao;
        _wishlistItemDao = context.WishlistItemDao;
    }

    public List<Book> GetAllBooks()
    {
        return _bookDao.GetAllBooks();
    }

    public Book? GetBookById(int id)
    {
        return _bookDao.GetBookById(id);
    }

    public Book Add(Book book)
    {
        CheckPublisher(book.PublisherId);
        return _bookDao.AddBook(book);
    }

    public Book? Update(Book book)
    {
        if (_bookDao.GetBookById(book.Id) is null)
        {
            return null;
        }

        CheckPublisher(book.PublisherId);
        return _bookDao.UpdateBook(book);
    }

    public Book? Delete(int id)
    {
        if (_bookDao.GetBookById(id) is null)
        {
            return null;
        }

        CheckBookNotInUse(id);
        return _bookDao.RemoveBook(id);
    }

    public void Subscribe(IObserver observer)
    {
        _bookDao.BookSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _bookDao.BookSubject.Unsubscribe(observer);
    }

    private void CheckPublisher(int publisherId)
    {
        if (_publisherDao.GetPublisherById(publisherId) is null)
        {
            throw new InvalidOperationException($"Izdavac sa ID {publisherId} ne postoji.");
        }
    }

    private void CheckBookNotInUse(int bookId)
    {
        int purchaseCount = _purchaseDao.GetPurchasesByBookId(bookId).Count;
        int authorCount = _bookAuthorDao.GetBookAuthorsByBookId(bookId).Count;
        int wishlistCount = _wishlistItemDao.GetWishlistItemsByBookId(bookId).Count;
        if (purchaseCount == 0 && authorCount == 0 && wishlistCount == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Knjiga ne moze da se obrise jer je povezana sa drugim podacima (kupovine: {purchaseCount}, autori: {authorCount}, liste zelja: {wishlistCount}).");
    }
}