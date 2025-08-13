using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;
using QuanLyChiTieu.Controls;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Forms
{
    public partial class ThemDanhMuc : MaterialForm
    {
        private UC_DanhMuc parentControl;
        private CSDL db;
        public ThemDanhMuc(UC_DanhMuc parent)
        {
            InitializeComponent();
            this.parentControl = parent;
            db = new CSDL();
        }

        private void btn_ThemDM_Click(object sender, EventArgs e)
        {
            string tenDanhMuc = txt_TenDM.Text.Trim();

            if (string.IsNullOrEmpty(tenDanhMuc))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO DanhMucTaiChinh (TenDM, MaND) VALUES (@TenDM, @MaND)";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@TenDM", SqlDbType.NVarChar) { Value = tenDanhMuc },
            new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung }
                };

                int result = db.ThucThiLenh(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    parentControl.LoadDataToListView();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thêm danh mục thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    MessageBox.Show("Tên danh mục đã tồn tại. Vui lòng chọn tên khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + sqlEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ThoatDM_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
