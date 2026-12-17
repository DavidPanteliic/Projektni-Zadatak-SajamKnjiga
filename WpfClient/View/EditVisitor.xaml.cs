// Source: OISISI, Vezbe 8, ValidationExample/GUI/View/AddVehicle.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.View;

public partial class EditVisitor : Window
{
    public VisitorDTO Visitor { get; set; }

    private readonly VisitorController _visitorController;

    public EditVisitor(VisitorController visitorController, Visitor visitor)
    {
        InitializeComponent();
        Visitor = new VisitorDTO(visitor);
        DataContext = this;
        _visitorController = visitorController;

        Visitor.PropertyChanged += Visitor_PropertyChanged;
        UpdateConfirmButton();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Visitor.IsValid)
        {
            MessageBox.Show("Posetilac ne može biti izmenjen. Nisu sva polja ispravno popunjena.", "Izmena posetioca",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (_visitorController.Update(Visitor.ToVisitor(), Visitor.ToAddress()) == null)
            {
                MessageBox.Show("Posetilac više ne postoji.", "Izmena posetioca",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Izmena posetioca", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Visitor_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void Input_Error(object? sender, ValidationErrorEventArgs e)
    {
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton()
    {
        ConfirmButton.IsEnabled = Visitor.IsValid && !Validation.GetHasError(MembershipYearTextBox);
    }
}
