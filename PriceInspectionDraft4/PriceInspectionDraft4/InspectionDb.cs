using System;
using System.Data;
using System.IO;
using System.Data.SqlServerCe;

namespace PriceInspectionDraft4
{
    public sealed class InspectionDb : IDisposable
    {
        private readonly string _dbPath;
        private readonly string _connString;

        public InspectionDb()
        {
            string wd = Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);

            _dbPath = Path.Combine(wd, "PriceInspection.sdf");
            _connString = "Data Source=" + _dbPath + ";Persist Security Info=False;";
        }

        public void EnsureDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                SqlCeEngine eng = new SqlCeEngine(_connString);
                eng.CreateDatabase();
                eng.Dispose();
            }

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();

                if (!TableExists(cn, "Inspections"))
                {
                    using (SqlCeCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText =
                            "CREATE TABLE Inspections (" +
                            "   InspectionId int IDENTITY(1,1) NOT NULL PRIMARY KEY," +
                            "   LocationName nvarchar(100) NOT NULL," +
                            "   LocationAddress nvarchar(255) NOT NULL," +
                            "   CreatedAt datetime NOT NULL" +
                            ")";
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!TableExists(cn, "InspectionItems"))
                {
                    using (SqlCeCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText =
                            "CREATE TABLE InspectionItems (" +
                            "   ItemId int IDENTITY(1,1) NOT NULL PRIMARY KEY," +
                            "   InspectionId int NOT NULL," +
                            "   RowIndex int NOT NULL," +
                            "   PriceAdvertised nvarchar(50) NULL," +
                            "   ItemDescription nvarchar(255) NULL," +
                            "   UpcCode nvarchar(50) NULL" +
                            ")";
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!IndexExists(cn, "IX_InspectionItems_InspectionId"))
                {
                    using (SqlCeCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText =
                            "CREATE INDEX IX_InspectionItems_InspectionId ON InspectionItems(InspectionId)";
                        cmd.ExecuteNonQuery();
                    }
                }
                if (!TableExists(cn, "TempInspectionItems"))
                {
                    using (SqlCeCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText =
                            "CREATE TABLE TempInspectionItems (" +
                            "   TempItemId int IDENTITY(1,1) NOT NULL PRIMARY KEY," +
                            "   RowIndex int NOT NULL," +
                            "   PriceAdvertised nvarchar(50) NULL," +
                            "   ItemDescription nvarchar(255) NULL," +
                            "   UpcCode nvarchar(50) NULL" +
                            ")";
                        cmd.ExecuteNonQuery();
                    }
                }

            }
        }

        public int SaveInspection(DataTable items, string locationName, string locationAddress, DateTime createdAt)
        {
            if (items == null) throw new ArgumentNullException("items");

            locationName = (locationName ?? "").Trim();
            locationAddress = (locationAddress ?? "").Trim();

            if (locationName.Length == 0) throw new Exception("Location name is required.");
            if (locationAddress.Length == 0) throw new Exception("Location address is required.");

            EnsureDatabase();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int inspectionId;

                        // Insert inspection header
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "INSERT INTO Inspections(LocationName, LocationAddress, CreatedAt) " +
                                "VALUES(@n, @a, @dt)";
                            cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = locationName;
                            cmd.Parameters.Add("@a", SqlDbType.NVarChar, 255).Value = locationAddress;
                            cmd.Parameters.Add("@dt", SqlDbType.DateTime).Value = createdAt;
                            cmd.ExecuteNonQuery();

                            cmd.CommandText = "SELECT @@IDENTITY";
                            inspectionId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert all items into the big table
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "INSERT INTO InspectionItems " +
                                "(InspectionId, RowIndex, PriceAdvertised, ItemDescription, UpcCode) " +
                                "VALUES (@insp, @row, @price, @desc, @upc)";

                            cmd.Parameters.Add("@insp", SqlDbType.Int);
                            cmd.Parameters.Add("@row", SqlDbType.Int);
                            cmd.Parameters.Add("@price", SqlDbType.NVarChar, 50);
                            cmd.Parameters.Add("@desc", SqlDbType.NVarChar, 255);
                            cmd.Parameters.Add("@upc", SqlDbType.NVarChar, 50);

                            for (int i = 0; i < items.Rows.Count; i++)
                            {
                                DataRow r = items.Rows[i];

                                string price = SafeStr(r, "Price Advertised");
                                string desc = SafeStr(r, "Item Description");
                                string upc = SafeStr(r, "UPC Code");

                                // Skip blank rows
                                if (price == "" && desc == "" && upc == "")
                                    continue;

                                cmd.Parameters["@insp"].Value = inspectionId;
                                cmd.Parameters["@row"].Value = i + 1;
                                cmd.Parameters["@price"].Value = (object)price ?? DBNull.Value;
                                cmd.Parameters["@desc"].Value = (object)desc ?? DBNull.Value;
                                cmd.Parameters["@upc"].Value = (object)upc ?? DBNull.Value;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return inspectionId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static string SafeStr(DataRow r, string colName)
        {
            if (r == null || r.Table == null) return "";
            if (!r.Table.Columns.Contains(colName)) return "";
            object o = r[colName];
            return (o == null || o == DBNull.Value) ? "" : Convert.ToString(o);
        }

        private static bool TableExists(SqlCeConnection cn, string tableName)
        {
            using (SqlCeCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME=@t";
                cmd.Parameters.AddWithValue("@t", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static bool IndexExists(SqlCeConnection cn, string indexName)
        {
            using (SqlCeCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.INDEXES WHERE INDEX_NAME=@i";
                cmd.Parameters.AddWithValue("@i", indexName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void Dispose() { }

        public void SaveTempInspection(DataTable items)
        {
            if (items == null) throw new ArgumentNullException("items");
            EnsureDatabase();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // Clear previous temp
                        using (SqlCeCommand del = cn.CreateCommand())
                        {
                            del.Transaction = tx;
                            del.CommandText = "DELETE FROM TempInspectionItems";
                            del.ExecuteNonQuery();
                        }

                        // Insert new temp rows
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "INSERT INTO TempInspectionItems " +
                                "(RowIndex, PriceAdvertised, ItemDescription, UpcCode) " +
                                "VALUES (@row, @price, @desc, @upc)";

                            cmd.Parameters.Add("@row", SqlDbType.Int);
                            cmd.Parameters.Add("@price", SqlDbType.NVarChar, 50);
                            cmd.Parameters.Add("@desc", SqlDbType.NVarChar, 255);
                            cmd.Parameters.Add("@upc", SqlDbType.NVarChar, 50);

                            for (int i = 0; i < items.Rows.Count; i++)
                            {
                                DataRow r = items.Rows[i];

                                string price = SafeStr(r, "Price Advertised");
                                string desc = SafeStr(r, "Item Description");
                                string upc = SafeStr(r, "UPC Code");

                                // Skip blank rows
                                if (price == "" && desc == "" && upc == "")
                                    continue;

                                cmd.Parameters["@row"].Value = i + 1;
                                cmd.Parameters["@price"].Value = (object)price ?? DBNull.Value;
                                cmd.Parameters["@desc"].Value = (object)desc ?? DBNull.Value;
                                cmd.Parameters["@upc"].Value = (object)upc ?? DBNull.Value;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable LoadTempInspection()
        {
            EnsureDatabase();

            DataTable t = BuildEmptyGridTable();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT RowIndex, PriceAdvertised, ItemDescription, UpcCode " +
                        "FROM TempInspectionItems ORDER BY RowIndex";

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        int idx = 1;
                        while (dr.Read())
                        {
                            DataRow r = t.NewRow();
                            r["Index"] = idx++;
                            r["Price Advertised"] = dr.IsDBNull(1) ? "" : dr.GetString(1);
                            r["Item Description"] = dr.IsDBNull(2) ? "" : dr.GetString(2);
                            r["UPC Code"] = dr.IsDBNull(3) ? "" : dr.GetString(3);
                            t.Rows.Add(r);
                        }
                    }
                }
            }

            // Keep at least one row
            if (t.Rows.Count == 0)
            {
                DataRow r = t.NewRow();
                r["Index"] = 1;
                r["Price Advertised"] = "";
                r["Item Description"] = "";
                r["UPC Code"] = "";
                t.Rows.Add(r);
            }

            return t;
        }

        public void ClearTempInspection()
        {
            EnsureDatabase();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM TempInspectionItems";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static DataTable BuildEmptyGridTable()
        {
            DataTable t = new DataTable("Items");

            t.Columns.Add("Index", typeof(int));
            t.Columns.Add("Price Advertised", typeof(string));
            t.Columns.Add("Item Description", typeof(string));
            t.Columns.Add("UPC Code", typeof(string));

            return t;
        }

        public DataTable GetInspectionList()
        {
            EnsureDatabase();

            DataTable t = new DataTable();
            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT InspectionId, LocationName, LocationAddress, CreatedAt " +
                        "FROM Inspections " +
                        "ORDER BY CreatedAt DESC";

                    using (SqlCeDataAdapter da = new SqlCeDataAdapter(cmd))
                    {
                        da.Fill(t);
                    }
                }
            }
            return t;
        }

        public DataTable LoadInspectionItems(int inspectionId)
        {
            EnsureDatabase();

            DataTable t = BuildEmptyGridTable();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT RowIndex, PriceAdvertised, ItemDescription, UpcCode " +
                        "FROM InspectionItems " +
                        "WHERE InspectionId=@id " +
                        "ORDER BY RowIndex";
                    cmd.Parameters.AddWithValue("@id", inspectionId);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        int idx = 1;
                        while (dr.Read())
                        {
                            DataRow r = t.NewRow();
                            r["Index"] = idx++;
                            r["Price Advertised"] = dr.IsDBNull(1) ? "" : dr.GetString(1);
                            r["Item Description"] = dr.IsDBNull(2) ? "" : dr.GetString(2);
                            r["UPC Code"] = dr.IsDBNull(3) ? "" : dr.GetString(3);
                            t.Rows.Add(r);
                        }
                    }
                }
            }

            // keep at least one row
            if (t.Rows.Count == 0)
            {
                DataRow r = t.NewRow();
                r["Index"] = 1;
                r["Price Advertised"] = "";
                r["Item Description"] = "";
                r["UPC Code"] = "";
                t.Rows.Add(r);
            }

            return t;
        }

        public DataRow LoadInspectionHeader(int inspectionId)
        {
            EnsureDatabase();

            DataTable t = new DataTable();
            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT InspectionId, LocationName, LocationAddress, CreatedAt " +
                        "FROM Inspections WHERE InspectionId=@id";
                    cmd.Parameters.AddWithValue("@id", inspectionId);

                    using (SqlCeDataAdapter da = new SqlCeDataAdapter(cmd))
                    {
                        da.Fill(t);
                    }
                }
            }

            return (t.Rows.Count > 0) ? t.Rows[0] : null;
        }

        public void UpdateInspection(int inspectionId, DataTable items, string locationName, string locationAddress, DateTime createdAt)
        {
            if (items == null) throw new ArgumentNullException("items");

            locationName = (locationName ?? "").Trim();
            locationAddress = (locationAddress ?? "").Trim();

            if (inspectionId <= 0) throw new Exception("Invalid inspection id.");
            if (locationName.Length == 0) throw new Exception("Location name is required.");
            if (locationAddress.Length == 0) throw new Exception("Location address is required.");

            EnsureDatabase();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1) Update header
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "UPDATE Inspections " +
                                "SET LocationName=@n, LocationAddress=@a, CreatedAt=@dt " +
                                "WHERE InspectionId=@id";
                            cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = locationName;
                            cmd.Parameters.Add("@a", SqlDbType.NVarChar, 255).Value = locationAddress;
                            cmd.Parameters.Add("@dt", SqlDbType.DateTime).Value = createdAt;
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = inspectionId;

                            int rows = cmd.ExecuteNonQuery();
                            if (rows == 0) throw new Exception("Inspection not found.");
                        }

                        // 2) Delete old items
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "DELETE FROM InspectionItems WHERE InspectionId=@id";
                            cmd.Parameters.AddWithValue("@id", inspectionId);
                            cmd.ExecuteNonQuery();
                        }

                        // 3) Insert new items (same as your SaveInspection insert loop)
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "INSERT INTO InspectionItems " +
                                "(InspectionId, RowIndex, PriceAdvertised, ItemDescription, UpcCode) " +
                                "VALUES (@insp, @row, @price, @desc, @upc)";

                            cmd.Parameters.Add("@insp", SqlDbType.Int);
                            cmd.Parameters.Add("@row", SqlDbType.Int);
                            cmd.Parameters.Add("@price", SqlDbType.NVarChar, 50);
                            cmd.Parameters.Add("@desc", SqlDbType.NVarChar, 255);
                            cmd.Parameters.Add("@upc", SqlDbType.NVarChar, 50);

                            for (int i = 0; i < items.Rows.Count; i++)
                            {
                                DataRow r = items.Rows[i];

                                string price = SafeStr(r, "Price Advertised");
                                string desc = SafeStr(r, "Item Description");
                                string upc = SafeStr(r, "UPC Code");

                                if (price == "" && desc == "" && upc == "")
                                    continue;

                                cmd.Parameters["@insp"].Value = inspectionId;
                                cmd.Parameters["@row"].Value = i + 1;
                                cmd.Parameters["@price"].Value = (object)price ?? DBNull.Value;
                                cmd.Parameters["@desc"].Value = (object)desc ?? DBNull.Value;
                                cmd.Parameters["@upc"].Value = (object)upc ?? DBNull.Value;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void DeleteInspection(int inspectionId)
        {
            if (inspectionId <= 0) throw new Exception("Invalid inspection id.");

            EnsureDatabase();

            using (SqlCeConnection cn = new SqlCeConnection(_connString))
            {
                cn.Open();
                using (SqlCeTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1) delete items first (child rows)
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "DELETE FROM InspectionItems WHERE InspectionId=@id";
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = inspectionId;
                            cmd.ExecuteNonQuery();
                        }

                        // 2) delete header row
                        using (SqlCeCommand cmd = cn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "DELETE FROM Inspections WHERE InspectionId=@id";
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = inspectionId;

                            int rows = cmd.ExecuteNonQuery();
                            if (rows == 0)
                                throw new Exception("Inspection not found (maybe already deleted).");
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }


    }
}
