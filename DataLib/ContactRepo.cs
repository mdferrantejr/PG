using DataLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;



namespace DataLib
{
    public class ContactRepo : IRepo<ContactModel>
    {
        public IEnumerable<ContactModel> GetAll()
        {
            var query = "SELECT Id, FirstName, LastName, Phone, AlternatePhone, Email from Contacts";

            using (SqlConnection conn = GetConnection())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var results = new List<ContactModel>();
                        while (reader.Read())
                        {
                            results.Add(MapContact(reader));
                        }
                        conn.Close();
                        return results;
                    }
                }
            }
        }

        public bool Create(ContactModel contact)
        {
            var query = "AddContact";
            using (SqlConnection conn = GetConnection())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandText = query;
                    cmd.Parameters.Add("@FirstName", System.Data.SqlDbType.VarChar, 100).Value = contact.FirstName;
                    cmd.Parameters.Add("@LastName", System.Data.SqlDbType.VarChar, 250).Value = contact.LastName;
                    cmd.Parameters.Add("@Email", System.Data.SqlDbType.VarChar, 250).Value = contact.Email;
                    cmd.Parameters.Add("@Phone", System.Data.SqlDbType.VarChar, 25).Value = contact.Phone;
                    cmd.Parameters.Add("@AlternatePhone", System.Data.SqlDbType.VarChar, 25).Value = contact.AlternatePhone == null ? (object)DBNull.Value : contact.AlternatePhone;
                    conn.Open();
                    var result = cmd.ExecuteNonQuery() == 1;
                    conn.Close();
                    return result;
                }
            }
        }

        public ContactModel GetById(int id)
        {
            var query = $"SELECT Id, FirstName, LastName, Phone, AlternatePhone, Email from Contacts WHERE Id = @Id";
            using (SqlConnection conn = GetConnection())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        ContactModel model = new ContactModel();
                        while (reader.Read())
                        {
                            model = MapContact(reader);
                        }
                        conn.Close();
                        return model;
                    }
                }
            }
        }

        public void Delete(int Id)
        {
            var query = $"DELETE FROM Contacts WHERE ID = @ID";
            using (SqlConnection conn = GetConnection())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = Id;
                    conn.Open();

                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
            }
        }

        public bool Update(int Id, ContactModel model)
        {
            var query = $"UPDATE Contacts Set FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone, AlternatePhone = @AlternatePhone WHERE Id = @Id";

            
            using (SqlConnection conn = GetConnection())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Parameters.Add("@FirstName", System.Data.SqlDbType.VarChar, 100).Value = model.FirstName;
                    cmd.Parameters.Add("@LastName", System.Data.SqlDbType.VarChar, 250).Value = model.LastName;
                    cmd.Parameters.Add("@Email", System.Data.SqlDbType.VarChar, 250).Value = model.Email;
                    cmd.Parameters.Add("@Phone", System.Data.SqlDbType.VarChar, 25).Value = model.Phone;
                    cmd.Parameters.Add("@AlternatePhone", System.Data.SqlDbType.VarChar, 25).Value = model.AlternatePhone == null ? (object)DBNull.Value : model.AlternatePhone;
                    cmd.CommandText = query;
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = Id;
                    conn.Open();

                    var result = cmd.ExecuteNonQuery();
                    conn.Close();
                    return result == 1;
                }
            }
        }

        private SqlConnection GetConnection()
        {
            var connstr = ConfigurationManager.ConnectionStrings["contactConn"].ConnectionString;
            return new SqlConnection(connstr);
        }

        private ContactModel MapContact(SqlDataReader reader)
        {
            return new ContactModel()
            {
                FirstName = reader["FirstName"].ToString() ?? string.Empty,
                LastName = reader["LastName"].ToString() ?? string.Empty,
                Phone = reader["Phone"].ToString() ?? string.Empty,
                AlternatePhone = reader["AlternatePhone"].ToString() ?? string.Empty,
                Email = reader["Email"].ToString() ?? string.Empty,
                Id = int.Parse(reader["Id"].ToString())
            };
        }
    }
}
