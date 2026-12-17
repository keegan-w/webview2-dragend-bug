using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace WebViewDragTest;

public partial class MainWindow : Window
{
    private Uri? _page;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WebViewDragTest");
            var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: userDataFolder);
            var options = environment.CreateCoreWebView2ControllerOptions();
            options.AllowHostInputProcessing = true;
            await Browser.EnsureCoreWebView2Async(environment, options);
            _page = new Uri(Path.Combine(AppContext.BaseDirectory, "index.html"));
            Status.Text = $"WebView2 {environment.BrowserVersionString} | Loading {_page} | F12: DevTools";
            Browser.Source = _page;
        }
        catch (Exception ex)
        {
            Status.Text = "WebView2 initialization failed.";
            MessageBox.Show(ex.ToString(), "WebView2 initialization failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Browser_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        Status.Text = e.IsSuccess
            ? $"WebView2 {Browser.CoreWebView2.Environment.BrowserVersionString} | {_page} | F12: DevTools"
            : $"Navigation failed: {e.WebErrorStatus} | {_page}";
    }
}