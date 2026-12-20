// Source: OISISI, Vezbe 8, ValidationExample/GUI/View/AddVehicle.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.View;

public partial class AddAuthor : Window
{
    public AuthorDTO Author { get; set; }

    private readonly AuthorController _authorController;

    public AddAuthor(AuthorController authorController)
    {
        InitializeComponent();
        Author = new AuthorDTO();
        DataContext = this;
        _authorController = authorController;

        Author.PropertyChanged += Author_PropertyChanged;
        UpdateConfirmButton();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Author.IsValid || Validation.GetHasError(YearsOfExperienceTextBox))
        {
            MessageBox.Show("Autor ne može biti dodat. Nisu sva polja ispravno popunjena.", "Dodavanje autora",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _authorController.Add(Author.ToAuthor(), Author.ToAddress());
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Dodavanje autora", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Dodavanje autora", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Author_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void Input_Error(object? sender, ValidationErrorEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton()
    {
        ConfirmButton.IsEnabled = Author.IsValid && !Validation.GetHasError(YearsOfExperienceTextBox);
    }
}