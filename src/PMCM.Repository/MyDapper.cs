using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PMCM.Repository
{
    public static class MyDapper
    {

        public static IDbConnection CreateConnection(string connectionString)
        {
            return new SqlConnection(connectionString);
        }

        public static SqlConnection CreateSqlConnection(string connectionString)
        {
            return new SqlConnection(connectionString);
        }
    }
}
