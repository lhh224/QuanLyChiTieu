using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;
using QuanLyChiTieu.Controls;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Forms
{
    public partial class ThemMucTieu : MaterialForm
    {
        private UC_MucTieu parentControl;
        private CSDL db;
        public ThemMucTieu(UC_MucTieu parent)
        {
            InitializeComponent();
            this.parentControl = parent;
            db = new CSDL();
        }


        private void btn_ThemMT_Click(object sender, EventArgs e)
        {
            try
            {
                if (!float.TryParse(txt_TienMT.Text, out float soTien))
                {
                    MessageBox.Show("Số tiền không hợp lệ! Vui lòng nhập số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = @"
                    INSERT INTO MucTieuChiTieu (TenMT, LoaiMT, SoTienMT, NgayBD, NgayKT, TrangThai, MaND)
                    OUTPUT INSERTED.MaMT
                    VALUES (@TenMT, @LoaiMT, @SoTienMT, @NgayBD, @NgayKT, @TrangThai, @MaND)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@TenMT", SqlDbType.NVarChar) { Value = txt_TenMT.Text },
                    new SqlParameter("@LoaiMT", SqlDbType.NVarChar) { Value = cb_LoaiMT.SelectedItem.ToString() },
                    new SqlParameter("@SoTienMT", SqlDbType.Float) { Value = soTien },
                    new SqlParameter("@NgayBD", SqlDbType.DateTime) { Value = dtp_NgayBD.Value },
                    new SqlParameter("@NgayKT", SqlDbType.DateTime) { Value = dtp_NgayKT.Value },
                    new SqlParameter("@TrangThai", SqlDbType.NVarChar) { Value = lb_TrangThai.Text},
                    new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung }

                };

                object result = db.ThucThiLenh(query, parameters);

                if (result != null && int.TryParse(result.ToString(), out int newMaMT))
                {
                    MessageBox.Show($"Thêm mục tiêu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    parentControl?.LoadDataToListView();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm mục tiêu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }       

        private void btn_ThoatMT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ThemMucTieu_Load(object sender, EventArgs e)
        {
            cb_LoaiMT.Items.Clear();
            cb_LoaiMT.Items.Add("Chi Tiêu");
            cb_LoaiMT.Items.Add("Tiết Kiệm");
            cb_LoaiMT.SelectedIndex = 0;
            cb_LoaiMT.DropDownStyle = ComboBoxStyle.DropDownList;           
        }

        

    }
}
