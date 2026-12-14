using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            // 1. Cấu hình tổng thể Form Đăng Nhập
            this.Text = "Đăng Nhập Hệ Thống - Quán Gà Rán";
            this.Size = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // Ẩn các Label thô cũ nếu có trên Design
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label) ctrl.Visible = false;
            }

            // 2. Thanh Header thương hiệu phía trên cùng (Đỏ Gà Rán đồng bộ)
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(211, 47, 47)
            };
            Label lblTitle = new Label
            {
                Text = "🍗 HỆ THỐNG QUẢN LÝ GÀ RÁN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(58, 18)
            };
            Label lblSubTitle = new Label
            {
                Text = "Đăng nhập để mở quầy thu ngân POS",
                ForeColor = Color.FromArgb(255, 220, 220),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(112, 50)
            };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubTitle);
            this.Controls.Add(pnlHeader);

            // 3. Khung Card trắng chứa form đăng nhập ở giữa
            Panel pnlLoginCard = new Panel
            {
                Location = new Point(35, 108),
                Size = new Size(375, 245),
                BackColor = Color.White
            };

            Label lblUser = new Label
            {
                Text = "Tên đăng nhập:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(28, 22),
                AutoSize = true
            };

            txtTenDangNhap.Parent = pnlLoginCard;
            txtTenDangNhap.Location = new Point(28, 46);
            txtTenDangNhap.Size = new Size(318, 32);
            txtTenDangNhap.Font = new Font("Segoe UI", 11F);
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;

            Label lblPass = new Label
            {
                Text = "Mật khẩu:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(28, 92),
                AutoSize = true
            };

            txtMatKhau.Parent = pnlLoginCard;
            txtMatKhau.Location = new Point(28, 116);
            txtMatKhau.Size = new Size(318, 32);
            txtMatKhau.Font = new Font("Segoe UI", 11F);
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.UseSystemPasswordChar = true;

            // 4. Nút Đăng nhập & Thoát phẳng hiện đại
            btnDangNhap.Parent = pnlLoginCard;
            btnDangNhap.Text = "ĐĂNG NHẬP";
            btnDangNhap.Location = new Point(28, 172);
            btnDangNhap.Size = new Size(195, 42);
            btnDangNhap.BackColor = Color.FromArgb(211, 47, 47);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.Cursor = Cursors.Hand;

            btnThoat.Parent = pnlLoginCard;
            btnThoat.Text = "THOÁT";
            btnThoat.Location = new Point(235, 172);
            btnThoat.Size = new Size(111, 42);
            btnThoat.BackColor = Color.FromArgb(224, 224, 224);
            btnThoat.ForeColor = Color.FromArgb(60, 60, 60);
            btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.Cursor = Cursors.Hand;

            pnlLoginCard.Controls.Add(lblUser);
            pnlLoginCard.Controls.Add(lblPass);
            this.Controls.Add(pnlLoginCard);

            // Cho phép nhấn phím Enter để đăng nhập nhanh
            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnThoat;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TaiKhoanBLL.Instance.DangNhap(tenDN, matKhau))
            {
                frmBanHang f = new frmBanHang();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}