using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace QuanLyChiTieu.Forms
{
    public partial class FormDangNhap : MaterialForm
    {
        private readonly string connectionString;
        private CSDL db;

        public FormDangNhap()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["QuanLyChiTieu"]?.ConnectionString;
            db = new CSDL();
        }

        public static class CurrentUserSession
        {
            public static int MaNguoiDung { get; set; }
            public static string TenDangNhap { get; set; }
        }




        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            var nguoiDung = db.KiemTraDangNhap(txt_TaiKhoan.Text, txt_MatKhau.Text);
            if (nguoiDung != null)
            {
                CurrentUserSession.MaNguoiDung = nguoiDung.MaNguoiDung;
                CurrentUserSession.TenDangNhap = nguoiDung.TenDangNhap;
               
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!");
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT TrangThai, MaND FROM NguoiDung WHERE TenND = @TenND AND MatKhau = @MatKhau";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenND", txt_TaiKhoan.Text);
                        cmd.Parameters.AddWithValue("@MatKhau", txt_MatKhau.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool trangThai = reader.GetBoolean(0);
                                int userId = reader.GetInt32(1);

                                if (!trangThai)
                                {
                                    MessageBox.Show("Tài khoản đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    CurrentUserSession.MaNguoiDung = userId;
                                    this.Close();
                                    FormChinh.SetUser(txt_TaiKhoan.Text);
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_DangKyCT_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            FormDangKy frm = new FormDangKy();
            frm.ShowDialog();
            this.Show();

        }

        public static void SetUser(string tenNguoiDung, int maND)
        {
            CurrentUserSession.MaNguoiDung = maND;
        }




    }
}
