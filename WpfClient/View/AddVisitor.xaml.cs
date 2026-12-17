// Source: OISISI, Vezbe 8, ValidationExample/GUI/View/AddVehicle.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.View;

public partial class AddVisitor : Window
{
    public VisitorDTO Visitor { get; set; }

    private readonly VisitorController _visitorController;

    public AddVisitor(VisitorController visitorController)
    {
        InitializeComponent();
        Visitor = new VisitorDTO();
        Visitor.MembershipYear = DateTime.Today.Year;
        DataContext = this;
        _visitorController = visitorController;

        Visitor.PropertyChanged += Visitor_PropertyChanged;
        UpdateConfirmButton();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Visitor.IsValid)
        {
            MessageBox.Show("Posetilac ne može biti dodat. Nisu sva polja ispravno popunjena.", "Dodavanje posetioca",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _visitorController.Add(Visitor.ToVisitor(), Visitor.ToAddress());
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Dodavanje posetioca", MessageBoxButton.OK, MessageBoxImage.Error);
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
