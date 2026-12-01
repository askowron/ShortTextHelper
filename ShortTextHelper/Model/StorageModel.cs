using ShortTextHelper.Classes;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.Xml.Serialization;

namespace ShortTextHelper.Model
{
    [XmlRoot]
    public class StorageModel
    {
        public List<ShortTextItemModel> Items;

        /// <summary>
        /// UI language code (en, pl, de, es, it); null = follow Windows
        /// </summary>
        public string Language;

        /// <summary>
        /// Color theme (System = follow Windows)
        /// </summary>
        public ThemeMode Theme;

        /// <summary>
        /// Show the window maximized at startup instead of starting hidden in the tray
        /// </summary>
        public bool StartMaximized;

        public StorageModel()
        {
            Items = new List<ShortTextItemModel>();
        }

        public void LoadItems(DataGridViewRowCollection rows)
        {
            if (rows != null)
            {
                Items = rows.Cast<DataGridViewRow>().OrderByDescending(r => (int?)r.Cells["UsagesColumn"].Value ?? 0)
                    .Select(r => new ShortTextItemModel()
                    {
                        Title = (string)r.Cells["TitleColumn"].Value,
                        TextContent = (string)r.Cells["TextColumn"].Value,
                        Usages = (int?)r.Cells["UsagesColumn"].Value ?? 0
                    }).ToList();
            }
        }
    }
}
