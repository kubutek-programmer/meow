using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace meow
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// Add your UI logic, event handlers, and data binding here.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        int count = 1;
        public MainPage()
        {
            InitializeComponent();
        }

        public void meow(object sender, RoutedEventArgs e)
        {
            count++;
            meowtext.Text = $"meow {count.ToString().Replace("67", "[66+1]")}";
            // i am biologically a cat
        }
    }
}
