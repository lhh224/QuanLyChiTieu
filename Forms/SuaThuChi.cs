using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Forms
{
    public partial class SuaThuChi : MaterialForm
    {
        private int MaTC;
        private CSDL db;
        public SuaThuChi(int maTC)
        {
            InitializeComponent();
            this.MaTC = maTC;
            db = new CSDL();

        }

        private void btn_ThoatTC_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SuaThuChi_Load(object sender, EventArgs e)
        {
            LoadDanhMucToComboBox();
            cb_ThuChi.Items.Add("Thu");
            cb_ThuChi.Items.Add("Chi");
            cb_ThuChi.SelectedIndex = 0;
            LoadData();
        }

        private void LoadDanhMucToComboBox()
        {
            try
            {
                string query = "SELECT MaDM, TenDM FROM DanhMucTaiChinh WHERE MaND = @MaND"; ;
                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung)
                };
                DataTable dt = db.ThucThiTruyVan(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    cb_DanhMuc.DataSource = dt;
                    cb_DanhMuc.DisplayMember = "TenDM";
                    cb_DanhMuc.ValueMember = "MaDM";
                }
                else
                {
                    MessageBox.Show("Không thể tải danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT TenKTC, MaDM, SoTienTC, NgayGiaoDich, GhiChuTC FROM KhoanThuChi WHERE MaTC = @MaTC AND MaND = @MaND";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaTC", SqlDbType.Int) { Value = MaTC },
                    new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung)
                };
                DataTable dt = db.ThucThiTruyVan(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txt_TienTC.Text = row["SoTienTC"].ToString();
                    txt_GhiChu.Text = row["GhiChuTC"].ToString();
                    dtp_NgayTC.Value = Convert.ToDateTime(row["NgayGiaoDich"]);

                    cb_DanhMuc.SelectedValue = row["MaDM"];

                    cb_ThuChi.SelectedItem = (row["TenKTC"].ToString() == "Thu") ? "Thu" : "Chi";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu khoản thu/chi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu khoản thu/chi: " + ex.Message);
            }
        }

        private void btn_SuaTC_Click(object sender, EventArgs e)
        {
            if (CapNhatKhoanThuChi())
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo");
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi");
            }
        }

        public bool CapNhatKhoanThuChi()
        {
            try
            {
                string query = "UPDATE KhoanThuChi SET TenKTC = @TenKTC, MaDM = @MaDM, SoTienTC = @SoTien, NgayGiaoDich = @NgayGD, GhiChuTC = @GhiChu WHERE MaTC = @MaTC";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaTC", SqlDbType.Int) { Value = this.MaTC },
                    new SqlParameter("@TenKTC", SqlDbType.NVarChar) { Value = cb_ThuChi.SelectedItem.ToString() },
                    new SqlParameter("@MaDM", SqlDbType.Int) { Value = Convert.ToInt32(cb_DanhMuc.SelectedValue) },
                    new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = Convert.ToDecimal(txt_TienTC.Text) },
                    new SqlParameter("@NgayGD", SqlDbType.DateTime) { Value = dtp_NgayTC.Value },
                    new SqlParameter("@GhiChu", SqlDbType.NVarChar) { Value = txt_GhiChu.Text }
                };

                int result = db.ThucThiLenh(query, parameters);
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi");
                return false;
            }
        }
    }
}
