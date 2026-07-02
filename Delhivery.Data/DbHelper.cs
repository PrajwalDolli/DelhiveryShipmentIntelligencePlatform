using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delhivery.Data
{
    public static class DbHelper
    {
        private static readonly string _connectionString =
           "Server=ACU-HYD-LT-1927;Database=DelhiveryDSIP;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
