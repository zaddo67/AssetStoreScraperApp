using AssetStoreScraperApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AssetStoreScraperApp.Utils
{
    public class CsvExportUtil
    {
        public void ExportLine(StreamWriter sw, params string[] values)
        {
            var formatted = values.Select(v => {
                if (string.IsNullOrEmpty(v)) return "";
                var esc = v.Replace("\"", "\"\"");
                if (esc.Contains(",") || esc.Contains("\"") || esc.Contains("\n") || esc.Contains("\r"))
                    return "\"" + esc + "\"";
                return esc;
            });
            sw.WriteLine(string.Join(",", formatted));
        }

        public void ExportToCsv(List<AssetDetails> assetDetails, string saveFile)
        {
            using (var sw = new StreamWriter(saveFile))
            {
                // Write Header
                ExportLine(sw, "Description", "Developer", "Developer URI", "Size", "PurchaseDate", "Version", "VersionDetails", "Image URI");

                foreach (var asset in assetDetails)
                {
                    ExportLine(sw, 
                        asset.Description, 
                        asset.Developer, 
                        asset.DeveloperURI,
                        asset.Size, 
                        asset.PurchaseDate, 
                        asset.Version, 
                        asset.VersionDetails,
                        asset.ImageURI);
                }
            }
        }
    }
}
