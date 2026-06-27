using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IIssueBooksRepo
    {
        List<IssueBooks> GetAllIssueBooks();

        IssueBooks GetIssueBookById(Guid id);

        void IssueBook(IssueBooks issueBooks);

        void ReturnBook(IssueBooks issueBooks, String status);
    }
}