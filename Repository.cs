using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace InternetShop
{
    public class Repository<T> : IRepository<T>
    {
        private List<T> items = new List<T>();
        private readonly string _filePath;

        public Repository(string fileName)
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            LoadData();
        }

        public void Add(T item)
        {
            items.Add(item);
            SaveData();
        }

        public void Remove(T item)
        {
            items.Remove(item);
            SaveData();
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T GetById(int id)
        {
            return items.FirstOrDefault(item =>
                (int)item.GetType().GetProperty("Id").GetValue(item) == id);
        }

        public void SaveData()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_filePath, jsonString);
        }

        private void LoadData()
        {
            if (File.Exists(_filePath))
            {
                string jsonString = File.ReadAllText(_filePath);
                items = JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
            }
        }
    }
}