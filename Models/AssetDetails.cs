using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetStoreScraperApp.Models
{
    public class AssetDetails
    {
        public string Developer { get; set; }
        public string Description { get; set; }
        public string Size { get; set; }
        public string PurchaseDate { get; set; }
        public string Organization { get; set; }
        public string Version { get; set; }
        public string VersionDetails { get; set; }
        public string AssetURI { get; set; }
        public string DeveloperURI { get; set; }
        public string ImageURI { get; set; }
        public System.Windows.Media.Imaging.BitmapImage Image { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string publisherName { get; set; }
        public string publisherId { get; set; }
        public string category { get; set; }
        public string mainImage { get; set; }
        public string iconImage { get; set; }
        public string price { get; set; }
    }

    public class AssetDetails2
    {
        public string id { get; set; }
        public string name { get; set; }
        public string publisherName { get; set; }
        public string publisherId { get; set; }
        public string category { get; set; }
        public string mainImage { get; set; }
        public string iconImage { get; set; }
        public string price { get; set; }
    }
}
