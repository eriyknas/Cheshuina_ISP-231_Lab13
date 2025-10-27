using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_13;


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Button myButton = new Button();
        myButton.Content = "B";
        Grid.SetColumn(myButton, 2);
        Grid.SetRow(myButton, 2);
        Grid myGrid = (Grid) FindName("myGrid");
        myGrid.Children.Add(myButton);
    }

    private void ButtonStart_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Hello");
    }
}