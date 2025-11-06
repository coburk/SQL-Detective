using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Text;

namespace SQL_Detective.Database
{
    // Class to manage database connections and queries
    public class DatabaseManager
    {
        private string connectionString;

        public DatabaseManager()
        {
            // Build the connection string for SQL Server with Windows Authentication
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = "localhost";
            builder.InitialCatalog = "SequelCityCrimesDB";
            builder.IntegratedSecurity = true;
            builder.TrustServerCertificate = true;

            this.connectionString = builder.ToString();

        }

        // Method to test the database connection
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.connectionString))
                {
                    connection.Open();
                    Console.WriteLine("Connected to database SequelCityCrimesDB using C#!");
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Connection failed: {ex.Message}");
                return false;
            }
        }

        // Method to execute a query and return a DataTable
        public DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(this.connectionString))
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
            }
            return dataTable;
        }

        // Method to get filtered crimes based on parameters
        public DataTable GetFilteredCrimes(string crimeType, DateTime? startDate, DateTime? endDate, string city)
        {
            DataTable dataTable = new DataTable();
            try
            {
                StringBuilder whereClauseBuilder = new StringBuilder("1 = 1");

                if (!string.IsNullOrEmpty(crimeType))
                {
                    whereClauseBuilder.Append($" AND CrimeID IN (SELECT CrimeID FROM CrimeType WHERE CrimeTypeDescription = @crimeType)");
                }

                if (!string.IsNullOrEmpty(city))
                {
                    whereClauseBuilder.Append($" AND ReportCity = @city");
                }

                // Use BETWEEN for the date range
                if (startDate.HasValue && endDate.HasValue)
                {
                    whereClauseBuilder.Append($" AND CAST(ReportDate AS date) BETWEEN @startDate AND @endDate");
                }
                else if (startDate.HasValue) // Case for a single start date
                {
                    whereClauseBuilder.Append($" AND CAST(ReportDate AS date) >= @startDate");
                }

                string query = $"SELECT ReportID, ReportDescription FROM CrimeSceneReport WHERE {whereClauseBuilder.ToString()}";

                using (SqlConnection connection = new SqlConnection(this.connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(crimeType))
                        {
                            command.Parameters.AddWithValue("@crimeType", crimeType);
                        }

                        if (!string.IsNullOrEmpty(city))
                        {
                            command.Parameters.AddWithValue("@city", city);
                        }

                        if (startDate.HasValue)
                        {
                            command.Parameters.AddWithValue("@startDate", startDate.Value.Date);
                        }

                        if (endDate.HasValue)
                        {
                            command.Parameters.AddWithValue("@endDate", endDate.Value.Date);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error executing filtered query: {ex.Message}");
            }
            return dataTable;
        }


        // Method to get distinct values from a specified column in a specified table
        public DataTable GetDistinctValues(string tableName, string columnName)
        {
            // Use a parameterized query to prevent SQL injection, although in this
            // case, the table and column names themselves are part of the schema.
            string query = $"SELECT DISTINCT [{columnName}] FROM [{tableName}] ORDER BY [{columnName}]";
            return ExecuteQuery(query);
        }

    }
}
