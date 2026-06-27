using LibraryManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagement.Repository
{
    public class BookRepo : IBookRepo
    {
        private readonly string conn;
        public BookRepo(IConfiguration configuration)
        {
            conn = configuration.GetConnectionString("DefaultConnection");
        }
        public void AddBook(Books book)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_BOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@REC_TYPE", "INSERT");
                cmd.Parameters.AddWithValue("@BookId", Guid.NewGuid());     
                cmd.Parameters.AddWithValue("@BookTitle", book.BookTitle);
                cmd.Parameters.AddWithValue("@BookAuthor", book.BookAuthor);
                cmd.Parameters.AddWithValue("@BookCategory", book.BookCategory);
                cmd.Parameters.AddWithValue("@TotalCopy", book.TotalCopy);
                cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Books> GetAllBooks()
        {
            List<Books> books = new List<Books>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_BOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new Books
                    {
                        BookId = (Guid)reader["BookId"],
                        BookTitle = reader["BookTitle"].ToString(),
                        BookAuthor = reader["BookAuthor"].ToString(),
                        BookCategory = reader["BookCategory"].ToString(),
                        TotalCopy = Convert.ToInt32(reader["TotalCopy"]),
                        AvailableCopies = Convert.ToInt32(reader["AvailableCopies"])
                    });
                }
            }

            return books;
        }

        public Books GetBookById(Guid id)
        {
            Books book = new Books();

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_BOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookId", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    book.BookId = (Guid)reader["BookId"];
                    book.BookTitle = reader["BookTitle"].ToString();
                    book.BookAuthor = reader["BookAuthor"].ToString();
                    book.BookCategory = reader["BookCategory"].ToString();
                    book.TotalCopy = Convert.ToInt32(reader["TotalCopy"]);
                    book.AvailableCopies = Convert.ToInt32(reader["AvailableCopies"]);
                }
            }

            return book;
        }

        public void RemoveBook(Guid bookId)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_BOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "DELETE");
                cmd.Parameters.AddWithValue("@BookId", bookId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBook(Books book)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_BOOK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "UPDATE");
                cmd.Parameters.AddWithValue("@BookId", book.BookId);
                cmd.Parameters.AddWithValue("@BookTitle", book.BookTitle);
                cmd.Parameters.AddWithValue("@BookAuthor", book.BookAuthor);
                cmd.Parameters.AddWithValue("@BookCategory", book.BookCategory);
                cmd.Parameters.AddWithValue("@TotalCopy", book.TotalCopy);
                cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
