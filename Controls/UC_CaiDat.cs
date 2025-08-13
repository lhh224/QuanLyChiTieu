using System;
using System.IO;
using System.Data;
using System.Windows.Forms;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using static QuanLyChiTieu.Forms.FormDangNhap;
using System.Drawing;

namespace QuanLyChiTieu.Controls
{
    public partial class UC_CaiDat : UserControl
    {
        private CSDL db;
        public UC_CaiDat()
        {
            InitializeComponent();
            db = new CSDL();
        }

        private void btn_XuatBC_Click(object sender, EventArgs e)
        {
            try
            {
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                string queryThuChi = "SELECT MaTC, TenKTC, SoTienTC, NgayGiaoDich, GhiChuTC FROM KhoanThuChi";
                string queryMucTieu = "SELECT MaMT, TenMT, LoaiMT, SoTienMT, NgayBD, NgayKT, TrangThai FROM MucTieuChiTieu";

                DataTable dtThuChi = db.ThucThiTruyVan(queryThuChi);
                DataTable dtMucTieu = db.ThucThiTruyVan(queryMucTieu);

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("BaoCaoTongHop");

                    ws.Cells["A1"].Value = "BÁO CÁO KHOẢN THU CHI";
                    ws.Cells["A1:E1"].Merge = true;
                    ws.Cells["A1"].Style.Font.Size = 14;
                    ws.Cells["A1"].Style.Font.Bold = true;

                    ws.Cells["A3"].Value = "Mã Thu Chi";
                    ws.Cells["B3"].Value = "Tên Khoản Thu Chi";
                    ws.Cells["C3"].Value = "Số Tiền";
                    ws.Cells["D3"].Value = "Ngày Giao Dịch";
                    ws.Cells["E3"].Value = "Ghi Chú";

                    ws.Cells["A3:E3"].Style.Font.Bold = true;
                    ws.Cells["A3:E3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["A3:E3"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);

                    int row = 4;
                    foreach (DataRow dr in dtThuChi.Rows)
                    {
                        ws.Cells[row, 1].Value = dr["MaTC"].ToString();
                        ws.Cells[row, 2].Value = dr["TenKTC"].ToString();
                        ws.Cells[row, 3].Value = Convert.ToDecimal(dr["SoTienTC"]);
                        ws.Cells[row, 4].Value = Convert.ToDateTime(dr["NgayGiaoDich"]).ToString("dd/MM/yyyy");
                        ws.Cells[row, 5].Value = dr["GhiChuTC"].ToString();
                        row++;
                    }

                    int startRowMT = row + 2; 
                    ws.Cells[$"A{startRowMT}"].Value = "BÁO CÁO MỤC TIÊU CHI TIÊU";
                    ws.Cells[$"A{startRowMT}:G{startRowMT}"].Merge = true;
                    ws.Cells[$"A{startRowMT}"].Style.Font.Size = 14;
                    ws.Cells[$"A{startRowMT}"].Style.Font.Bold = true;

                    int headerRowMT = startRowMT + 2;

                    ws.Cells[$"A{headerRowMT}"].Value = "Mã MT";
                    ws.Cells[$"B{headerRowMT}"].Value = "Tên Mục Tiêu";
                    ws.Cells[$"C{headerRowMT}"].Value = "Loại";
                    ws.Cells[$"D{headerRowMT}"].Value = "Số Tiền";
                    ws.Cells[$"E{headerRowMT}"].Value = "Ngày Bắt Đầu";
                    ws.Cells[$"F{headerRowMT}"].Value = "Ngày Kết Thúc";
                    ws.Cells[$"G{headerRowMT}"].Value = "Trạng Thái";

                    ws.Cells[$"A{headerRowMT}:G{headerRowMT}"].Style.Font.Bold = true;
                    ws.Cells[$"A{headerRowMT}:G{headerRowMT}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"A{headerRowMT}:G{headerRowMT}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);

                    int rowMT = headerRowMT + 1;
                    foreach (DataRow dr in dtMucTieu.Rows)
                    {
                        ws.Cells[rowMT, 1].Value = dr["MaMT"].ToString();
                        ws.Cells[rowMT, 2].Value = dr["TenMT"].ToString();
                        ws.Cells[rowMT, 3].Value = dr["LoaiMT"].ToString();
                        ws.Cells[rowMT, 4].Value = Convert.ToDecimal(dr["SoTienMT"]);
                        ws.Cells[rowMT, 5].Value = Convert.ToDateTime(dr["NgayBD"]).ToString("dd/MM/yyyy");
                        ws.Cells[rowMT, 6].Value = Convert.ToDateTime(dr["NgayKT"]).ToString("dd/MM/yyyy");
                        ws.Cells[rowMT, 7].Value = dr["TrangThai"].ToString();
                        rowMT++;
                    }

                    ws.Cells.AutoFitColumns();

                    SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "BaoCaoTongHop.xlsx" };
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                        MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            Application.Exit();           
        }

        private void UC_CaiDat_Load(object sender, EventArgs e)
        {          
            lb_TenND.Text = CurrentUserSession.TenDangNhap;

        }
    }
}
