using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using HotelMaster_Pro.Common.Utilities;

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
                    await Logs.LogInformationAsync("Database connection opened successfully");
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Failed to open database connection, Error: {ex.Message}");
                throw;
            }
        }

        public async void CloseConnection()
        {
            try
            {
                if (_connection != null && _connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                    await Logs.LogInformationAsync("Database connection closed");
                }
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Error closing database connection, Error: {ex.Message}"); }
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
                await Logs.LogInformationAsync("Database transaction started");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Failed to begin transaction, Error: {ex.Message}");
                throw;
            }
        }

        public async void CommitTransaction()
        {
            try
            {
                if (_transaction != null)
                {
                    _transaction.Commit();
                    await Logs.LogTransactionAsync("COMMIT", true);
                    _transaction = null;
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Failed to commit transaction, Error: {ex.Message}");
                throw;
            }
        }

        public async void RollbackTransaction()
        {
            try
            {
                if (_transaction != null)
                {
                    _transaction.Rollback();
                    await Logs.LogTransactionAsync("ROLLBACK", true);
                    _transaction = null;
                }
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Failed to rollback transaction, Error: {ex.Message}"); }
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
                await Logs.LogErrorAsync($"Error executing query: {query}, Error: {ex.Message}");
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
                await Logs.LogErrorAsync($"Error executing non-query: {query}, Error: {ex.Message}");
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
                await Logs.LogErrorAsync($"Error executing scalar query: {query}, Error: {ex.Message}");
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
                    using (var reader = await command.ExecuteReaderAsync()) { dataTable.Load(reader); }
                }
                await Logs.LogInformationAsync($"Stored procedure '{procedureName}' executed successfully");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error executing stored procedure: {procedureName}, Error: {ex.Message}");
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
                    await Logs.LogInformationAsync($"Stored procedure '{procedureName}' executed successfully");
                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error executing stored procedure: {procedureName}, Error: {ex.Message}");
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
