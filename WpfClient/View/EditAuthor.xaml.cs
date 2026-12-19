// Source: OISISI, Vezbe 8, ValidationExample/GUI/View/AddVehicle.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.View;

public partial class EditAuthor : Window
{
    public AuthorDTO Author { get; set; }

    private readonly AuthorController _authorController;

    public EditAuthor(AuthorController authorController, Author author)
    {
        InitializeComponent();
        Author = new AuthorDTO(author);
        DataContext = this;
        _authorController = authorController;

        Author.PropertyChanged += Author_PropertyChanged;
        UpdateConfirmButton();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Author.IsValid || Validation.GetHasError(YearsOfExperienceTextBox))
        {
            MessageBox.Show("Autor ne može biti izmenjen. Nisu sva polja ispravno popunjena.", "Izmena autora",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (_authorController.Update(Author.ToAuthor(), Author.ToAddress()) == null)
            {
                MessageBox.Show("Autor više ne postoji.", "Izmena autora",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Izmena autora", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Izmena autora", MessageBoxButton.OK, MessageBoxImage.Error);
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
