using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Storage;

namespace BookFair.Core.DAO;

// Source: OISISI, Vezbe 3, CRUDExample (DAO pattern)

// Klasa za pristup podacima o knjigama.
// Cuva listu knjiga i koristi Storage za ucitavanje i cuvanje u fajl.
public class BookDAO
{
    private readonly List<Book> _books;
    private readonly Storage<Book> _storage;
    private int _nextId;

    public Subject BookSubject;

    public BookDAO()
    {
        _storage = new Storage<Book>("books.txt");
        _books = _storage.Load();
        _nextId = _books.Count == 0 ? 0 : _books.Max(b => b.Id) + 1;
        BookSubject = new Subject();
    }

    private int GenerateId()
    {
        return _nextId++;
    }

    private string NormalizeIsbn(string isbn)
    {
        return isbn.Trim().Replace("-", "").ToUpperInvariant();
    }

    public Book AddBook(Book book)
    {
        _storage.Validate(book);
        if (GetBookByIsbn(book.Isbn) is not null)
        {
            throw new InvalidOperationException("Knjiga sa ovim ISBN brojem vec postoji.");
        }

        book.Id = GenerateId();
        _books.Add(book);
        _storage.Save(_books);
        BookSubject.NotifyObservers();
        return book;
    }

    public Book? UpdateBook(Book book)
    {
        Book? oldBook = GetBookById(book.Id);
        if (oldBook is null)
        {
            return null;
        }

        _storage.Validate(book);
        string normalizedIsbn = NormalizeIsbn(book.Isbn);
        if (_books.Any(b => b.Id != book.Id && NormalizeIsbn(b.Isbn) == normalizedIsbn))
        {
            throw new InvalidOperationException("Knjiga sa ovim ISBN brojem vec postoji.");
        }

        oldBook.Isbn = book.Isbn;
        oldBook.Title = book.Title;
        oldBook.Genre = book.Genre;
        oldBook.PublicationYear = book.PublicationYear;
        oldBook.Price = book.Price;
        oldBook.PageCount = book.PageCount;
        oldBook.PublisherId = book.PublisherId;

        _storage.Save(_books);
        BookSubject.NotifyObservers();
        return oldBook;
    }

    public Book? RemoveBook(int id)
    {
        Book? book = GetBookById(id);
        if (book is null)
        {
            return null;
        }

        _books.Remove(book);
        _storage.Save(_books);
        BookSubject.NotifyObservers();
        return book;
    }

    public Book? GetBookById(int id)
    {
        return _books.Find(b => b.Id == id);
    }

    public Book? GetBookByIsbn(string isbn)
    {
        string normalizedIsbn = NormalizeIsbn(isbn);
        return _books.Find(b => NormalizeIsbn(b.Isbn) == normalizedIsbn);
    }

    public List<Book> GetAllBooks()
    {
        return _books;
    }

    // Knjige jednog izdavaca
    public List<Book> GetBooksByPublisherId(int publisherId)
    {
        return _books.FindAll(b => b.PublisherId == publisherId);
    }
}
