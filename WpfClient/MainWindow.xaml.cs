using System.Windows;
using BookFair.Core.Services;

namespace BookFair.WpfClient;

public partial class MainWindow : Window
{
    private readonly BookFairContext _context;

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _context = new BookFairContext();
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