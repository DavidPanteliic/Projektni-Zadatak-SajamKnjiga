using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;
using BookFair.WpfClient.DTO;
using BookFair.WpfClient.View;

namespace BookFair.WpfClient;

// Source: OISISI, Vezbe 7, MVCExample/GUI/MainWindow.xaml.cs
public partial class MainWindow : Window, IObserver
{
    private readonly BookFairContext _context;
    private readonly BookController _bookController;
    private readonly VisitorController _visitorController;
    private readonly AuthorController _authorController;
    private readonly PublisherController _publisherController;
    private readonly DispatcherTimer _timer;

    public ObservableCollection<BookDTO> Books { get; set; }
    public BookDTO? SelectedBook { get; set; }
    public ObservableCollection<VisitorDTO> Visitors { get; set; }
    public VisitorDTO? SelectedVisitor { get; set; }
    public ObservableCollection<AuthorDTO> Authors { get; set; }
    public AuthorDTO? SelectedAuthor { get; set; }

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _context = new BookFairContext();
        _bookController = new BookController(_context);
        _visitorController = new VisitorController(_context);
        _authorController = new AuthorController(_context);
        _publisherController = new PublisherController(_context);

        Books = new ObservableCollection<BookDTO>();
        Visitors = new ObservableCollection<VisitorDTO>();
        Authors = new ObservableCollection<AuthorDTO>();
        DataContext = this;

