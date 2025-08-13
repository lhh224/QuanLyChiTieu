using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace QuanLyChiTieu.Forms
{
    public partial class FormDangKy : MaterialForm
    {
        private readonly string connectionString;

        public FormDangKy()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["QuanLyChiTieu"]?.ConnectionString;
        }


        private void btn_DangKy_Click(object sender, EventArgs e)
        {
            string tenND = txt_TenTK.Text.Trim();
            string matKhau = txt_MatKhauDK.Text.Trim();

            if (string.IsNullOrEmpty(tenND) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("Lỗi cấu hình: Chuỗi kết nối không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM NguoiDung WHERE TenND = @TenND";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@TenND", tenND);
                        int userCount = (int)checkCmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show("Tên người dùng đã tồn tại! Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO NguoiDung (TenND, MatKhau, TrangThai) VALUES (@TenND, @MatKhau, 1)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@TenND", tenND);
                        insertCmd.Parameters.AddWithValue("@MatKhau", matKhau);

                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();                           
                        }
                        else
                        {
                            MessageBox.Show("Đăng ký thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_ThoatDK_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
