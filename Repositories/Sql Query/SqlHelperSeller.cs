using Microsoft.Data.SqlClient;
using System.Data;


public class SqlHelperSeller
{
    private readonly string _connectionString;

    public SqlHelperSeller(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("sonn");
    }

    // Run SELECT query and return result
    public DataTable RunQuery(string query)
    {
        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
            conn.Close();
        }

        return dt;
    }
}
