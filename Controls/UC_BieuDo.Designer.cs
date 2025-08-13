namespace QuanLyChiTieu.Controls
{
    partial class UC_BieuDo
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cl_Thu = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_Chi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_TongThuChi = new MaterialSkin.Controls.MaterialListView();
            this.pc_BieuDo = new LiveCharts.WinForms.PieChart();
            this.dtp_DenNgay = new System.Windows.Forms.DateTimePicker();
            this.txt_Ngay = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_TuNgay = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cms_LamMoi = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolLamMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.cb_DanhMucTK = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cms_LamMoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // cl_Thu
            // 
            this.cl_Thu.Text = "Tổng Thu";
            this.cl_Thu.Width = 150;
            // 
            // cl_Chi
            // 
            this.cl_Chi.Text = "Tổng Chi";
            this.cl_Chi.Width = 150;
            // 
            // lv_TongThuChi
            // 
            this.lv_TongThuChi.AutoSizeTable = false;
            this.lv_TongThuChi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lv_TongThuChi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lv_TongThuChi.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cl_Thu,
            this.cl_Chi});
            this.lv_TongThuChi.Depth = 0;
            this.lv_TongThuChi.FullRowSelect = true;
            this.lv_TongThuChi.HideSelection = false;
            this.lv_TongThuChi.Location = new System.Drawing.Point(459, 86);
            this.lv_TongThuChi.MinimumSize = new System.Drawing.Size(200, 100);
            this.lv_TongThuChi.MouseLocation = new System.Drawing.Point(-1, -1);
            this.lv_TongThuChi.MouseState = MaterialSkin.MouseState.OUT;
            this.lv_TongThuChi.Name = "lv_TongThuChi";
            this.lv_TongThuChi.OwnerDraw = true;
            this.lv_TongThuChi.Size = new System.Drawing.Size(361, 184);
            this.lv_TongThuChi.TabIndex = 2;
            this.lv_TongThuChi.UseCompatibleStateImageBehavior = false;
            this.lv_TongThuChi.View = System.Windows.Forms.View.Details;
            // 
            // pc_BieuDo
            // 
            this.pc_BieuDo.BackColor = System.Drawing.SystemColors.Window;
            this.pc_BieuDo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pc_BieuDo.Location = new System.Drawing.Point(62, 86);
            this.pc_BieuDo.Name = "pc_BieuDo";
            this.pc_BieuDo.Size = new System.Drawing.Size(362, 315);
            this.pc_BieuDo.TabIndex = 0;
            // 
            // dtp_DenNgay
            // 
            this.dtp_DenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_DenNgay.Location = new System.Drawing.Point(317, 37);
            this.dtp_DenNgay.Name = "dtp_DenNgay";
            this.dtp_DenNgay.Size = new System.Drawing.Size(154, 30);
            this.dtp_DenNgay.TabIndex = 3;
            this.dtp_DenNgay.ValueChanged += new System.EventHandler(this.dtp_DenNgay_ValueChanged);
            // 
            // txt_Ngay
            // 
            this.txt_Ngay.AutoSize = true;
            this.txt_Ngay.Location = new System.Drawing.Point(57, 37);
            this.txt_Ngay.Name = "txt_Ngay";
            this.txt_Ngay.Size = new System.Drawing.Size(36, 25);
            this.txt_Ngay.TabIndex = 4;
            this.txt_Ngay.Text = "Từ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(263, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Đến";
            // 
            // dtp_TuNgay
            // 
            this.dtp_TuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_TuNgay.Location = new System.Drawing.Point(99, 37);
            this.dtp_TuNgay.Name = "dtp_TuNgay";
            this.dtp_TuNgay.Size = new System.Drawing.Size(154, 30);
            this.dtp_TuNgay.TabIndex = 6;
            this.dtp_TuNgay.ValueChanged += new System.EventHandler(this.dtp_TuNgay_ValueChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Location = new System.Drawing.Point(459, 313);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(17, 16);
            this.button1.TabIndex = 7;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Location = new System.Drawing.Point(459, 338);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(17, 16);
            this.button2.TabIndex = 8;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(482, 313);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Tiền Thu";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(482, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Tiền Chi";
            // 
            // cms_LamMoi
            // 
            this.cms_LamMoi.BackColor = System.Drawing.SystemColors.Window;
            this.cms_LamMoi.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cms_LamMoi.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolLamMoi});
            this.cms_LamMoi.Name = "cms_LamMoi";
            this.cms_LamMoi.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.cms_LamMoi.Size = new System.Drawing.Size(137, 28);
            // 
            // ToolLamMoi
            // 
            this.ToolLamMoi.Name = "ToolLamMoi";
            this.ToolLamMoi.Size = new System.Drawing.Size(136, 24);
            this.ToolLamMoi.Text = "Làm Mới";
            this.ToolLamMoi.Click += new System.EventHandler(this.ToolLamMoi_Click);
            // 
            // cb_DanhMucTK
            // 
            this.cb_DanhMucTK.FormattingEnabled = true;
            this.cb_DanhMucTK.Location = new System.Drawing.Point(648, 37);
            this.cb_DanhMucTK.Name = "cb_DanhMucTK";
            this.cb_DanhMucTK.Size = new System.Drawing.Size(121, 33);
            this.cb_DanhMucTK.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(540, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 25);
            this.label4.TabIndex = 12;
            this.label4.Text = "Danh Mục";
            // 
            // UC_BieuDo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ContextMenuStrip = this.cms_LamMoi;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cb_DanhMucTK);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dtp_TuNgay);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Ngay);
            this.Controls.Add(this.dtp_DenNgay);
            this.Controls.Add(this.lv_TongThuChi);
            this.Controls.Add(this.pc_BieuDo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "UC_BieuDo";
            this.Size = new System.Drawing.Size(941, 427);
            this.Load += new System.EventHandler(this.UC_BieuDo_Load);
            this.cms_LamMoi.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ColumnHeader cl_Thu;
        private System.Windows.Forms.ColumnHeader cl_Chi;
        private MaterialSkin.Controls.MaterialListView lv_TongThuChi;
        private LiveCharts.WinForms.PieChart pc_BieuDo;
        private System.Windows.Forms.DateTimePicker dtp_DenNgay;
        private System.Windows.Forms.Label txt_Ngay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_TuNgay;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ContextMenuStrip cms_LamMoi;
        private System.Windows.Forms.ToolStripMenuItem ToolLamMoi;
        private System.Windows.Forms.ComboBox cb_DanhMucTK;
        private System.Windows.Forms.Label label4;
    }
}
