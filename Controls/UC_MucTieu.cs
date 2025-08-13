using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyChiTieu.Forms;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Controls
{
    public partial class UC_MucTieu : UserControl
    {
        private readonly CSDL db;

        public UC_MucTieu()
        {
            InitializeComponent();
            db = new CSDL();
            LoadDataToListView();
        }

        private void ToolThemMT_Click(object sender, EventArgs e)
        {
            ThemMucTieu formThemMucTieu = new ThemMucTieu(this);
            formThemMucTieu.ShowDialog();
            LoadDataToListView();
        }

        private void ToolSuaMT_Click(object sender, EventArgs e)
        {
            if (lv_MucTieu.SelectedItems.Count > 0)
            {
                int maMT = Convert.ToInt32(lv_MucTieu.SelectedItems[0].Tag);
                SuaMucTieu suaForm = new SuaMucTieu(maMT);
                suaForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục tiêu để chỉnh sửa!", "Thông báo");
            }
            LoadDataToListView();
        }

        private void ToolXoaMT_Click(object sender, EventArgs e)
        {
            if (lv_MucTieu.SelectedItems.Count > 0)
            {
                if (lv_MucTieu.SelectedItems[0].Tag != null && int.TryParse(lv_MucTieu.SelectedItems[0].Tag.ToString(), out int maMT))
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa mục tiêu này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            string query = "DELETE FROM MucTieuChiTieu WHERE MaMT = @MaMT";
                            SqlParameter[] parameters = { new SqlParameter("@MaMT", maMT) };

                            int rowsAffected = db.ThucThiLenh(query, parameters); 
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa mục tiêu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadDataToListView(); 
                            }
                            else
                            {
                                MessageBox.Show("Xóa mục tiêu không thành công. Có thể mục tiêu không còn tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show($"Lỗi SQL khi xóa mục tiêu: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Lỗi không xác định khi xóa mục tiêu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể lấy Mã Mục Tiêu từ dòng đã chọn để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục tiêu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void LoadDataToListView()
        {
            try
            {
                if (lv_MucTieu == null)
                {
                    Console.WriteLine("Lỗi: ListView lv_MucTieu chưa được khởi tạo!");
                    return;
                }
                lv_MucTieu.Items.Clear();

                string query = "SELECT MaMT, TenMT, LoaiMT, SoTienMT, NgayBD, NgayKT, TrangThai FROM MucTieuChiTieu WHERE MaND = @MaND";
                SqlParameter[] parameters = { new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung) };
                DataTable dt = db.ThucThiTruyVan(query, parameters); int stt = 1;
                foreach (DataRow row in dt.Rows)
                {
                    var item = new ListViewItem(stt.ToString());
                    item.SubItems.Add(row["TenMT"].ToString());
                    item.SubItems.Add(row["LoaiMT"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(row["SoTienMT"]).ToString("N0") + " VND"); 
                    item.SubItems.Add(Convert.ToDateTime(row["NgayBD"]).ToString("dd/MM/yyyy")); 
                    item.SubItems.Add(Convert.ToDateTime(row["NgayKT"]).ToString("dd/MM/yyyy"));
                    item.SubItems.Add(row["TrangThai"].ToString() + " VND");
                    item.Tag = row["MaMT"]; 

                    lv_MucTieu.Items.Add(item);
                    stt++;

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi SQL khi tải danh sách mục tiêu: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định khi tải danh sách mục tiêu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToolLamMoi_Click(object sender, EventArgs e)
        {
            LoadDataToListView();
        }

        private void UC_MucTieu_Load(object sender, EventArgs e)
        {

        }
    }
}
