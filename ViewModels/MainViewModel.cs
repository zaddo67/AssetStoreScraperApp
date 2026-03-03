using AngleSharp.Html.Parser;
using AngleSharp.Html.Dom;
using AssetStoreScraperApp.Models;
using AssetStoreScraperApp.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace AssetStoreScraperApp.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<AssetDetails> m_assetDetails = new ObservableCollection<AssetDetails>();
        private HtmlSanitizer m_sanitizer = new HtmlSanitizer();
        private string _addressBar = "https://assetstore.unity.com/";

        public MainViewModel()
        {
        }

        public event EventHandler<MvvmMessageBoxEventArgs> MessageBoxRequest;
        protected void MessageBox_Show(Action<MessageBoxResult> resultAction, string messageBoxText, string caption = "", MessageBoxButton button = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None, MessageBoxResult defaultResult = MessageBoxResult.None, MessageBoxOptions options = MessageBoxOptions.None)
        {
            MessageBoxRequest?.Invoke(this, new MvvmMessageBoxEventArgs(resultAction, messageBoxText, caption, button, icon, defaultResult, options));
        }

        public event EventHandler<GetDOMEventArgs> GetDOMRequest;
        protected void DomRequest(Action<string> resultAction)
        {
            GetDOMRequest?.Invoke(this, new GetDOMEventArgs(resultAction));
        }

        public event EventHandler<SaveFileEventArgs> SaveAsRequest;
        protected void SaveAs(Action<string> resultAction)
        {
            SaveAsRequest?.Invoke(this, new SaveFileEventArgs(resultAction));
        }

        public string AddressBar
        {
            get { return _addressBar; }
            set
            {
                if (_addressBar != value)
                {
                    _addressBar = value;
                    RaisePropertyChangedEvent("AddressBar");
                }
            }
        }

        public IEnumerable<AssetDetails> Assets => m_assetDetails;

        public ICommand ScrapeCommand => new DelegateCommand(Scrape);
        public ICommand ClearCommand => new DelegateCommand(Clear);
        public ICommand CopyCommand => new DelegateCommand(CopyToClipboard);

        public void Scrape()
        {
            DomRequest(ProcessDom);
        }

        public void Clear()
        {
            m_assetDetails.Clear();
            RaisePropertyChangedEvent("Assets");
        }

        public void CopyToClipboard()
        {
            SaveAs(ExportCsv);
        }

        private void ExportCsv(string saveFile)
        {
            try
            {
                CsvExportUtil exporter = new CsvExportUtil();
                exporter.ExportToCsv(m_assetDetails.ToList(), saveFile);
                MessageBox_Show(null, $"CSV Export complete: {m_assetDetails.Count} items", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox_Show(null, $"Error exporting to CSV: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessDom(string html)
        {
            List<AssetDetails2> hiddenDetails = new List<AssetDetails2>();
            List<AngleSharp.Dom.IElement> specialScripts = new List<AngleSharp.Dom.IElement>();

            var parser = new HtmlParser();
            var document = parser.ParseDocument(html);

            var results = document.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_17fWy"));

            var scripts = document.All.Where(m => m.LocalName == "script" && m.HasAttribute("nonce"));
            foreach (var s in scripts)
            {
                if (s.InnerHtml.Contains("Download_MyAssetsController"))
                {
                    specialScripts.Add(s);
                    hiddenDetails = ExtractHiddenDetails(s.InnerHtml);
                }
            }

            foreach (var assetRaw in results)
            {
                var assetDetails = new AssetDetails();
                var assetDOM = parser.ParseDocument(assetRaw.InnerHtml);

                assetDetails.Developer = GetDeveloper(assetDOM);
                assetDetails.Description = GetDescription(assetDOM);
                assetDetails.DeveloperURI = GetDeveloperURI(assetDOM);
                assetDetails.ImageURI = GetImageURI(assetDOM);
                assetDetails.Image = GetImage(assetDetails.ImageURI);
                assetDetails.Size = GetSize(assetDOM);
                assetDetails.PurchaseDate = GetPurchased(assetDOM);
                assetDetails.Organization = GetOrganization(assetDOM);
                assetDetails.Version = GetVersion(assetDOM);
                assetDetails.VersionDetails = GetVersionDetails(assetDOM);

                if (hiddenDetails.Any(h => h.name.ToUpper() == assetDetails.Description))
                {
                    var dtl2 = hiddenDetails.First(h => h.name.ToUpper() == assetDetails.Description);
                    assetDetails.id = dtl2.id;
                    assetDetails.name = dtl2.name;
                    assetDetails.publisherName = dtl2.publisherName;
                    assetDetails.publisherId = dtl2.publisherId;
                    assetDetails.category = dtl2.category;
                    assetDetails.mainImage = dtl2.mainImage;
                    assetDetails.iconImage = dtl2.iconImage;
                    assetDetails.price = dtl2.price;
                }

                m_assetDetails.Add(assetDetails);
            }

            RaisePropertyChangedEvent("Assets");
            MessageBox_Show(null, $"Scrape complete: {m_assetDetails.Count}", "Scrape Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private List<AssetDetails2> ExtractHiddenDetails(string script)
        {
            List<AssetDetails2> details = new List<AssetDetails2>();
            try
            {
                var startPos = script.IndexOf("\"search\":");
                if (startPos > 0)
                {
                    string split1 = script.Substring(startPos + 34);

                    var splitPos = split1.IndexOf("}],");
                    string split2 = split1.Substring(0, splitPos + 2) + "}";

                    JObject json = JObject.Parse(split2);

                    foreach (var child in json.First.First.Children())
                    {
                        try
                        {
                            AssetDetails2 dtl = new AssetDetails2();
                            dtl.id = (string)child["id"];
                            dtl.name = ((string)child["name"]).Trim();
                            dtl.publisherName = (string)child["publisherName"];
                            dtl.publisherId = (string)child["publisherId"];
                            dtl.category = (string)child["category"];
                            dtl.mainImage = (string)child["mainImage"];
                            dtl.iconImage = (string)child["iconImage"];
                            dtl.price = (string)(child["price"]["price"]);
                            details.Add(dtl);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return details;
        }

        private string GetDeveloper(IHtmlDocument doc)
        {
            var devs = doc.All.Where(m => m.LocalName == "a" && m.ClassList.Contains("_1x95x"));
            foreach (var dev in devs) return dev.InnerHtml;
            return string.Empty;
        }

        private string GetDeveloperURI(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "a" && m.ClassList.Contains("_1x95x"));
            foreach (var element in elements) return element.GetAttribute("href");
            return string.Empty;
        }

        private string GetDescription(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_161YN"));
            foreach (var element in elements) return element.InnerHtml.Trim();
            return string.Empty;
        }

        private string GetImageURI(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_12z5H"));
            try
            {
                foreach (var element in elements)
                {
                    string styleValue = element.GetAttribute("style");
                    if (!string.IsNullOrEmpty(styleValue))
                    {
                        var parts = styleValue.Split('"');
                        if (parts.Length > 1) return $"https:{parts[1]}";
                    }
                }
            }
            catch { }
            return null;
        }

        private BitmapImage GetImage(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri(url, UriKind.Absolute);
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch { }
            return null;
        }

        private string GetSize(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_3cCPz"));
            foreach (var element in elements) return element.InnerHtml;
            return string.Empty;
        }

        private string GetPurchased(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_2w3ix"));
            foreach (var element in elements) return m_sanitizer.SanitizeHtmlFragment(element.InnerHtml);
            return string.Empty;
        }

        private string GetOrganization(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("SCY-S"));
            foreach (var element in elements) return m_sanitizer.SanitizeHtmlFragment(element.InnerHtml);
            return string.Empty;
        }

        private string GetVersion(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("_4ROtP"));
            foreach (var element in elements) return m_sanitizer.SanitizeHtmlFragment(element.InnerHtml);
            return string.Empty;
        }

        private string GetVersionDetails(IHtmlDocument doc)
        {
            var elements = doc.All.Where(m => m.LocalName == "div" && m.ClassList.Contains("FthBO"));
            foreach (var element in elements) return element.InnerHtml;
            return string.Empty;
        }
    }
}
