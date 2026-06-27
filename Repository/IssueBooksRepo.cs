using LibraryManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagement.Repository
{
    public class IssueBooksRepo : IIssueBooksRepo
    {
        private readonly string conn;

        private readonly IBookRepo _bookRepo;
        private readonly IMembershipRepo _memberRepo;

        public IssueBooksRepo(
            IConfiguration configuration,
            IBookRepo bookRepo,
            IMembershipRepo memberRepo)
        {
            conn = configuration.GetConnectionString("DefaultConnection");

            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
        }

        public List<IssueBooks> GetAllIssueBooks()
        {
            List<IssueBooks> list = new List<IssueBooks>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_ISSUEBOOKS", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new IssueBooks
                    {
                        IssueId = reader["IssueId"] == DBNull.Value
        ? Guid.Empty
        : (Guid)reader["IssueId"],

                        IssueDate = reader["IssueDate"] == DBNull.Value
        ? DateOnly.MinValue
        : DateOnly.FromDateTime(Convert.ToDateTime(reader["IssueDate"])),

                        LateFine = reader["LateFine"] == DBNull.Value
        ? 0
        : Convert.ToInt32(reader["LateFine"]),

                        ReturnDate = reader["ReturnDate"] == DBNull.Value
        ? null
        : DateOnly.FromDateTime(Convert.ToDateTime(reader["ReturnDate"])),

                        BookId = new Books
                        {
                            BookId = reader["BookId"] == DBNull.Value
            ? Guid.Empty
            : (Guid)reader["BookId"]
                        },

                        MemberId = new Membership
                        {
                            MemberId = reader["MemberId"] == DBNull.Value
            ? Guid.Empty
            : (Guid)reader["MemberId"]
                        }
                    });
                }
            }

            return list;
        }

        public IssueBooks GetIssueBookById(Guid id)
       
        {
            IssueBooks issueBook = null;

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_ISSUEBOOKS", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IssueId", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    issueBook = new IssueBooks
                    {
                        IssueId = (Guid)reader["IssueId"],

                        IssueDate = DateOnly.FromDateTime(
                            Convert.ToDateTime(reader["IssueDate"])
                        ),

                        LateFine = reader["LateFine"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["LateFine"]),

                        ReturnDate = reader["ReturnDate"] == DBNull.Value
                            ? null
                            : DateOnly.FromDateTime(
                                Convert.ToDateTime(reader["ReturnDate"])
                              ),

                        BookId = new Books
                        {
                            BookId = (Guid)reader["BookId"]
                        },

                        MemberId = new Membership
                        {
                            MemberId = (Guid)reader["MemberId"]
                        }
                    };
                }
            }

            return issueBook;
        }

        public void IssueBook(IssueBooks issueBooks)
        {
            var book = _bookRepo.GetBookById(issueBooks.BookId.BookId);

            if (book == null)
                throw new Exception("Invalid Book Id");

            var member = _memberRepo.GetMembershipById(issueBooks.MemberId.MemberId);

            if (member == null)
                throw new Exception("Invalid Member Id");

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_ISSUEBOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "INSERT");
                cmd.Parameters.AddWithValue("@IssueId", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@BookId", issueBooks.BookId.BookId);
                cmd.Parameters.AddWithValue("@MemberId", issueBooks.MemberId.MemberId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void ReturnBook(IssueBooks issueBooks,string password)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_ISSUEBOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "RETURN");
                cmd.Parameters.AddWithValue("@IssueId", issueBooks.IssueId);
                cmd.Parameters.AddWithValue("@BookId", issueBooks.BookId.BookId);
                cmd.Parameters.AddWithValue("@MemberId", issueBooks.MemberId.MemberId);
                cmd.Parameters.AddWithValue("@Status", password);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}