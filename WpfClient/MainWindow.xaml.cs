using System.Collections.ObjectModel;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.Core.Services;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient;

// Source: OISISI, Vezbe 7, MVCExample/GUI/MainWindow.xaml.cs
public partial class MainWindow : Window, IObserver
{
    private readonly BookFairContext _context;
    private readonly BookController _bookController;

    public ObservableCollection<BookDTO> Books { get; set; }
    public BookDTO? SelectedBook { get; set; }

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _context = new BookFairContext();
        _bookController = new BookController(_context);

        Books = new ObservableCollection<BookDTO>();
        DataContext = this;

        _bookController.Subscribe(this);
        Update();
    }

    public void Update()
    {
        Books.Clear();
        foreach (Book book in _bookController.GetAllBooks())
        {
            Books.Add(new BookDTO(book));
        }
    }

    private void Window_Closed(object sender, EventArgs e)
    {
        _bookController.Unsubscribe(this);
    }

    private void AddEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
        }
    }

    private void EditEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
        }
    }

    private void DeleteEntity()
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
        }
    }

    private void SaveData()
    {
    }
}