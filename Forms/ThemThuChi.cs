using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;
using QuanLyChiTieu.Controls;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Forms
{
    public partial class ThemThuChi : MaterialForm
    {
        private UC_ThuChi parentControl;
        private UC_MucTieu mucTieuControl;           
        private CSDL db;
        public ThemThuChi(UC_ThuChi parent)
        {
            InitializeComponent();
            this.parentControl = parent;
            this.mucTieuControl = parentControl.Parent.Controls["UC_MucTieu"] as UC_MucTieu;
            db = new CSDL();
            if (this.mucTieuControl == null)
            {
                this.mucTieuControl = new UC_MucTieu();
                parentControl.Parent.Controls.Add(this.mucTieuControl);
            }

        }


        private void btn_ThemTC_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO KhoanThuChi (TenKTC, MaDM, SoTienTC, GhiChuTC, NgayGiaoDich, MaND) " +
               "VALUES (@TenKTC, @MaDM, @SoTienTC, @GhiChuTC, @NgayGiaoDich, @MaND)";


                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@TenKTC", SqlDbType.NVarChar) { Value = cb_ThuChi.SelectedItem.ToString() },
                    new SqlParameter("@MaDM", SqlDbType.Int) { Value = cb_DanhMuc.SelectedValue ?? DBNull.Value },
                    new SqlParameter("@SoTienTC", SqlDbType.Decimal) { Value = decimal.Parse(txt_TienTC.Text) },
                    new SqlParameter("@GhiChuTC", SqlDbType.NVarChar) { Value = txt_GhiChu.Text },
                    new SqlParameter("@NgayGiaoDich", SqlDbType.DateTime) { Value = dtp_NgayTC.Value },
                    new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung },
                };

                int result = db.ThucThiLenh(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show($"Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    parentControl.LoadDataToListView();
                    CheckGioiHanMucTieu(CurrentUserSession.MaNguoiDung, dtp_NgayTC.Value, decimal.Parse(txt_TienTC.Text), cb_ThuChi.SelectedItem.ToString());
                    this.Close();
                    int? maMT = null;
                    string loaiMT = cb_ThuChi.SelectedItem.ToString() == "Thu" ? "Tiết kiệm" : "Chi tiêu";
                    string queryMT = "SELECT TOP 1 MaMT FROM MucTieuChiTieu WHERE MaND = @MaND AND NgayBD <= @Ngay AND NgayKT >= @Ngay AND LoaiMT = @LoaiMT";

                    SqlParameter[] paramMT = {
                    new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung),
                    new SqlParameter("@Ngay", dtp_NgayTC.Value),
                    new SqlParameter("@LoaiMT", loaiMT)
                    };

                    DataTable dtMT = db.ThucThiTruyVan(queryMT, paramMT);
                    if (dtMT.Rows.Count > 0)
                    {
                        maMT = Convert.ToInt32(dtMT.Rows[0]["MaMT"]);

                        string updateQuery = "UPDATE KhoanThuChi SET MaMT = @MaMT WHERE MaTC = (SELECT MAX(MaTC) FROM KhoanThuChi WHERE MaND = @MaND)";
                        SqlParameter[] updateParams = {
                        new SqlParameter("@MaMT", maMT),
                        new SqlParameter("@MaND", CurrentUserSession.MaNguoiDung)
                        };
                        db.ThucThiLenh(updateQuery, updateParams);
                    }
                }
                else
                {
                    MessageBox.Show("Thêm không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void LoadDanhMucToComboBox()
        {
            try
            {
                string query = "SELECT MaDM, TenDM FROM DanhMucTaiChinh WHERE MaND = @MaND";;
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


        private void btn_ThoatTC_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ThemThuChi_Load(object sender, EventArgs e)
        {
            LoadDanhMucToComboBox();
            cb_ThuChi.Items.Add("Thu");
            cb_ThuChi.Items.Add("Chi");
            cb_ThuChi.SelectedIndex = 0;
        }
        
        public void CheckGioiHanMucTieu(int maND, DateTime ngayGiaoDich, decimal soTien, string tenKTC)
        {
            try
            {
                string loaiMT = tenKTC == "Thu" ? "Tiết kiệm" : "Chi tiêu";

                string queryMucTieu = "SELECT MaMT, SoTienMT, NgayBD, NgayKT FROM MucTieuChiTieu " +
                                      "WHERE MaND = @MaND AND NgayBD <= @NgayGiaoDich AND NgayKT >= @NgayGiaoDich AND LoaiMT = @LoaiMT";
                SqlParameter[] parametersMucTieu = {
                new SqlParameter("@MaND", maND),
                new SqlParameter("@NgayGiaoDich", ngayGiaoDich),
                new SqlParameter("@LoaiMT", loaiMT)
                };

                DataTable dtMucTieu = db.ThucThiTruyVan(queryMucTieu, parametersMucTieu);
                if (dtMucTieu.Rows.Count == 0)
                {
                    //MessageBox.Show("Không tìm thấy mục tiêu phù hợp với loại giao dịch.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                foreach (DataRow row in dtMucTieu.Rows)
                {
                    int maMT = Convert.ToInt32(row["MaMT"]);
                    decimal mucTieu = Convert.ToDecimal(row["SoTienMT"]);
                    DateTime ngayBD = Convert.ToDateTime(row["NgayBD"]);
                    DateTime ngayKT = Convert.ToDateTime(row["NgayKT"]);

                    string queryChiThu = "SELECT SUM(SoTienTC) FROM KhoanThuChi " +
                                         "WHERE MaND = @MaND AND NgayGiaoDich BETWEEN @NgayBD AND @NgayKT AND TenKTC = @TenKTC";
                    SqlParameter[] parametersChiThu = {
                    new SqlParameter("@MaND", maND),
                    new SqlParameter("@NgayBD", ngayBD),
                    new SqlParameter("@NgayKT", ngayKT),
                    new SqlParameter("@TenKTC", tenKTC)
                    };

                    DataTable dtChiThu = db.ThucThiTruyVan(queryChiThu, parametersChiThu);
                    decimal tongDaGiaoDich = 0;
                    if (dtChiThu.Rows.Count > 0 && dtChiThu.Rows[0][0] != DBNull.Value)
                    {
                        tongDaGiaoDich = Convert.ToDecimal(dtChiThu.Rows[0][0]);
                    }

                    decimal tongSauGiaoDich = tongDaGiaoDich;
                    string trangThaiChiTiet = $"{tongSauGiaoDich:N0} / {mucTieu:N0}";

                    if (tenKTC == "Thu")
                    {
                        if (tongSauGiaoDich < mucTieu)
                        {
                            MessageBox.Show($"Tổng tiết kiệm ({tongSauGiaoDich:N0} VNĐ) chưa đạt mục tiêu ({mucTieu:N0} VNĐ).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CapNhatTrangThaiMucTieu(maMT,(trangThaiChiTiet));
                        }
                        else
                        {
                            MessageBox.Show($"Tổng tiết kiệm ({tongSauGiaoDich:N0} VNĐ) đã đạt mục tiêu ({mucTieu:N0} VNĐ).", "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CapNhatTrangThaiMucTieu(maMT, (trangThaiChiTiet));
                        }
                    }
                    else if (tenKTC == "Chi")
                    {
                        if (tongSauGiaoDich > mucTieu)
                        {
                            MessageBox.Show($"Tổng chi tiêu ({tongSauGiaoDich:N0} VNĐ) đã vượt mục tiêu ({mucTieu:N0} VNĐ).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            CapNhatTrangThaiMucTieu(maMT, (trangThaiChiTiet));
                        }
                        else
                        {
                            MessageBox.Show($"Tổng chi tiêu ({tongSauGiaoDich:N0} VNĐ) vẫn trong mức mục tiêu ({mucTieu:N0} VNĐ).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CapNhatTrangThaiMucTieu(maMT, (trangThaiChiTiet));
                        }
                    }
                    mucTieuControl?.LoadDataToListView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra mục tiêu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiMucTieu(int maMT, string trangThai)
        {
            string updateQuery = "UPDATE MucTieuChiTieu SET TrangThai = @TrangThai WHERE MaMT = @MaMT";
            SqlParameter[] parameters = {
            new SqlParameter("@TrangThai", trangThai),
            new SqlParameter("@MaMT", maMT)
            };
            db.ThucThiLenh(updateQuery, parameters);
        }


    }
}
