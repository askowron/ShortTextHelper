using System;
using System.Xml.Serialization;

namespace ShortTextHelper.Model
{
    public class ShortTextItemModel
    {
        public string Title { get; set; }
        [XmlIgnore]
        public string TextContent { get; set; }
        public int Usages { get; set; }
        public string TextContentEncoded 
        {
            get 
            {
               return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(TextContent));
            }

            set
            {
                var base64EncodedBytes = System.Convert.FromBase64String(value);
                TextContent = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
        }
    }
}
