// Source: OISISI, Vezbe 8, ValidationExample/GUI/View/AddVehicle.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.View;

public partial class EditBook : Window
{
    public BookDTO Book { get; set; }
    public List<Publisher> Publishers { get; set; }

    private readonly BookController _bookController;

    public EditBook(BookController bookController, PublisherController publisherController, Book book)
    {
        InitializeComponent();
        Book = new BookDTO(book);
        Publishers = publisherController.GetAllPublishers();
        if (publisherController.GetPublisherById(Book.PublisherId) == null)
        {
            Book.PublisherId = -1;
        }

        DataContext = this;
        _bookController = bookController;

        Book.PropertyChanged += Book_PropertyChanged;
        UpdateConfirmButton();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Book.IsValid)
        {
            MessageBox.Show("Knjiga ne može biti izmenjena. Nisu sva polja ispravno popunjena.", "Izmena knjige",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (_bookController.Update(Book.ToBook()) == null)
            {
                MessageBox.Show("Knjiga više ne postoji.", "Izmena knjige",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Izmena knjige", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Book_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void Input_Error(object? sender, ValidationErrorEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton()
    {
        ConfirmButton.IsEnabled = Book.IsValid
            && !Validation.GetHasError(PublicationYearTextBox)
            && !Validation.GetHasError(PriceTextBox)
            && !Validation.GetHasError(PageCountTextBox);
    }
}
