using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using UniversityApp.Models;
namespace UniversityApp
{
    public static class DataStore
    {
        public static string BasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        public static List<Student> LoadStudents()
        {
            string p = Path.Combine(BasePath, "students.json");
            try
            {
                if (!File.Exists(p)) return new();
                var json = File.ReadAllText(p);
                var list = JsonSerializer.Deserialize<List<Student>>(json);
                return list == null ? new List<Student>() : list;
            }
            catch
            {
                return new List<Student>();
            }
        }
        public static List<Message> LoadMessages()
        {
            string p = Path.Combine(BasePath, "messages.json");
            try
            {
                if (!File.Exists(p)) return new();
                var json = File.ReadAllText(p);
                var list = JsonSerializer.Deserialize<List<Message>>(json);
                return list ?? new List<Message>();
            }
            catch
            {
                return new List<Message>();
            }
        }
        public static List<Course> LoadCourses()
        {
            string p = Path.Combine(BasePath, "courses.json");
            try
            {
                if (!File.Exists(p)) return new();
                var json = File.ReadAllText(p);
                var list = JsonSerializer.Deserialize<List<Course>>(json);
                return list ?? new List<Course>();
            }
            catch
            {
                return new List<Course>();
            }
        }
        public static void SaveMessages(List<Message> msgs)
        {
            string p = Path.Combine(BasePath, "messages.json");
            var json = JsonSerializer.Serialize(msgs, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(p, json);
        }
    }
}