using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyChiTieu.Forms;
using static QuanLyChiTieu.Forms.FormDangNhap;



namespace QuanLyChiTieu.Controls
{
    public partial class UC_ThuChi : UserControl
    {
        private CSDL db;
        public UC_ThuChi()
        {
            InitializeComponent();
            db = new CSDL();
            LoadDataToListView();
        }

        private void ToolThemTC_Click(object sender, EventArgs e)
        {
            ThemThuChi form = new ThemThuChi(this);
            form.ShowDialog();
        }

        private void ToolSuaTC_Click(object sender, EventArgs e)
        {
            if (lv_ThuChi.SelectedItems.Count > 0)
            {
                int maTC = Convert.ToInt32(lv_ThuChi.SelectedItems[0].Tag);

                string query = "SELECT COUNT(*) FROM KhoanThuChi WHERE MaTC = @MaTC AND MaND = @MaND";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung },
            new SqlParameter("@MaTC", SqlDbType.Int) { Value = maTC }
                };

                object result = db.ThucThiGiaTriDon(query, parameters);
                int count = (result != null) ? Convert.ToInt32(result) : 0;

                if (count > 0)
                {
                    SuaThuChi suaForm = new SuaThuChi(maTC);
                    suaForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Bạn không có quyền chỉnh sửa khoản thu/chi này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khoản thu/chi để chỉnh sửa!");
            }

            LoadDataToListView();
        }

        private void ToolXoaTC_Click(object sender, EventArgs e)
        {
            if (lv_ThuChi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maTC = Convert.ToInt32(lv_ThuChi.SelectedItems[0].Tag);

                    string query = "DELETE FROM KhoanThuChi WHERE MaTC = @MaTC AND MaND = @MaND;";
                    SqlParameter[] parameters = {
                    new SqlParameter("@MaTC", maTC),
                    new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung)
                    };

                    int result = db.ThucThiLenh(query, parameters);

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lv_ThuChi.Items.Remove(lv_ThuChi.SelectedItems[0]);
                        LoadDataToListView();
                    }
                    else
                    {
                        MessageBox.Show("Xóa không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LoadDataToListView()
        {
            if (lv_ThuChi == null) return;
            lv_ThuChi.Items.Clear();

            try
            {
                string query = "SELECT KTC.MaTC, KTC.TenKTC, DM.TenDM, KTC.SoTienTC, KTC.NgayGiaoDich, KTC.GhiChuTC " +
                "FROM KhoanThuChi KTC " +
                "JOIN DanhMucTaiChinh DM ON KTC.MaDM = DM.MaDM " + 
                "WHERE KTC.MaND = @MaND";
                SqlParameter[] parameters = { new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung) };
                DataTable dt = db.ThucThiTruyVan(query, parameters);
                int stt = 1;
                foreach (DataRow row in dt.Rows)
                {
                    var item = new ListViewItem(stt.ToString());
                    item.SubItems.Add(row["TenDM"].ToString());
                    item.SubItems.Add(row["TenKTC"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(row["SoTienTC"]).ToString("N0") + " VND");
                    item.SubItems.Add(Convert.ToDateTime(row["NgayGiaoDich"]).ToString("dd/MM/yyyy"));
                    item.SubItems.Add(row["GhiChuTC"].ToString());
                    item.Tag = row["MaTC"];

                    lv_ThuChi.Items.Add(item);
                    stt++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UC_ThuChi_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }
        }

        private void ToolLamMoi_Click(object sender, EventArgs e)
        {
            LoadDataToListView();
        }
    }
}
