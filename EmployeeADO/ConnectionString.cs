using Microsoft.AspNetCore.Hosting.Server;

namespace EmployeeADO
{
    public class ConnectionString
    {
        private static string _connectionString = "Server=localhost; Database=EmployeeDB;Trusted_Connection=True; TrustServerCertificate=True";
    
        public static string GetConnectionString()
        {
            return _connectionString;
        }
    }
}
