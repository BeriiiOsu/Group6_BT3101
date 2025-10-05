using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HotelMaster_Pro.UI.Utils
{
    public class DatabaseUtil : IDisposable
    {
        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _disposed = false;

        public DatabaseUtil()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["HotelMasterProDB"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'HotelMasterProDB' not found in configuration file.");
            }
            _connection = new SqlConnection(connectionString);
        }

        public async Task OpenConnectionAsync()
        {
            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                    //Logs.LogInfo("Database connection opened successfully");
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError("Failed to open database connection", ex);
                throw;
            }
        }

        public void CloseConnection()
        {
            try
            {
                if (_connection != null && _connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                    //Logs.LogInfo("Database connection closed");
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError("Error closing database connection", ex);
            }
        }

        public async Task BeginTransactionAsync()
        {
            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    await OpenConnectionAsync();
                }
                _transaction = _connection.BeginTransaction();
                //Logs.LogInfo("Database transaction started");
            }
            catch (Exception ex)
            {
                //Logs.LogError("Failed to begin transaction", ex);
                throw;
            }
        }

        public void CommitTransaction()
        {
            try
            {
                if (_transaction != null)
                {
                    _transaction.Commit();
                    //Logs.LogTransaction("COMMIT", true);
                    _transaction = null;
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError("Failed to commit transaction", ex);
                throw;
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                if (_transaction != null)
                {
                    _transaction.Rollback();
                    //Logs.LogTransaction("ROLLBACK", true);
                    _transaction = null;
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError("Failed to rollback transaction", ex);
            }
        }

        private SqlCommand CreateCommand(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            var command = new SqlCommand(commandText, _connection, _transaction)
            {
                CommandType = commandType
            };

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            return command;
        }

        public async Task<DataTable> ExecuteQueryAsync(string query, SqlParameter[] parameters = null)
        {
            var dataTable = new DataTable();
            try
            {
                using (var command = CreateCommand(query, CommandType.Text, parameters))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError($"Error executing query: {query}", ex);
                throw;
            }
            return dataTable;
        }

        public async Task<int> ExecuteNonQueryAsync(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (var command = CreateCommand(query, CommandType.Text, parameters))
                {
                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError($"Error executing non-query: {query}", ex);
                throw;
            }
        }

        public async Task<object> ExecuteScalarAsync(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (var command = CreateCommand(query, CommandType.Text, parameters))
                {
                    return await command.ExecuteScalarAsync();
                }
            }
            catch (Exception ex)
            {
                //Logs.LogError($"Error executing scalar query: {query}", ex);
                throw;
            }
        }

        public async Task<DataTable> ExecuteStoredProcedureAsync(string procedureName, SqlParameter[] parameters = null)
        {
            var dataTable = new DataTable();
            try
            {
                using (var command = CreateCommand(procedureName, CommandType.StoredProcedure, parameters))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dataTable.Load(reader);
                    }
                }
                //Logs.LogInfo($"Stored procedure '{procedureName}' executed successfully");
            }
            catch (Exception ex)
            {
                //Logs.LogError($"Error executing stored procedure: {procedureName}", ex);
                throw;
            }
            return dataTable;
        }

        public async Task<int> ExecuteStoredProcedureNonQuery(string procedureName, SqlParameter[] parameters = null)
        {
            try
            {
                using (var command = CreateCommand(procedureName, CommandType.StoredProcedure, parameters))
                {
                    return await command.ExecuteNonQueryAsync();
                }
                //Logs.LogInfo($"Stored procedure '{procedureName}' executed successfully");
            }
            catch (Exception ex)
            {
                //Logs.LogError($"Error executing stored procedure: {procedureName}", ex);
                throw;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction?.Dispose();
                    if (_connection != null)
                    {
                        CloseConnection();
                        _connection.Dispose();
                    }
                }
                _disposed = true;
            }
        }
    }
}
