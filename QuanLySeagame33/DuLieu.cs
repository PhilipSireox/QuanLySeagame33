using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLySeagame33
{
    public static class DuLieu
    {
        public static string ChuoiKetNoi = @"Data Source=localhost;Initial Catalog=QuanLySeagame33;Integrated Security=True;TrustServerCertificate=True";
        public static readonly List<string> DanhSachQuocGia = new List<string>
        {
            "Thái Lan",
            "Indonesia",
            "Việt Nam",
            "Philippines",
            "Singapore",
            "Malaysia",
            "Myanmar",
            "Lào",
            "Brunei",
            "Đông Timor",
            "Campuchia"
        };

        public static DataTable LayBang(string cauLenhSql, params SqlParameter[] thamSo)
        {
            DataTable bang = new DataTable();
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi))
            {
                if (thamSo != null && thamSo.Length > 0)
                {
                    lenh.Parameters.AddRange(thamSo);
                }
                using (SqlDataAdapter boChuyenDoi = new SqlDataAdapter(lenh))
                {
                    boChuyenDoi.Fill(bang);
                }
            }
            return bang;
        }

        public static int ThucThi(string cauLenhSql, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi))
            {
                if (thamSo != null && thamSo.Length > 0)
                {
                    lenh.Parameters.AddRange(thamSo);
                }
                ketNoi.Open();
                return lenh.ExecuteNonQuery();
            }
        }

        public static object LayGiaTriDon(string cauLenhSql, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi))
            {
                if (thamSo != null && thamSo.Length > 0)
                {
                    lenh.Parameters.AddRange(thamSo);
                }
                ketNoi.Open();
                return lenh.ExecuteScalar();
            }
        }
    }
}