        _bookController.Subscribe(this);
        _visitorController.Subscribe(this);
        _authorController.Subscribe(this);
        Update();

        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
        _timer.Start();
        UpdateDateTime();
    }

    public void Update()
    {
        Books.Clear();
        foreach (Book book in _bookController.GetAllBooks())
        {
            Books.Add(new BookDTO(book));
        }

        Visitors.Clear();
        foreach (Visitor visitor in _visitorController.GetAllVisitors())
        {
            Visitors.Add(new VisitorDTO(visitor));
        }

        Authors.Clear();
        foreach (Author author in _authorController.GetAllAuthors())
        {
            Authors.Add(new AuthorDTO(author));
        }
    }

    private void Window_Closed(object sender, EventArgs e)
    {
        _bookController.Unsubscribe(this);
        _visitorController.Unsubscribe(this);
        _authorController.Unsubscribe(this);
        _timer.Stop();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdateDateTime();
    }

    private void UpdateDateTime()
    {
        DateTime now = DateTime.Now;
        DateTextBlock.Text = now.ToString("dd.MM.yyyy.");
        TimeTextBlock.Text = now.ToString("HH:mm:ss");
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.F1)
        {
            ShowAbout();
            e.Handled = true;
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.Control)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.N:
                AddEntity();
                break;
            case Key.S:
                SaveData();
                break;
            case Key.E:
                EditEntity();
                break;
            case Key.D:
                DeleteEntity();
                break;
            case Key.D1:
                VisitorsTab.IsSelected = true;
                break;
            case Key.D2:
                AuthorsTab.IsSelected = true;
                break;
            case Key.D3:
                BooksTab.IsSelected = true;
                break;
            case Key.D4:
                OpenPublishers();
                break;
            case Key.F:
                SearchTextBox.Focus();
                SearchTextBox.SelectAll();
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        AddEntity();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SaveData();
    }

    private void OpenVisitors_Click(object sender, RoutedEventArgs e)
    {
        VisitorsTab.IsSelected = true;
    }

    private void OpenBooks_Click(object sender, RoutedEventArgs e)
    {
        BooksTab.IsSelected = true;
    }

    private void OpenAuthors_Click(object sender, RoutedEventArgs e)
    {
        AuthorsTab.IsSelected = true;
    }

    private void OpenPublishers_Click(object sender, RoutedEventArgs e)
    {
        OpenPublishers();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        EditEntity();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        DeleteEntity();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        ShowAbout();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Pretraga će biti dostupna u sledećoj kontrolnoj tački.", "Pretraga",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Enter)
        {
            Search_Click(sender, e);
            e.Handled = true;
        }
    }

    private void OpenPublishers()
    {
        MessageBox.Show("Prozor za upravljanje izdavačima biće dostupan u sledećoj kontrolnoj tački.", "Izdavači",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowAbout()
    {
        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(2) ?? string.Empty;
        string text = $"Sajam knjiga, verzija {version}\n\n"
            + "Desktop aplikacija namenjena referentu sajma knjiga. Omogućava vođenje evidencije o posetiocima, "
            + "autorima, knjigama i izdavačima.\n\n"
            + "Autori:\n\n"
            + "David Pantelić (RA179-2024) - student 1. Radio je arhitekturu rešenja, serijalizaciju, posetioce, "
            + "kupovine i izdavače, a u grafičkom delu meni, statusnu traku i dijaloge za posetioce i knjige.\n\n"
            + "Milovan Velemir (RA118-2024) - student 2. Radio je autore, knjige i adrese, a u grafičkom delu "
            + "glavni prozor, traku sa alatkama, autore i prikaz i brisanje knjiga.";
        MessageBox.Show(text, "About", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void AddEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                ShowAddVisitor();
                break;
            case 1:
                ShowAddAuthor();
                break;
            case 2:
                ShowAddBook();
                break;
        }
    }

    private void EditEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                ShowEditVisitor();
                break;
            case 1:
                ShowEditAuthor();
                break;
            case 2:
                ShowEditBook();
                break;
        }
    }

    private void DeleteEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                DeleteVisitor();
                break;
            case 1:
                DeleteAuthor();
                break;
            case 2:
                DeleteBook();
                break;
        }
    }

    private void SaveData()
    {
        MessageBox.Show("Svi podaci su sačuvani. Svako dodavanje, izmena i brisanje se odmah upisuje u datoteke.",
            "Čuvanje podataka", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowAddVisitor()
    {
        AddVisitor addVisitor = new AddVisitor(_visitorController);
        addVisitor.Owner = this;
        addVisitor.ShowDialog();
    }

    private void ShowEditVisitor()
    {
        if (SelectedVisitor == null)
        {
            MessageBox.Show("Izaberite posetioca kog želite da izmenite.", "Izmena posetioca",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Visitor? visitor = _visitorController.GetVisitorById(SelectedVisitor.Id);
        if (visitor == null)
        {
            MessageBox.Show("Posetilac više ne postoji.", "Izmena posetioca",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        EditVisitor editVisitor = new EditVisitor(_visitorController, visitor);
        editVisitor.Owner = this;
        editVisitor.ShowDialog();
    }

    private void DeleteVisitor()
    {
        if (SelectedVisitor == null)
        {
            MessageBox.Show("Izaberite posetioca kog želite da obrišete.", "Brisanje posetioca",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        int visitorId = SelectedVisitor.Id;
        string message = $"Da li ste sigurni da želite da obrišete posetioca {SelectedVisitor.FirstName} {SelectedVisitor.LastName}?";
        MessageBoxButton btnMessageBox = MessageBoxButton.YesNo;
        MessageBoxImage icnMessageBox = MessageBoxImage.Warning;
        MessageBoxResult result = MessageBox.Show(message, "Brisanje posetioca", btnMessageBox, icnMessageBox);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            if (_visitorController.Delete(visitorId) == null)
            {
                MessageBox.Show("Posetilac više ne postoji.", "Brisanje posetioca",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Brisanje posetioca", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowAddBook()
    {
        if (_publisherController.GetAllPublishers().Count == 0)
        {
            MessageBox.Show("Knjiga ne može biti dodata jer u sistemu ne postoji nijedan izdavač.", "Dodavanje knjige",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        AddBook addBook = new AddBook(_bookController, _publisherController);
        addBook.Owner = this;
        addBook.ShowDialog();
    }

    private void ShowEditBook()
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Izaberite knjigu koju želite da izmenite.", "Izmena knjige",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Book? book = _bookController.GetBookById(SelectedBook.Id);
        if (book == null)
        {
            MessageBox.Show("Knjiga više ne postoji.", "Izmena knjige",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        EditBook editBook = new EditBook(_bookController, _publisherController, book);
        editBook.Owner = this;
        editBook.ShowDialog();
    }

    private void DeleteBook()
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Izaberite knjigu koju želite da obrišete.", "Brisanje knjige",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        int bookId = SelectedBook.Id;
        string message = $"Da li ste sigurni da želite da obrišete knjigu {SelectedBook.Title}?";
        MessageBoxButton btnMessageBox = MessageBoxButton.YesNo;
        MessageBoxImage icnMessageBox = MessageBoxImage.Warning;
        MessageBoxResult result = MessageBox.Show(message, "Brisanje knjige", btnMessageBox, icnMessageBox);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            if (_bookController.Delete(bookId) == null)
            {
                MessageBox.Show("Knjiga više ne postoji.", "Brisanje knjige",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowAddAuthor()
    {
        AddAuthor addAuthor = new AddAuthor(_authorController);
        addAuthor.Owner = this;
        addAuthor.ShowDialog();
    }

    private void ShowEditAuthor()
    {
        if (SelectedAuthor == null)
        {
            MessageBox.Show("Izaberite autora kog želite da izmenite.", "Izmena autora",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Author? author = _authorController.GetAuthorById(SelectedAuthor.Id);
        if (author == null)
        {
            MessageBox.Show("Autor više ne postoji.", "Izmena autora",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        EditAuthor editAuthor = new EditAuthor(_authorController, author);
        editAuthor.Owner = this;
        editAuthor.ShowDialog();
    }

    private void DeleteAuthor()
    {
        if (SelectedAuthor == null)
        {
            MessageBox.Show("Izaberite autora kog želite da obrišete.", "Brisanje autora",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        int authorId = SelectedAuthor.Id;
        string message = $"Da li ste sigurni da želite da obrišete autora {SelectedAuthor.FirstName} {SelectedAuthor.LastName}?";
        MessageBoxButton btnMessageBox = MessageBoxButton.YesNo;
        MessageBoxImage icnMessageBox = MessageBoxImage.Warning;
        MessageBoxResult result = MessageBox.Show(message, "Brisanje autora", btnMessageBox, icnMessageBox);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            if (_authorController.Delete(authorId) == null)
            {
                MessageBox.Show("Autor više ne postoji.", "Brisanje autora",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}