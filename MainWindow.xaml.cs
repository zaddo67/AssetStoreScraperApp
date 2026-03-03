using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using AssetStoreScraperApp.ViewModels;
using AssetStoreScraperApp.Utils;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace AssetStoreScraperApp
{
    public partial class MainWindow : Window
    {
        MainViewModel m_model;
        
        public MainWindow()
        {
            InitializeComponent();
            m_model = new MainViewModel();
            DataContext = m_model;
            webView.NavigationStarting += EnsureHttps;
            InitializeAsync();
        }

        async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.WebMessageReceived += UpdateAddressBar;
            webView.CoreWebView2.Navigate("https://assetstore.unity.com/");
            webView.CoreWebView2.DOMContentLoaded += CoreWebView2_DOMContentLoaded;
        }

        private void CoreWebView2_DOMContentLoaded(object sender, CoreWebView2DOMContentLoadedEventArgs e)
        {
            ulong xx = e.NavigationId;
        }

        private async Task<string> GetDOM()
        {
            string sHtml = await webView.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML");
            string sHtmlDecoded = System.Text.RegularExpressions.Regex.Unescape(sHtml);
            return sHtmlDecoded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            m_model.MessageBoxRequest += MessageBoxRequest;
            m_model.GetDOMRequest += GetDOMRequest;
            m_model.SaveAsRequest += GetSaveFile;
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            m_model.MessageBoxRequest -= MessageBoxRequest;
            m_model.GetDOMRequest -= GetDOMRequest;
            m_model.SaveAsRequest -= GetSaveFile;
        }

        void MessageBoxRequest(object sender, MvvmMessageBoxEventArgs e)
        {
            e.Show(this);
        }

        private async void GetDOMRequest(object sender, GetDOMEventArgs e)
        {
            var html = await GetDOM();
            e.SendResults(html);
        }

        private void GetSaveFile(object sender, SaveFileEventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.Filter = "CSV (*.csv)|*.csv";
            dialog.FileName = "MyUnityAssets";
            dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var clickedOk = dialog.ShowDialog();
            if (clickedOk == true)
            {
                e.SendResults(dialog.FileName);
            }
        }

        private void ButtonGo_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null)
            {
                try
                {
                    webView.CoreWebView2.Navigate(m_model.AddressBar);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Go Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null && webView.CoreWebView2.CanGoBack)
            {
                try
                {
                    webView.CoreWebView2.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Back Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        private void ButtonForward_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null && webView.CoreWebView2.CanGoForward)
            {
                try
                {
                    webView.CoreWebView2.GoForward();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Forward Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        private void ButtonRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null)
            {
                try
                {
                    webView.CoreWebView2.Reload();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Reload Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        void EnsureHttps(object sender, CoreWebView2NavigationStartingEventArgs args)
        {
            String uri = args.Uri;
            if (!uri.StartsWith("https://") && !string.IsNullOrEmpty(uri))
            {
                args.Cancel = true;
            }
            else
            {
                m_model.AddressBar = uri;
            }
        }

        void UpdateAddressBar(object sender, CoreWebView2WebMessageReceivedEventArgs args)
        {
            String uri = args.TryGetWebMessageAsString();
            m_model.AddressBar = uri;
            webView.CoreWebView2.PostWebMessageAsString(uri);
        }
    }
}