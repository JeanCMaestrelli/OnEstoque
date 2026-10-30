using Npgsql;
using Dapper;
using OnEstoque.Models;
using OnEstoque.Dto;

namespace OnEstoque.Services
{
    public static class Helper
    {
        private static readonly string ConnectionString;

        static Helper()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            ConnectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public static List<T> DLookup<T>(string query, object? parameters = null)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            var result = connection.Query<T>(query, parameters);
            connection.Close();
            return result.ToList();
        }  
    }

}
