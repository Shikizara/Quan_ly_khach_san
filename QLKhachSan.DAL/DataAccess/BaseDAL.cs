using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

namespace QLKhachSan.DAL.DataAccess;

public abstract class BaseDAL
{
    protected const string ChuoiKetNoi = 
    @"Server=(localdb)\MSSQLLocalDB;Database=QLKhachSan;Trusted_Connection=true;TrustServerCertificate=true;";

    protected DataTable ExecuteQuery(string tenSP, params SqlParameter[] thamso)
    {
        using var conn = new SqlConnection(ChuoiKetNoi);
        using var cmd = new SqlCommand(tenSP, conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddRange(thamso);
        using var da = new SqlDataAdapter(cmd);
        var bang = new DataTable();
        da.Fill(bang);
        return bang;
    }
    protected void ExcuteNonQuery(string tenSP, params SqlParameter[] thamso)
    {
        using var conn = new SqlConnection(ChuoiKetNoi);
        using var cmd = new SqlCommand(tenSP, conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddRange(thamso);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    protected object? ExecuteScalar(string tenSP, params SqlParameter[] thamso)
    {
        using var conn = new SqlConnection(ChuoiKetNoi);
        using var cmd = new SqlCommand(tenSP, conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddRange(thamso);
        conn.Open();
        var kq = cmd.ExecuteScalar();
        return kq == DBNull.Value ? null : kq;
    }
}