using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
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

        public static bool LoginUser(string email, string plainPassword, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string hashed = SecurityHelper.HashPassword(plainPassword);

                    string query = @"
                        SELECT TOP 1 UserId, FullName, Email, Phone, UserType, CollegeName, CourseYear, ProfileImagePath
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
                                SessionManager.CollegeName = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                SessionManager.CourseYear = reader.IsDBNull(6) ? "" : reader.GetString(6);
                                SessionManager.ProfileImagePath = reader.IsDBNull(7) ? "" : reader.GetString(7);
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

        public static void UpdateStudentProfile(int userId, string fullName, string phone, string college, string course, string imagePath)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE dbo.Users
                    SET FullName = @Name,
                        Phone = @Phone,
                        CollegeName = @College,
                        CourseYear = @Course,
                        ProfileImagePath = @Img
                    WHERE UserId = @Id;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", fullName);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@College", string.IsNullOrWhiteSpace(college) ? (object)DBNull.Value : college);
                    cmd.Parameters.AddWithValue("@Course", string.IsNullOrWhiteSpace(course) ? (object)DBNull.Value : course);
                    cmd.Parameters.AddWithValue("@Img", string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath);
                    cmd.Parameters.AddWithValue("@Id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void UpdateOwnerProfile(int userId, string fullName, string email, string phone, string imagePath)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE dbo.Users
                    SET FullName = @Name,
                        Email = @Email,
                        Phone = @Phone,
                        ProfileImagePath = @Img
                    WHERE UserId = @Id;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Img", string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath);
                    cmd.Parameters.AddWithValue("@Id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<PropertyItem> GetAllProperties(int? ownerId = null)
        {
            var list = new List<PropertyItem>();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT p.PropertyId, p.PropertyName, p.PropertyType, p.GenderCategory,
                           p.Location, p.Address, p.MapUrl, p.RoomSizeSqFt, p.StartingRent,
                           u.FullName AS OwnerName, u.Phone AS OwnerPhone,
                           ISNULL(r.RoomType, 'Double Sharing') AS RoomType,
                           ISNULL(r.AcType, 'Non-AC') AS AcType,
                           ISNULL(r.TotalRooms, 10) AS TotalRooms,
                           ISNULL(r.AvailableRooms, 0) AS AvailableRooms
                    FROM dbo.Properties p
                    INNER JOIN dbo.Users u ON p.OwnerId = u.UserId
                    OUTER APPLY (
                        SELECT TOP 1 RoomType, AcType, TotalRooms, AvailableRooms
                        FROM dbo.Rooms WHERE PropertyId = p.PropertyId ORDER BY RoomId ASC
                    ) r
                    WHERE (@OwnerId IS NULL OR p.OwnerId = @OwnerId)
                    ORDER BY p.PropertyId DESC;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OwnerId", (object)ownerId ?? DBNull.Value);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string pType = reader.GetString(2);
                            string gCat = reader.GetString(3);
                            string displayType = pType.Contains(gCat) ? pType : $"{gCat} {pType}";

                            list.Add(new PropertyItem
                            {
                                PropertyId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                PropertyType = displayType,
                                Locality = reader.GetString(4),
                                Address = reader.GetString(5),
                                MapUrl = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                RoomSizeSqFt = reader.GetInt32(7),
                                MonthlyRent = reader.GetDecimal(8),
                                OwnerName = reader.GetString(9),
                                OwnerPhone = reader.GetString(10),
                                RoomType = reader.GetString(11),
                                AcType = reader.GetString(12),
                                TotalRooms = reader.GetInt32(13),
                                AvailableRooms = reader.GetInt32(14)
                            });
                        }
                    }
                }

                foreach (var prop in list)
                {
                    prop.FacilitiesSummary = GetPropertyFacilitiesSummary(conn, prop.PropertyId);
                    prop.ImagePaths = GetPropertyImages(conn, prop.PropertyId);
                }
            }
            return list;
        }

        private static string GetPropertyFacilitiesSummary(SqlConnection conn, int propertyId)
        {
            var facs = new List<string>();
            string sql = @"SELECT f.FacilityName FROM dbo.PropertyFacilities pf
                           INNER JOIN dbo.Facilities f ON pf.FacilityId = f.FacilityId
                           WHERE pf.PropertyId = @Pid;";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Pid", propertyId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) facs.Add(r.GetString(0));
                }
            }
            return facs.Count > 0 ? string.Join(" • ", facs) : "Basic Amenities";
        }

        public static bool SaveProperty(PropertyItem item, int ownerId, bool isUpdate)
        {
            string baseType = item.PropertyType != null && item.PropertyType.Contains("Hostel") ? "Hostel" : "PG";
            string genderCat = item.PropertyType != null && item.PropertyType.StartsWith("Girls") ? "Girls"
                             : (item.PropertyType != null && item.PropertyType.StartsWith("Co-ed") ? "Co-ed" : "Boys");

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int propId = item.PropertyId;
                        if (!isUpdate)
                        {
                            string insProp = @"
                                INSERT INTO dbo.Properties (OwnerId, PropertyName, PropertyType, GenderCategory, Location, Address, MapUrl, RoomSizeSqFt, StartingRent, IsAvailable)
                                OUTPUT INSERTED.PropertyId
                                VALUES (@OwnerId, @Name, @PType, @Gender, @Loc, @Addr, @MapUrl, @SqFt, @Rent, @IsAvail);";
                            using (SqlCommand cmd = new SqlCommand(insProp, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@OwnerId", ownerId);
                                cmd.Parameters.AddWithValue("@Name", item.Name);
                                cmd.Parameters.AddWithValue("@PType", baseType);
                                cmd.Parameters.AddWithValue("@Gender", genderCat);
                                cmd.Parameters.AddWithValue("@Loc", item.Locality);
                                cmd.Parameters.AddWithValue("@Addr", item.Address);
                                cmd.Parameters.AddWithValue("@MapUrl", (object)item.MapUrl ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@SqFt", item.RoomSizeSqFt);
                                cmd.Parameters.AddWithValue("@Rent", item.MonthlyRent);
                                cmd.Parameters.AddWithValue("@IsAvail", item.AvailableRooms > 0);
                                propId = (int)cmd.ExecuteScalar();
                                item.PropertyId = propId;
                            }

                            string insRoom = @"
                                INSERT INTO dbo.Rooms (PropertyId, RoomType, AcType, Rent, TotalRooms, AvailableRooms, IsAvailable)
                                VALUES (@Pid, @RType, @Ac, @Rent, @Total, @Avail, @IsAvail);";
                            using (SqlCommand cmd = new SqlCommand(insRoom, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Pid", propId);
                                cmd.Parameters.AddWithValue("@RType", item.RoomType);
                                cmd.Parameters.AddWithValue("@Ac", item.AcType);
                                cmd.Parameters.AddWithValue("@Rent", item.MonthlyRent);
                                cmd.Parameters.AddWithValue("@Total", item.TotalRooms);
                                cmd.Parameters.AddWithValue("@Avail", item.AvailableRooms);
                                cmd.Parameters.AddWithValue("@IsAvail", item.AvailableRooms > 0);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string updProp = @"
                                UPDATE dbo.Properties
                                SET PropertyName=@Name, PropertyType=@PType, GenderCategory=@Gender,
                                    Location=@Loc, Address=@Addr, MapUrl=@MapUrl, RoomSizeSqFt=@SqFt,
                                    StartingRent=@Rent, IsAvailable=@IsAvail
                                WHERE PropertyId=@Pid;";
                            using (SqlCommand cmd = new SqlCommand(updProp, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Pid", propId);
                                cmd.Parameters.AddWithValue("@Name", item.Name);
                                cmd.Parameters.AddWithValue("@PType", baseType);
                                cmd.Parameters.AddWithValue("@Gender", genderCat);
                                cmd.Parameters.AddWithValue("@Loc", item.Locality);
                                cmd.Parameters.AddWithValue("@Addr", item.Address);
                                cmd.Parameters.AddWithValue("@MapUrl", (object)item.MapUrl ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@SqFt", item.RoomSizeSqFt);
                                cmd.Parameters.AddWithValue("@Rent", item.MonthlyRent);
                                cmd.Parameters.AddWithValue("@IsAvail", item.AvailableRooms > 0);
                                cmd.ExecuteNonQuery();
                            }

                            string updRoom = @"
                                UPDATE dbo.Rooms
                                SET RoomType=@RType, AcType=@Ac, Rent=@Rent, TotalRooms=@Total, AvailableRooms=@Avail, IsAvailable=@IsAvail
                                WHERE PropertyId=@Pid;";
                            using (SqlCommand cmd = new SqlCommand(updRoom, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Pid", propId);
                                cmd.Parameters.AddWithValue("@RType", item.RoomType);
                                cmd.Parameters.AddWithValue("@Ac", item.AcType);
                                cmd.Parameters.AddWithValue("@Rent", item.MonthlyRent);
                                cmd.Parameters.AddWithValue("@Total", item.TotalRooms);
                                cmd.Parameters.AddWithValue("@Avail", item.AvailableRooms);
                                cmd.Parameters.AddWithValue("@IsAvail", item.AvailableRooms > 0);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand delFac = new SqlCommand("DELETE FROM dbo.PropertyFacilities WHERE PropertyId=@Pid", conn, tx))
                        {
                            delFac.Parameters.AddWithValue("@Pid", propId);
                            delFac.ExecuteNonQuery();
                        }

                        if (!string.IsNullOrWhiteSpace(item.FacilitiesSummary))
                        {
                            var facNames = item.FacilitiesSummary.Split(new[] { "•" }, StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim());
                            foreach (var fname in facNames)
                            {
                                string insFac = @"INSERT INTO dbo.PropertyFacilities (PropertyId, FacilityId)
                                                  SELECT @Pid, FacilityId FROM dbo.Facilities WHERE FacilityName = @FName;";
                                using (SqlCommand fCmd = new SqlCommand(insFac, conn, tx))
                                {
                                    fCmd.Parameters.AddWithValue("@Pid", propId);
                                    fCmd.Parameters.AddWithValue("@FName", fname);
                                    fCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        SavePropertyImages(conn, tx, propId, item.ImagePaths);
                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void DeleteProperty(int propertyId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Properties WHERE PropertyId = @Pid", conn))
                {
                    cmd.Parameters.AddWithValue("@Pid", propertyId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateRoomAvailability(int propertyId, int availableRooms)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE dbo.Rooms SET AvailableRooms = @Avail, IsAvailable = CASE WHEN @Avail > 0 THEN 1 ELSE 0 END WHERE PropertyId = @Pid;
                    UPDATE dbo.Properties SET IsAvailable = CASE WHEN @Avail > 0 THEN 1 ELSE 0 END WHERE PropertyId = @Pid;";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Pid", propertyId);
                    cmd.Parameters.AddWithValue("@Avail", availableRooms);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static List<string> GetPropertyImages(SqlConnection conn, int propertyId)
        {
            var paths = new List<string>();
            string sql = "SELECT ImagePath FROM dbo.PropertyImages WHERE PropertyId = @Pid ORDER BY IsPrimary DESC, ImageId ASC;";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Pid", propertyId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) paths.Add(r.GetString(0));
                }
            }
            return paths;
        }

        private static void SavePropertyImages(SqlConnection conn, SqlTransaction tx, int propertyId, List<string> imagePaths)
        {
            using (SqlCommand del = new SqlCommand("DELETE FROM dbo.PropertyImages WHERE PropertyId = @Pid", conn, tx))
            {
                del.Parameters.AddWithValue("@Pid", propertyId);
                del.ExecuteNonQuery();
            }

            if (imagePaths == null) return;
            for (int i = 0; i < imagePaths.Count; i++)
            {
                string path = imagePaths[i];
                string ext = Path.GetExtension(path);
                string ins = @"INSERT INTO dbo.PropertyImages (PropertyId, ImagePath, FileExtension, IsPrimary)
                               VALUES (@Pid, @Path, @Ext, @IsPrimary);";
                using (SqlCommand cmd = new SqlCommand(ins, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@Pid", propertyId);
                    cmd.Parameters.AddWithValue("@Path", path);
                    cmd.Parameters.AddWithValue("@Ext", (object)ext ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsPrimary", i == 0 ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int CreateBookingRequest(int propertyId, int studentId, string preferredRoom, string remarks)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO dbo.BookingRequests (PropertyId, StudentId, PreferredRoom, Remarks, Status)
                    OUTPUT INSERTED.RequestId
                    VALUES (@Pid, @Sid, @Room, @Remarks, 'Pending');";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Pid", propertyId);
                    cmd.Parameters.AddWithValue("@Sid", studentId);
                    cmd.Parameters.AddWithValue("@Room", preferredRoom);
                    cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim());
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public static List<BookingRequestItem> GetStudentRequests(int studentId)
        {
            var list = new List<BookingRequestItem>();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT br.RequestId, p.PropertyName, br.PreferredRoom, br.RequestDate, ISNULL(br.Remarks, ''), br.Status
                    FROM dbo.BookingRequests br
                    INNER JOIN dbo.Properties p ON br.PropertyId = p.PropertyId
                    WHERE br.StudentId = @Sid
                    ORDER BY br.RequestId DESC;";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Sid", studentId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new BookingRequestItem
                            {
                                RequestId = r.GetInt32(0),
                                PropertyName = r.GetString(1),
                                PreferredRoom = r.GetString(2),
                                RequestDate = r.GetDateTime(3).ToString("dd MMM yyyy, hh:mm tt"),
                                Remarks = r.GetString(4),
                                Status = r.GetString(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static List<BookingRequestItem> GetOwnerRequests(int? ownerId)
        {
            var list = new List<BookingRequestItem>();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT br.RequestId, u.FullName, u.Phone, ISNULL(u.CollegeName, 'Verified Student'), p.PropertyName, br.PreferredRoom, br.RequestDate, ISNULL(br.Remarks, ''), br.Status
                    FROM dbo.BookingRequests br
                    INNER JOIN dbo.Properties p ON br.PropertyId = p.PropertyId
                    INNER JOIN dbo.Users u ON br.StudentId = u.UserId
                    WHERE (@OwnerId IS NULL OR p.OwnerId = @OwnerId)
                    ORDER BY br.RequestId DESC;";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@OwnerId", (object)ownerId ?? DBNull.Value);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new BookingRequestItem
                            {
                                RequestId = r.GetInt32(0),
                                StudentName = r.GetString(1),
                                StudentPhone = r.GetString(2),
                                CollegeCourse = r.GetString(3),
                                PropertyName = r.GetString(4),
                                PreferredRoom = r.GetString(5),
                                RequestDate = r.GetDateTime(6).ToString("dd MMM yyyy, hh:mm tt"),
                                Remarks = r.GetString(7),
                                Status = r.GetString(8)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static void UpdateBookingStatus(int requestId, string newStatus)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE dbo.BookingRequests SET Status = @Status WHERE RequestId = @Rid", conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@Rid", requestId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}