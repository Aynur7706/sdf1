using System.Data;

namespace SDF1
{
    internal interface IBook
    {
        void AddBook(string title, string author, int year);
        void RemoveBook(string title);
        DataTable GetAllBooks();
        void SaveToFile(string path);
        void LoadFromFile(string path);
    }
}
