using System;

using System.Windows.Forms;
using MaterialSkin.Controls;
using QuanLyChiTieu.Controls;

namespace QuanLyChiTieu.Forms
{

    public partial class FormChinh : MaterialForm
    {
        private static string currentUser;
        private CSDL db;
        public FormChinh()
        {
            InitializeComponent();
            db = new CSDL();           
            ThemTabThuChi();
            ThemTabDanhMuc();
            ThemTabMucTieu();
            ThemTabBieuDo();
            ThemTabCaiDat();
        }
        public static void SetUser(string tenND)
        {
            currentUser = tenND;

        }      

        private void FormChinh_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }
           
        }

        

        private void ThemTabThuChi()
        {
            UC_ThuChi ucThuChi = new UC_ThuChi();
            ucThuChi.Dock = DockStyle.Fill; 
            tp_Home.Controls.Add(ucThuChi);
        }
        private void ThemTabDanhMuc()
        {
            UC_DanhMuc ucDanhMuc = new UC_DanhMuc();
            ucDanhMuc.Dock = DockStyle.Fill;
            tp_DanhMuc.Controls.Add(ucDanhMuc);
        }
        private void ThemTabBieuDo()
        {
            UC_BieuDo ucBieuDo = new UC_BieuDo();
            ucBieuDo.Dock = DockStyle.Fill;
            tp_ThongKe.Controls.Add(ucBieuDo);
        }
        private void ThemTabMucTieu()
        {
            UC_MucTieu ucMucTieu = new UC_MucTieu();
            ucMucTieu.Dock = DockStyle.Fill;
            tp_MucTieu.Controls.Add(ucMucTieu);
        }

        private void ThemTabCaiDat()
        {
            UC_CaiDat ucCaiDat = new UC_CaiDat();
            ucCaiDat.Dock = DockStyle.Fill;
            panelCaiDat.Controls.Add(ucCaiDat);
        }

    }
}
