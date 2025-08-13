using System;
using System.Data.SqlClient;
using LiveCharts.Wpf;
using System.Windows.Forms;
using LiveCharts;
using System.Windows.Media;
using System.Data;
using System.Linq;
using static QuanLyChiTieu.Forms.FormDangNhap;




namespace QuanLyChiTieu.Controls
{
    public partial class UC_BieuDo : UserControl
    {
        private CSDL db;
        public UC_BieuDo()
        {
            InitializeComponent();
            db = new CSDL();
            this.Load += UC_BieuDo_Load;
            dtp_TuNgay.ValueChanged += dtp_TuNgay_ValueChanged;
            dtp_DenNgay.ValueChanged += dtp_DenNgay_ValueChanged;            
        }

        private void UC_BieuDo_Load(object sender, EventArgs e)
        {
            LoadChiTietThuChi(dtp_TuNgay.Value, dtp_DenNgay.Value);
            LoadDanhMucToComboBox();
        }
        private void dtp_TuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadChiTietThuChi(dtp_TuNgay.Value, dtp_DenNgay.Value);
        }

        private void dtp_DenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadChiTietThuChi(dtp_TuNgay.Value, dtp_DenNgay.Value);

        }
        private void ToolLamMoi_Click(object sender, EventArgs e)
        {
            LoadChiTietThuChi(dtp_TuNgay.Value, dtp_DenNgay.Value);
            LoadDanhMucToComboBox();
        }


        private void LoadChiTietThuChi(DateTime tuNgay, DateTime denNgay)
        {
            if (pc_BieuDo == null || lv_TongThuChi == null)
            {
                Console.WriteLine("Đối tượng chưa được khởi tạo!");
                return;
            }

            Console.WriteLine($"Khoảng thời gian: {tuNgay.ToShortDateString()} - {denNgay.ToShortDateString()}");
            string query = @"
                SELECT dm.TenDM, tc.SoTienTC, tc.TenKTC
                FROM KhoanThuChi tc
                JOIN DanhMucTaiChinh dm ON tc.MaDM = dm.MaDM
                WHERE CONVERT(DATE, tc.NgayGiaoDich) BETWEEN @TuNgay AND @DenNgay
                AND tc.MaND = @MaND";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay.Date },
                new SqlParameter("@MaND", SqlDbType.Int) { Value = CurrentUserSession.MaNguoiDung }
            };

            if (cb_DanhMucTK.SelectedValue != null && cb_DanhMucTK.SelectedValue != DBNull.Value)
            {
                query += " AND tc.MaDM = @MaDM";
                var parameterList = parameters.ToList();
                parameterList.Add(new SqlParameter("@MaDM", cb_DanhMucTK.SelectedValue));
                parameters = parameterList.ToArray();
            }


            DataTable dt = db.ThucThiTruyVan(query, parameters.ToArray());

            if (dt != null && dt.Rows.Count > 0)
            {
                pc_BieuDo.Series.Clear();
                lv_TongThuChi.Items.Clear();

                var series = new SeriesCollection();
                float tongThu = 0, tongChi = 0;

                foreach (DataRow row in dt.Rows)
                {
                    string tenDM = row["TenDM"].ToString();
                    string tenKTC = row["TenKTC"].ToString();
                    float soTien = Convert.ToSingle(row["SoTienTC"]);
                    bool loai = tenKTC.Contains("Thu");
                    if (loai)
                        tongThu += soTien;
                    else
                        tongChi += soTien;

                    System.Windows.Media.Brush color = loai ?
                        new SolidColorBrush(Colors.Blue) :
                        new SolidColorBrush(Colors.Red);

                    series.Add(new PieSeries
                    {
                        Title = tenKTC,
                        Values = new ChartValues<float> { soTien },
                        Fill = color,
                        DataLabels = true,
                        LabelPoint = chartPoint => $"{tenDM}\n{chartPoint.Y:N0} VNĐ"
                    });
                }

                pc_BieuDo.Series = null;
                pc_BieuDo.Series = series;

                ListViewItem item = new ListViewItem(new string[]
                {
                    tongThu.ToString("N0") + " VNĐ",
                    tongChi.ToString("N0") + " VNĐ"
                });

                lv_TongThuChi.Items.Add(item);

                Console.WriteLine($"Tổng Thu: {tongThu}, Tổng Chi: {tongChi}");
            }
            else
            {
                pc_BieuDo.Series.Clear();
                lv_TongThuChi.Items.Clear();
                Console.WriteLine("Không có dữ liệu trong khoảng thời gian đã chọn.");
            }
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
                    DataRow newRow = dt.NewRow();
                    newRow["MaDM"] = DBNull.Value; 
                    newRow["TenDM"] = "Tất cả";   
                    dt.Rows.InsertAt(newRow, 0);

                    cb_DanhMucTK.DataSource = dt;
                    cb_DanhMucTK.DisplayMember = "TenDM";
                    cb_DanhMucTK.ValueMember = "MaDM";
                }
                //else
                //{
                //    MessageBox.Show("Không thể tải danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
            }
        }

    }
}
  

