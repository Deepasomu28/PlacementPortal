using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;
using Newtonsoft.Json;

namespace InfraStructure.Data
{
    public class DatabaseContext
    {
        private readonly IConfiguration _configuration;

        public DatabaseContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        public IDbConnection CreateConnection()
        {
            string connectionString = _configuration.GetSection("ConnectionString").Value;
            IDbConnection conn = new SqlConnection(connectionString);
            return conn;
        }
    }
}
