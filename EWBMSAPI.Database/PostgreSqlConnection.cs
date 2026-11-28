using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace EWBMSAPI.Database
{
    public class PostgreSqlConnection
    {
        private readonly string _connectionString;

        public PostgreSqlConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(
                "PostgreSQLConnection")
                ?? throw new InvalidOperationException(
                    "PostgreSQL connection string not found.");
        }

        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
