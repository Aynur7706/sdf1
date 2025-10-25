using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace SDF1
{
    public class Book : IBook
    {
        // 📘 Daxili model class
        public class BookItem
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public int Year { get; set; }
        }

        // Kitab siyahısı
        private List<BookItem> books = new List<BookItem>();

       
        public void AddBook(string title, string author, int year)
        {
            books.Add(new BookItem { Title = title, Author = author, Year = year });
        }

     
        public void RemoveBook(string title)
        {
            books.RemoveAll(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }
        public DataTable GetAllBooks()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Kitab Adı");
            table.Columns.Add("Müəllif");
            table.Columns.Add("Çap ili");

            foreach (var b in books)
                table.Rows.Add(b.Title, b.Author, b.Year);

            return table;
        }

    
        public void SaveToFile(string path)
        {
           
            string json = JsonConvert.SerializeObject(books, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(path, json);
        }


        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                return;

            string json = File.ReadAllText(path);
            var data = JsonConvert.DeserializeObject<List<BookItem>>(json);

            if (data != null)
                books = data;
        }
    }
}
