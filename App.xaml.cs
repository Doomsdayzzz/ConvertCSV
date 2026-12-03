using System.Configuration;
using System.Data;
using System.Windows;
using System.Text;
namespace ConvertCSV;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application{
    public App() {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
    }

}