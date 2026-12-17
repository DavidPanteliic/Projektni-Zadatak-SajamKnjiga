// Source: OISISI, Vezbe 8, ValidationExample/GUI/DTO/VehicleDTO.cs
using System.ComponentModel;
using System.Text.RegularExpressions;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class BookDTO : INotifyPropertyChanged, IDataErrorInfo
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

    public string Error => string.Empty;

    private readonly Regex _isbnRegex = new Regex(@"^(\d{9}[\dXx]|97[89]\d{10})$");
    private readonly Regex _genreRegex = new Regex(@"^\p{L}+([ '-]+\p{L}+)*$");

    public string this[string columnName]
    {
        get
        {
            if (columnName == "Isbn")
            {
                if (string.IsNullOrWhiteSpace(Isbn))
                    return "ISBN je obavezan.";

                if (!_isbnRegex.IsMatch(Isbn.Trim().Replace("-", "")))
                    return "ISBN mora imati 10 ili 13 cifara (npr. 978-86-7436-123-4).";
            }
            else if (columnName == "Title")
            {
                if (string.IsNullOrWhiteSpace(Title))
                    return "Naziv je obavezan.";

                if (Title.Contains('|') || Title.Contains('\n') || Title.Contains('\r'))
                    return "Naziv ne sme sadržati znak '|' ni prelazak u novi red.";
            }
            else if (columnName == "Genre")
            {
                if (string.IsNullOrWhiteSpace(Genre))
                    return "Žanr je obavezan.";

                if (!_genreRegex.IsMatch(Genre.Trim()))
                    return "Žanr može sadržati samo slova.";
            }
            else if (columnName == "PublicationYear")
            {
                if (PublicationYear < 1 || PublicationYear > DateTime.Today.Year)
                    return $"Godina izdanja mora biti između 1 i {DateTime.Today.Year}.";
            }
            else if (columnName == "Price")
            {
                if (Price <= 0)
                    return "Cena mora biti veća od nule.";
            }
            else if (columnName == "PageCount")
            {
                if (PageCount <= 0)
                    return "Broj strana mora biti veći od nule.";
            }
            else if (columnName == "PublisherId")
            {
                if (PublisherId < 0)
                    return "Izdavač je obavezan.";
            }
            return string.Empty;
        }
    }

    private readonly string[] _validatedProperties =
    {
        "Isbn", "Title", "Genre", "PublicationYear", "Price", "PageCount", "PublisherId"
    };

    public bool IsValid
    {
        get
        {
            foreach (var property in _validatedProperties)
            {
                if (this[property] != string.Empty)
                    return false;
            }

            return true;
        }
    }

    public BookDTO()
    {
        publisherId = -1;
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
        book.Isbn = isbn.Trim();
        book.Title = title.Trim();
        book.Genre = genre.Trim();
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