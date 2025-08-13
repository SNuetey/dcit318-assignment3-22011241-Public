using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventorySystem
{
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private List<T> _log = new();
        private readonly string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
        }

        public List<T> GetAll()
        {
            return new List<T>(_log);
        }

        public void SaveToFile()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_log, options);

                using (var writer = new StreamWriter(_filePath, false))
                {
                    writer.Write(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Could not save file: {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine("[Info] No existing file found. Starting with an empty log.");
                    return;
                }

                using (var reader = new StreamReader(_filePath))
                {
                    var json = reader.ReadToEnd();
                    var items = JsonSerializer.Deserialize<List<T>>(json);

                    if (items != null)
                        _log = items;
                }
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"[Error] Invalid JSON format: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Could not load file: {ex.Message}");
            }
        }
    }
}
