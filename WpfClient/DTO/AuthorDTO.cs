// Source: OISISI, Vezbe 8, ValidationExample/GUI/DTO/VehicleDTO.cs
using System.ComponentModel;
using System.Text.RegularExpressions;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class AuthorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }

    public int AddressId { get; set; }

    private string firstName = string.Empty;
    public string FirstName
    {
        get
        {
            return firstName;
        }
        set
        {
            if (value != firstName)
            {
                firstName = value;
                OnPropertyChanged("FirstName");
            }
        }
    }

    private string lastName = string.Empty;
    public string LastName
    {
        get
        {
            return lastName;
        }
        set
        {
            if (value != lastName)
            {
                lastName = value;
                OnPropertyChanged("LastName");
            }
        }
    }

    private DateTime? dateOfBirth;
    public DateTime? DateOfBirth
    {
        get
        {
            return dateOfBirth;
        }
        set
        {
            if (value != dateOfBirth)
            {
                dateOfBirth = value;
                OnPropertyChanged("DateOfBirth");
            }
        }
    }

    private string phone = string.Empty;
    public string Phone
    {
        get
        {
            return phone;
        }
        set
        {
            if (value != phone)
            {
                phone = value;
                OnPropertyChanged("Phone");
            }
        }
    }

    private string email = string.Empty;
    public string Email
    {
        get
        {
            return email;
        }
        set
        {
            if (value != email)
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }
    }

    private string idCardNumber = string.Empty;
    public string IdCardNumber
    {
        get
        {
            return idCardNumber;
        }
        set
        {
            if (value != idCardNumber)
            {
                idCardNumber = value;
                OnPropertyChanged("IdCardNumber");
            }
        }
    }

    private int yearsOfExperience;
    public int YearsOfExperience
    {
        get
        {
            return yearsOfExperience;
        }
        set
        {
            if (value != yearsOfExperience)
            {
                yearsOfExperience = value;
                OnPropertyChanged("YearsOfExperience");
            }
        }
    }

    private string street = string.Empty;
    public string Street
    {
        get
        {
            return street;
        }
        set
        {
            if (value != street)
            {
                street = value;
                OnPropertyChanged("Street");
            }
        }
    }

    private string number = string.Empty;
    public string Number
    {
        get
        {
            return number;
        }
        set
        {
            if (value != number)
            {
                number = value;
                OnPropertyChanged("Number");
            }
        }
    }

    private string city = string.Empty;
    public string City
    {
        get
        {
            return city;
        }
        set
        {
            if (value != city)
            {
                city = value;
                OnPropertyChanged("City");
            }
        }
    }

    private string country = string.Empty;
    public string Country
    {
        get
        {
            return country;
        }
        set
        {
            if (value != country)
            {
                country = value;
                OnPropertyChanged("Country");
            }
        }
    }

    public string Error => string.Empty;

    private readonly Regex _nameRegex = new Regex(@"^\p{L}+([ '-]\p{L}+)*$");
    private readonly Regex _phoneRegex = new Regex(@"^\+?\d[\d /-]{4,18}\d$");
    private readonly Regex _emailRegex = new Regex(@"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$");
    private readonly Regex _idCardNumberRegex = new Regex(@"^\d+$");
    private readonly Regex _streetRegex = new Regex(@"^[\p{L}\d]+([ .'-]+[\p{L}\d]+)*\.?$");
    private readonly Regex _numberRegex = new Regex(@"^[\p{L}\d]+([/-][\p{L}\d]+)*$");
    private readonly Regex _placeRegex = new Regex(@"^\p{L}+([ .'-]+\p{L}+)*$");

    public string this[string columnName]
    {
        get
        {
            if (columnName == "FirstName")
            {
                if (string.IsNullOrWhiteSpace(FirstName))
                    return "Ime je obavezno.";

                if (!_nameRegex.IsMatch(FirstName.Trim()))
                    return "Ime može sadržati samo slova.";
            }
            else if (columnName == "LastName")
            {
                if (string.IsNullOrWhiteSpace(LastName))
                    return "Prezime je obavezno.";

                if (!_nameRegex.IsMatch(LastName.Trim()))
                    return "Prezime može sadržati samo slova.";
            }
            else if (columnName == "DateOfBirth")
            {
                if (DateOfBirth == null)
                    return "Datum rođenja je obavezan.";

                if (DateOfBirth.Value.Date > DateTime.Today)
                    return "Datum rođenja ne može biti u budućnosti.";

                if (DateOfBirth.Value.Year < 1900)
                    return "Datum rođenja nije ispravan.";
            }
            else if (columnName == "Phone")
            {
                if (string.IsNullOrWhiteSpace(Phone))
                    return "Telefon je obavezan.";

                if (!_phoneRegex.IsMatch(Phone.Trim()))
                    return "Telefon nije u ispravnom formatu.";
            }
            else if (columnName == "Email")
            {
                if (string.IsNullOrWhiteSpace(Email))
                    return "E-mejl je obavezan.";

                if (!_emailRegex.IsMatch(Email.Trim()))
                    return "E-mejl nije u ispravnom formatu.";
            }
            else if (columnName == "IdCardNumber")
            {
                if (string.IsNullOrWhiteSpace(IdCardNumber))
                    return "Broj lične karte je obavezan.";

                if (!_idCardNumberRegex.IsMatch(IdCardNumber.Trim()))
                    return "Broj lične karte može sadržati samo cifre.";
            }
            else if (columnName == "YearsOfExperience")
            {
                if (YearsOfExperience < 0)
                    return "Godine iskustva ne mogu biti negativne.";
            }
            else if (columnName == "Street")
            {
                if (string.IsNullOrWhiteSpace(Street))
                    return "Ulica je obavezna.";

                if (!_streetRegex.IsMatch(Street.Trim()))
                    return "Ulica nije u ispravnom formatu.";
            }
            else if (columnName == "Number")
            {
                if (string.IsNullOrWhiteSpace(Number))
                    return "Broj je obavezan.";

                if (!_numberRegex.IsMatch(Number.Trim()))
                    return "Broj nije u ispravnom formatu.";
            }
            else if (columnName == "City")
            {
                if (string.IsNullOrWhiteSpace(City))
                    return "Grad je obavezan.";

                if (!_placeRegex.IsMatch(City.Trim()))
                    return "Grad može sadržati samo slova.";
            }
            else if (columnName == "Country")
            {
                if (string.IsNullOrWhiteSpace(Country))
                    return "Država je obavezna.";

                if (!_placeRegex.IsMatch(Country.Trim()))
                    return "Država može sadržati samo slova.";
            }
            return string.Empty;
        }
    }

    private readonly string[] _validatedProperties =
    {
        "FirstName", "LastName", "DateOfBirth", "Phone", "Email", "IdCardNumber",
        "YearsOfExperience", "Street", "Number", "City", "Country"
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

    public AuthorDTO()
    {
    }

    public AuthorDTO(Author author)
    {
        Id = author.Id;
        AddressId = author.AddressId;
        firstName = author.FirstName;
        lastName = author.LastName;
        dateOfBirth = author.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        phone = author.Phone;
        email = author.Email;
        idCardNumber = author.IdCardNumber;
        yearsOfExperience = author.YearsOfExperience;

        if (author.Address != null)
        {
            street = author.Address.Street;
            number = author.Address.Number;
            city = author.Address.City;
            country = author.Address.Country;
        }
    }

    public Author ToAuthor()
    {
        Author author = new Author();
        author.Id = Id;
        author.AddressId = AddressId;
        author.FirstName = firstName.Trim();
        author.LastName = lastName.Trim();
        author.DateOfBirth = DateOnly.FromDateTime(dateOfBirth.GetValueOrDefault());
        author.Phone = phone.Trim();
        author.Email = email.Trim();
        author.IdCardNumber = idCardNumber.Trim();
        author.YearsOfExperience = yearsOfExperience;
        return author;
    }

    public Address ToAddress()
    {
        Address address = new Address();
        address.Id = AddressId;
        address.Street = street.Trim();
        address.Number = number.Trim();
        address.City = city.Trim();
        address.Country = country.Trim();
        return address;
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