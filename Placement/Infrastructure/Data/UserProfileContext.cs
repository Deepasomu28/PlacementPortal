using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;

namespace InfraStructure.Data
{
    public class UserProfileContext
    {
        private readonly IConfiguration _configuration;
        public UserProfileContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IDbConnection CreateConnection()
          => new SqlConnection(_configuration.GetConnectionString("ConnectionString"));
    }
}
