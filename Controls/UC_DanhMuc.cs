using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyChiTieu.Forms;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Controls
{
    public partial class UC_DanhMuc : UserControl
    {
        private CSDL db; 
        public UC_DanhMuc()
        {
            InitializeComponent();
            db = new CSDL();
            LoadDataToListView();
        }

        private void ToolThemDM_Click(object sender, EventArgs e)
        {
            ThemDanhMuc formThem = new ThemDanhMuc(this);
            formThem.ShowDialog();
        }

        private void ToolXoaDM_Click(object sender, EventArgs e)
        {
            if (lv_DanhMuc.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maDM = Convert.ToInt32(lv_DanhMuc.SelectedItems[0].Tag);
                    string query = "DELETE FROM DanhMucTaiChinh WHERE MaDM = @MaDM;";
                    SqlParameter[] parameters = { new SqlParameter("@MaDM", maDM) };

                    int result = db.ThucThiLenh(query, parameters);

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lv_DanhMuc.Items.Remove(lv_DanhMuc.SelectedItems[0]);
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
            try
            {
                if (lv_DanhMuc == null) return;
                lv_DanhMuc.Items.Clear();

                string query = "SELECT MaDM, TenDM FROM DanhMucTaiChinh WHERE MaND = @MaND";
                SqlParameter[] parameters = { new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung) };

                DataTable dt = db.ThucThiTruyVan(query, parameters);

                int stt = 1; 
                foreach (DataRow row in dt.Rows)
                {
                    var item = new ListViewItem(stt.ToString()); 
                    item.SubItems.Add(row["TenDM"].ToString());

                    item.Tag = row["MaDM"]; 

                    lv_DanhMuc.Items.Add(item);
                    stt++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
