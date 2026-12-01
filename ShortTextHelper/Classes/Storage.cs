using ShortTextHelper.Model;
using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace ShortTextHelper.Classes
{
    class Storage
    {
        private const string APP_NAME = "ShortTextHelper";
        private const string FILE_NAME = "storage.xml";

        public static Storage GetStorage()
        {
            return new Storage();
        }

        public static string Init()
        {
            string Path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            Path += "\\" + APP_NAME;
            if (!Directory.Exists(Path))
            {
                Directory.CreateDirectory(Path);
                if (!Directory.Exists(Path))
                    throw new Exception(string.Format(Strings.CannotSaveData, Path));
            }

            return Path + "\\" + FILE_NAME;
        }

        public StorageModel ReadData(string path)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(StorageModel));
            if (!File.Exists(path)) return new StorageModel();
            Stream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            XmlReader reader = new XmlTextReader(fs);
            StorageModel model = (StorageModel)serializer.Deserialize(reader);
            reader.Close();
            fs.Close();
            return model;
        }

        public void SaveData(string path, StorageModel data)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(StorageModel));
            // FileMode.Create truncates an existing file, so a shorter save leaves no leftover bytes
            using (Stream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (XmlWriter writer = new XmlTextWriter(fs, Encoding.Unicode))
            {
                serializer.Serialize(writer, data);
            }
        }
    }
}
