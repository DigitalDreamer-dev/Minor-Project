using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace PGHostelLocator
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["PGHostelDB"]?.ConnectionString
            ?? "Server=localhost;Database=PGHostelLocatorDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Test database connectivity
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Register a new user (Commit #18 will wire this to MainWindow)
        public static bool RegisterUser(string fullName, string email, string phone, string plainPassword, string userType, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", email.Trim());
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            error = "An account with this email already exists.";
                            return false;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO dbo.Users (FullName, Email, Phone, PasswordHash, UserType)
                        VALUES (@FullName, @Email, @Phone, @PasswordHash, @UserType);";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName.Trim());
                        cmd.Parameters.AddWithValue("@Email", email.Trim());
                        cmd.Parameters.AddWithValue("@Phone", phone.Trim());
                        cmd.Parameters.AddWithValue("@PasswordHash", SecurityHelper.HashPassword(plainPassword));
                        cmd.Parameters.AddWithValue("@UserType", userType);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Authenticate user login (Commit #19 will wire this to MainWindow)
        public static bool LoginUser(string email, string plainPassword, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string hashed = SecurityHelper.HashPassword(plainPassword);

                    // Supports both SHA-256 hashed passwords and teammate's seeded sample passwords
                    string query = @"
                        SELECT TOP 1 UserId, FullName, Email, Phone, UserType
                        FROM dbo.Users
                        WHERE Email = @Email AND (PasswordHash = @HashedPassword OR PasswordHash = @PlainPassword);";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email.Trim());
                        cmd.Parameters.AddWithValue("@HashedPassword", hashed);
                        cmd.Parameters.AddWithValue("@PlainPassword", plainPassword);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                SessionManager.CurrentUserId = reader.GetInt32(0);
                                SessionManager.FullName = reader.GetString(1);
                                SessionManager.Email = reader.GetString(2);
                                SessionManager.Phone = reader.GetString(3);
                                SessionManager.UserType = reader.GetString(4);
                                return true;
                            }
                        }
                    }
                }

                error = "Invalid email or password.";
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}