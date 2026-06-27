using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IBookRepo
    {
        void AddBook(Books book);
        void UpdateBook(Books book);
        void RemoveBook(Guid bookId);
        Books GetBookById(Guid id);
        List<Books> GetAllBooks();
    }
}
