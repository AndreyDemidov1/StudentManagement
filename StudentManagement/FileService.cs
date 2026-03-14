using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Newtonsoft.Json;
using CsvHelper;
using YamlDotNet.Serialization;
using System.Globalization;
using System.Text;

namespace StudentManagement
{
    public static class FileService
    {
        public static bool SaveToFile<T>(List<T> data, string fileName)
        {
            // Тест ожидает false, если данные null
            if (data == null) return false;

            try
            {
                string extension = Path.GetExtension(fileName).ToLower();
                switch (extension)
                {
                    case ".json":
                        File.WriteAllText(fileName, JsonConvert.SerializeObject(data, Formatting.Indented));
                        break;
                    case ".xml":
                        XmlSerializer xml = new XmlSerializer(typeof(List<T>));
                        using (StreamWriter sw = new StreamWriter(fileName)) xml.Serialize(sw, data);
                        break;
                    case ".csv":
                        using (var writer = new StreamWriter(fileName, false, Encoding.UTF8))
                        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                        {
                            csv.WriteRecords(data);
                        }
                        break;
                    case ".yaml":
                    case ".yml":
                        var serializer = new SerializerBuilder().Build();
                        File.WriteAllText(fileName, serializer.Serialize(data));
                        break;
                    default:
                        // Для теста Save_UnsupportedExtension_ReturnsFalse
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи: {ex.Message}");
                return false;
            }
        }

        public static List<T> LoadFromFile<T>(string fileName)
        {
            // Тест ожидает null, если файл не найден
            if (!File.Exists(fileName))
            {
                Console.WriteLine("Файл не найден");
                return null;
            }

            // Тест ожидает null, если файл пуст
            if (new FileInfo(fileName).Length == 0)
            {
                Console.WriteLine("Файл пуст");
                return null;
            }

            try
            {
                string extension = Path.GetExtension(fileName).ToLower();
                switch (extension)
                {
                    case ".json":
                        return JsonConvert.DeserializeObject<List<T>>(File.ReadAllText(fileName));
                    case ".xml":
                        XmlSerializer xml = new XmlSerializer(typeof(List<T>));
                        using (StreamReader sr = new StreamReader(fileName))
                            return (List<T>)xml.Deserialize(sr);
                    case ".csv":
                        using (var reader = new StreamReader(fileName))
                        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                        {
                            var records = csv.GetRecords<T>();
                            return new List<T>(records);
                        }
                    case ".yaml":
                    case ".yml":
                        var deserializer = new DeserializerBuilder().Build();
                        return deserializer.Deserialize<List<T>>(File.ReadAllText(fileName));
                    default:
                        return null; // Для неподдерживаемых форматов
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения: {ex.Message}");
                return null; // Возвращаем null при любой ошибке парсинга
            }
        }
    }
}
