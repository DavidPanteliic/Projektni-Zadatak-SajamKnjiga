// Source: OISISI, Vezbe 7, MVCExample/GUI/DTO/VehicleDTO.cs
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class BookDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string isbn = string.Empty;
    public string Isbn
    {
        get
        {
            return isbn;
        }
        set
        {
            if (value != isbn)
            {
                isbn = value;
                OnPropertyChanged("Isbn");
            }
        }
    }

    private string title = string.Empty;
    public string Title
    {
        get
        {
            return title;
        }
        set
        {
            if (value != title)
            {
                title = value;
                OnPropertyChanged("Title");
            }
        }
    }

    private string genre = string.Empty;
    public string Genre
    {
        get
        {
            return genre;
        }
        set
        {
            if (value != genre)
            {
                genre = value;
                OnPropertyChanged("Genre");
            }
        }
    }

    private int publicationYear;
    public int PublicationYear
    {
        get
        {
            return publicationYear;
        }
        set
        {
            if (value != publicationYear)
            {
                publicationYear = value;
                OnPropertyChanged("PublicationYear");
            }
        }
    }

    private decimal price;
    public decimal Price
    {
        get
        {
            return price;
        }
        set
        {
            if (value != price)
            {
                price = value;
                OnPropertyChanged("Price");
            }
        }
    }

    private int pageCount;
    public int PageCount
    {
        get
        {
            return pageCount;
        }
        set
        {
            if (value != pageCount)
            {
                pageCount = value;
                OnPropertyChanged("PageCount");
            }
        }
    }

    private int publisherId;
    public int PublisherId
    {
        get
        {
            return publisherId;
        }
        set
        {
            if (value != publisherId)
            {
                publisherId = value;
                OnPropertyChanged("PublisherId");
            }
        }
    }

    public BookDTO()
    {
    }

    public BookDTO(Book book)
    {
        Id = book.Id;
        isbn = book.Isbn;
        title = book.Title;
        genre = book.Genre;
        publicationYear = book.PublicationYear;
        price = book.Price;
        pageCount = book.PageCount;
        publisherId = book.PublisherId;
    }

    public Book ToBook()
    {
        Book book = new Book();
        book.Id = Id;
        book.Isbn = isbn;
        book.Title = title;
        book.Genre = genre;
        book.PublicationYear = publicationYear;
        book.Price = price;
        book.PageCount = pageCount;
        book.PublisherId = publisherId;
        return book;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}