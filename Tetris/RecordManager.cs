using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Tetris
{
    public interface IRecordManager
    {
        List<Record> GetTopRecords(int count = 10);
        void AddRecord(Record record);
    }

    public class JsonRecordManager : IRecordManager
    {
        private const string FilePath = "records.json";

        public List<Record> GetTopRecords(int count = 10)
        {
            var records = Load();
            return records.OrderByDescending(r => r.Score).ThenBy(r => r.Date).Take(count).ToList();
        }

        public void AddRecord(Record record)
        {
            var records = Load();
            records.Add(record);
            Save(records);
        }

        private List<Record> Load()
        {
            if (!File.Exists(FilePath)) return new List<Record>();
            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Record>>(json) ?? new List<Record>();
        }

        private void Save(List<Record> records)
        {
            string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
    }
}