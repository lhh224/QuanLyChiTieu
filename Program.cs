using System;
using System.Windows.Forms;
using QuanLyChiTieu.Forms;

namespace QuanLyChiTieu
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FormDangNhap loginForm = new FormDangNhap();
            if (loginForm.ShowDialog() == DialogResult.OK)

            {
                CSDL csdl = new CSDL();
                if (csdl.KiemTraKetNoi())
                {
                    Application.Run(new FormChinh());
                }
                else
                {
                    MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu. Vui lòng kiểm tra lại!");
                }

            }

        }
    }

}
