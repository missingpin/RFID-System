using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace RFIDAttendanceSystem.Database
{
    public class DatabaseConnector
    {

        public string ConnectionString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        public string GetConnection()
        {
            return ConnectionString ?? string.Empty;
        }
    }
}
