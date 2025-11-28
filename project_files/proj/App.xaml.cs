using System.Data.SqlClient;
using System.Configuration;
using System.Windows;

namespace proj
{
    public partial class App : Application
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["DebConnection"].ConnectionString);
        }
    }
}