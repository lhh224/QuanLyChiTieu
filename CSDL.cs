using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyChiTieu
{
    internal class CSDL
    {
        private string chuoiKetNoi;
        public CSDL()
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return; 
            }
            var connectionStringSetting = ConfigurationManager.ConnectionStrings["QuanLyChiTieu"];
            if (connectionStringSetting == null || string.IsNullOrEmpty(connectionStringSetting.ConnectionString))
            {
                throw new Exception("Không tìm thấy chuỗi kết nối trong App.config! Vui lòng kiểm tra lại.");
            }
            chuoiKetNoi = connectionStringSetting.ConnectionString;
        }

        public SqlConnection TaoKetNoi()
        {
            if (string.IsNullOrEmpty(chuoiKetNoi))
            {
                throw new Exception("Lỗi: Chuỗi kết nối chưa được khởi tạo. Hãy kiểm tra lại App.config.");
            }

            try
            {
                SqlConnection connection = new SqlConnection(chuoiKetNoi);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo kết nối SQL: " + ex.Message);
            }
        }

        public DataTable ThucThiTruyVan(string cauLenh, SqlParameter[] thamSo = null)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            {
                using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                {
                    if (thamSo != null)
                    {
                        lenh.Parameters.AddRange(thamSo);
                    }
                    using (SqlDataAdapter boThichUng = new SqlDataAdapter(lenh))
                    {
                        DataTable bangDuLieu = new DataTable();
                        boThichUng.Fill(bangDuLieu);
                        return bangDuLieu;
                    }
                }
            }
        }
        public int ThucThiLenh(string cauLenh, SqlParameter[] thamSo = null)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                {
                    if (thamSo != null)
                    {
                        lenh.Parameters.AddRange(thamSo);
                    }
                    return lenh.ExecuteNonQuery();
                }
            }
        }

        public object ThucThiGiaTriDon(string cauLenh, SqlParameter[] thamSo = null)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                {
                    if (thamSo != null)
                    {
                        lenh.Parameters.AddRange(thamSo);
                    }
                    return lenh.ExecuteScalar();
                }
            }
        }

        public bool KiemTraKetNoi()
        {
            try
            {
                using (SqlConnection ketNoi = TaoKetNoi())
                {
                    ketNoi.Open();
                    Console.WriteLine("Kết nối thành công!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi kết nối: " + ex.Message);
                return false;
            }
        }

        public class NguoiDung
        {
            public int MaNguoiDung { get; set; }
            public string TenDangNhap { get; set; }
            public bool TrangThai { get; set; }
        }
        public NguoiDung KiemTraDangNhap(string tenND, string matKhau)
        {
            using (SqlConnection conn = TaoKetNoi())
            {
                conn.Open();
                string query = "SELECT MaND, TenND, TrangThai FROM NguoiDung WHERE TenND = @TenND AND MatKhau = @MatKhau";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenND", tenND);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new NguoiDung
                            {
                                MaNguoiDung = reader.GetInt32(0),
                                TenDangNhap = reader.GetString(1),
                                TrangThai = reader.GetBoolean(2)
                            };
                        }
                    }
                }
            }
            return null;
        }       



    }
}
