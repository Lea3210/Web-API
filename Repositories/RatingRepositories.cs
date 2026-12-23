using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Entities;

namespace Repositories
{
    public class RatingRepositories : IRatingRepositories
    {
        private readonly StoreDBContext _context;
        private IConfiguration _configuration;


        //A constructor must have the same name as its class (RatingRepositories): this is why the project doesn't build
        public RatingRepository(StoreDBContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public int AddRating(Rating rating)
        {
            // define INSERT query with parameters
            string query = "INSERT INTO RATING(HOST, METHOD, PATH, REFERER, USER_AGENT, Record_Date) " +
            "VALUES (@HOST, @METHOD, @PATH, @REFERER, @USER_AGENT, @Record_Date) ";

            // create connection and command
            using (SqlConnection cn = new SqlConnection(_configuration.GetConnectionString("Home")))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                // define parameters and their values
                cmd.Parameters.Add("@HOST", SqlDbType.NVarChar, 50).Value = rating.Host;
                cmd.Parameters.Add("@METHOD", SqlDbType.NChar, 10).Value = rating.Method;
                cmd.Parameters.Add("@PATH", SqlDbType.NVarChar, 50).Value = rating.Path;
                cmd.Parameters.Add("@REFERER", SqlDbType.NVarChar, 100).Value = rating.Referer;
                cmd.Parameters.Add("@USER_AGENT", SqlDbType.NVarChar).Value = rating.UserAgent;
                cmd.Parameters.Add("@Record_Date", SqlDbType.DateTime).Value = rating.RecordDate;

                // open connection, execute INSERT, close connection
                cn.Open();
                int rowAffected = cmd.ExecuteNonQuery();
                cn.Close();
                return rowAffected;
            }
        }
    }
}
