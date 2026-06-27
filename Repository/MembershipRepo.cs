using LibraryManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagement.Repository
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly string conn;
        public MembershipRepo(IConfiguration configuration)
        {
            conn = configuration.GetConnectionString("DefaultConnection");
        }
        public void AddMembership(Membership membership)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_MEMBERSHIP", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@REC_TYPE", "INSERT");
                cmd.Parameters.AddWithValue("@MemberId", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@MemberName", membership.MemberName);
                cmd.Parameters.AddWithValue("@MemberAadharNo", membership.MemberAadharNo);
                cmd.Parameters.AddWithValue("@MemberEmail", membership.MemberEmail);
                cmd.Parameters.AddWithValue("@MemberPhoneNo", membership.MemberPhoneNo);
                cmd.Parameters.AddWithValue("@MemberDOB", membership.MemberDOB);
                cmd.Parameters.AddWithValue("@MemberAddress", membership.MemberAddress);
                cmd.Parameters.AddWithValue("@MemberDueFine", 0);
                con.Open();
                cmd.ExecuteNonQuery();

            }
        }

        public List<Membership> GetAllMemberships()
        {
            List<Membership> memberships = new List<Membership>();
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_MEMBERSHIP", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Membership membership = new Membership
                    {
                        MemberId = (Guid)reader["MemberId"],
                        MemberName = reader["MemberName"].ToString(),
                        MemberAadharNo = (long)reader["MemberAadharNo"],
                        MemberEmail = reader["MemberEmail"].ToString(),
                        MemberPhoneNo = (long)reader["MemberPhoneNo"],
                        MemberDOB = DateOnly.FromDateTime(Convert.ToDateTime(reader["MemberDOB"])),
                        MemberAddress = reader["MemberAddress"].ToString(),
                        MemberDOJ = DateOnly.FromDateTime(Convert.ToDateTime(reader["MemberDOJ"])),
                        MemberDueFine = (int)reader["MemberDueFine"]
                    };
                    memberships.Add(membership);
                }
            }
            return memberships;
        }

        public Membership GetMembershipById(Guid id)
        {
            Membership membership = new Membership();
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_MEMBERSHIP", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MemberId", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    membership.MemberId = (Guid)reader["MemberId"];
                    membership.MemberName = reader["MemberName"].ToString();
                    membership.MemberAadharNo = (long)reader["MemberAadharNo"];
                    membership.MemberEmail = reader["MemberEmail"].ToString();
                    membership.MemberPhoneNo = (long)reader["MemberPhoneNo"];
                    membership.MemberDOB = DateOnly.FromDateTime(Convert.ToDateTime(reader["MemberDOB"]));
                    membership.MemberAddress = reader["MemberAddress"].ToString();
                    membership.MemberDOJ = DateOnly.FromDateTime(Convert.ToDateTime(reader["MemberDOJ"]));
                    membership.MemberDueFine = (int)reader["MemberDueFine"];
                }
            }
            return membership;
        }

        public void RemoveMembership(Guid id)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_MEMBERSHIP", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "DELETE");
                cmd.Parameters.AddWithValue("@MemberId", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateMembership(Membership membership)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("SP_CRUD_MEMBERSHIP", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REC_TYPE", "UPDATE");
                cmd.Parameters.AddWithValue("@MemberId", membership.MemberId);
                cmd.Parameters.AddWithValue("@MemberName", membership.MemberName);
                cmd.Parameters.AddWithValue("@MemberAadharNo", membership.MemberAadharNo);
                cmd.Parameters.AddWithValue("@MemberEmail", membership.MemberEmail);
                cmd.Parameters.AddWithValue("@MemberPhoneNo", membership.MemberPhoneNo);
                cmd.Parameters.AddWithValue("@MemberDOB", membership.MemberDOB);
                cmd.Parameters.AddWithValue("@MemberAddress", membership.MemberAddress);
                cmd.Parameters.AddWithValue("@MemberDueFine", membership.MemberDueFine);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}