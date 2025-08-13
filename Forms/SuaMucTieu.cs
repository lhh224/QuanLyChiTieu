using System;

using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MaterialSkin.Controls;
using static QuanLyChiTieu.Forms.FormDangNhap;

namespace QuanLyChiTieu.Forms
{
    public partial class SuaMucTieu : MaterialForm
    {
        private int MaMT;
        private CSDL db;
        public SuaMucTieu(int maMT)
        {
            InitializeComponent();
            this.MaMT = maMT;
            db = new CSDL();
        }

        private void SuaMucTieu_Load(object sender, EventArgs e)
        {
            cb_LoaiMT.Items.Clear();
            cb_LoaiMT.Items.AddRange(new string[] { "Chi Tiêu", "Tiết Kiệm" });
            cb_LoaiMT.DropDownStyle = ComboBoxStyle.DropDownList;            
            LoadData();
        }

        private void btn_SuaMT_Click(object sender, EventArgs e)
        {
            if (CapNhatMucTieu()) 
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

        private void btn_ThoatMT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool CapNhatMucTieu()
        {
            try
            {
                string query = @"
                    UPDATE MucTieuChiTieu
                    SET TenMT = @TenMT, LoaiMT = @LoaiMT, SoTienMT = @SoTienMT, NgayBD = @NgayBD, NgayKT = @NgayKT, TrangThai = @TrangThai
                    WHERE MaMT = @MaMT";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaMT", SqlDbType.Int) { Value = this.MaMT },
                    new SqlParameter("@TenMT", SqlDbType.NVarChar) { Value = txt_TenMT.Text },
                    new SqlParameter("@LoaiMT", SqlDbType.NVarChar) { Value = cb_LoaiMT.SelectedItem.ToString() },
                    new SqlParameter("@SoTienMT", SqlDbType.Decimal) { Value = Convert.ToDecimal(txt_TienMT.Text) },
                    new SqlParameter("@NgayBD", SqlDbType.DateTime) { Value = dtp_NgayBD.Value },
                    new SqlParameter("@NgayKT", SqlDbType.DateTime) { Value = dtp_NgayKT.Value },
                    new SqlParameter("@TrangThai", SqlDbType.NVarChar) { Value = lb_TrangThai.Text}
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

        private void LoadData()
        {
            try
            {
                string query = "SELECT TenMT, LoaiMT, SoTienMT, NgayBD, NgayKT, TrangThai FROM MucTieuChiTieu WHERE MaMT = @MaMT";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaMT", SqlDbType.Int) { Value = MaMT }
                };
                DataTable dt = db.ThucThiTruyVan(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txt_TenMT.Text = row["TenMT"].ToString();
                    cb_LoaiMT.SelectedItem = row["LoaiMT"].ToString();
                    txt_TienMT.Text = Convert.ToDecimal(row["SoTienMT"]).ToString("N0"); 
                    dtp_NgayBD.Value = row["NgayBD"] != DBNull.Value ? Convert.ToDateTime(row["NgayBD"]) : DateTime.Now;
                    dtp_NgayKT.Value = row["NgayKT"] != DBNull.Value ? Convert.ToDateTime(row["NgayKT"]) : DateTime.Now;
                    decimal soTienMT = Convert.ToDecimal(row["SoTienMT"]);
                    string loaiMT = row["LoaiMT"].ToString();
                    DateTime ngayBD = Convert.ToDateTime(row["NgayBD"]);
                    DateTime ngayKT = Convert.ToDateTime(row["NgayKT"]);
                    var (tongThu, tongChi) = LayTongThuHoacChi(ngayBD, ngayKT);
                    decimal tong = loaiMT == "Chi Tiêu" ? tongChi : tongThu;

                    lb_TrangThai.Text = $"{(tong < 0 ? 0 : tong):N0} / {soTienMT:N0}";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho MaMT = " + MaMT);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu mục tiêu: " + ex.Message);
            }
        }

        private (decimal tongThu, decimal tongChi) LayTongThuHoacChi(DateTime ngayBD, DateTime ngayKT)
        {
            string query = @"
            SELECT 
            SUM(CASE WHEN TenKTC = 'Thu' THEN SoTienTC ELSE 0 END) AS TongThu,
            SUM(CASE WHEN TenKTC = 'Chi' THEN SoTienTC ELSE 0 END) AS TongChi
            FROM KhoanThuChi
            WHERE MaND = @MaND AND NgayGiaoDich BETWEEN @NgayBD AND @NgayKT";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung },
            new SqlParameter("@NgayBD", SqlDbType.DateTime) { Value = ngayBD },
            new SqlParameter("@NgayKT", SqlDbType.DateTime) { Value = ngayKT }
            };

            DataTable dt = db.ThucThiTruyVan(query, parameters);
            if (dt.Rows.Count > 0)
            {
                decimal tongThu = dt.Rows[0]["TongThu"] != DBNull.Value ? Convert.ToDecimal(dt.Rows[0]["TongThu"]) : 0;
                decimal tongChi = dt.Rows[0]["TongChi"] != DBNull.Value ? Convert.ToDecimal(dt.Rows[0]["TongChi"]) : 0;
                return (tongThu, tongChi);
            }

            return (0, 0);
        }

    }
}
