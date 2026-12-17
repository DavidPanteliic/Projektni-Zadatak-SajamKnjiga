using System.Windows;
using BookFair.Core.Services;

namespace BookFair.WpfClient;

public partial class MainWindow : Window
{
    private BookFairContext _context;

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _context = new BookFairContext();
    }
}