using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmBanHang : Form
    {
        private Label lblTenBanDangChon;
        private FlowLayoutPanel flpBanAn;
        private ComboBox cboMonAn;
        private ListView lsvHoaDon;
        private TextBox txtTongTien;
        private NumericUpDown posSoLuong;
        private Button posBtnThem;
        private Button posBtnXoaMon;
        private Button posBtnThanhToan;
        private Button banDangChon = null;
        private double tongTien = 0;

        public frmBanHang()
        {
            SetupModernUI();
            LoadBanAn();
            LoadMonAn();
        }

        private void SetupModernUI()
        {
            this.Text = "POS Bán Hàng - Quản Lý Quán Gà Rán";
            this.Size = new Size(1080, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F);

            // 1. Header màu đỏ thương hiệu
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(211, 47, 47) };
            Label lblBrand = new Label
            {
                Text = "🍗  HỆ THỐNG BÁN HÀNG GÀ RÁN - QUẦY THU NGÂN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            };
            pnlHeader.Controls.Add(lblBrand);

            // Nút mở Form Thống Kê Doanh Thu gắn trên Header
            Button btnMoThongKe = new Button
            {
                Text = "📊 DOANH THU",
                Size = new Size(155, 36),
                Location = new Point(885, 12),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(211, 47, 47),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMoThongKe.FlatAppearance.BorderSize = 0;
            btnMoThongKe.Click += (s, ev) => { new frmDoanhThu().ShowDialog(); };
            pnlHeader.Controls.Add(btnMoThongKe);

            this.Controls.Add(pnlHeader);

            // 2. Card bên trái: Sơ đồ bàn ăn
            Panel pnlLeft = new Panel { Location = new Point(20, 80), Size = new Size(360, 540), BackColor = Color.White };
            lblTenBanDangChon = new Label
            {
                Text = "SƠ ĐỒ BÀN  (CHƯA CHỌN)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlLeft.Controls.Add(lblTenBanDangChon);

            flpBanAn = new FlowLayoutPanel
            {
                Location = new Point(15, 50),
                Size = new Size(330, 470),
                AutoScroll = true,
                BackColor = Color.White
            };
            pnlLeft.Controls.Add(flpBanAn);
            this.Controls.Add(pnlLeft);

            // 3. Card trên bên phải: Chọn món ăn
            Panel pnlTopRight = new Panel { Location = new Point(400, 80), Size = new Size(640, 110), BackColor = Color.White };
            Label lblChonMon = new Label { Text = "Chọn món ăn / Combo:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(20, 18), AutoSize = true };
            cboMonAn = new ComboBox { Location = new Point(20, 45), Size = new Size(280, 32), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };

            Label lblSL = new Label { Text = "Số lượng:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(320, 18), AutoSize = true };
            posSoLuong = new NumericUpDown { Location = new Point(320, 45), Size = new Size(80, 32), Minimum = 1, Maximum = 50, Value = 1, TextAlign = HorizontalAlignment.Center };

            posBtnThem = new Button
            {
                Text = "+ THÊM MÓN",
                Location = new Point(420, 40),
                Size = new Size(195, 40),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            posBtnThem.FlatAppearance.BorderSize = 0;
            posBtnThem.Click += PosBtnThem_Click;

            pnlTopRight.Controls.AddRange(new Control[] { lblChonMon, cboMonAn, lblSL, posSoLuong, posBtnThem });
            this.Controls.Add(pnlTopRight);

            // 4. Card giữa bên phải: Chi tiết hóa đơn & Nút Xóa món nhầm
            Panel pnlMidRight = new Panel { Location = new Point(400, 205), Size = new Size(640, 325), BackColor = Color.White };
            Label lblChiTiet = new Label { Text = "CHI TIẾT HÓA ĐƠN", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 71, 79), Location = new Point(20, 15), AutoSize = true };

            posBtnXoaMon = new Button
            {
                Text = "🗑️ XÓA MÓN CHỌN",
                Location = new Point(460, 10),
                Size = new Size(155, 30),
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            posBtnXoaMon.FlatAppearance.BorderSize = 0;
            posBtnXoaMon.Click += PosBtnXoaMon_Click;

            lsvHoaDon = new ListView
            {
                Location = new Point(20, 48),
                Size = new Size(595, 257),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 10F)
            };
            lsvHoaDon.Columns.Add("Tên Món", 240);
            lsvHoaDon.Columns.Add("Số Lượng", 95);
            lsvHoaDon.Columns.Add("Đơn Giá", 120);
            lsvHoaDon.Columns.Add("Thành Tiền", 135);
            lsvHoaDon.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Delete) PosBtnXoaMon_Click(s, ev); };

            pnlMidRight.Controls.Add(lblChiTiet);
            pnlMidRight.Controls.Add(posBtnXoaMon);
            pnlMidRight.Controls.Add(lsvHoaDon);
            this.Controls.Add(pnlMidRight);

            // 5. Card đáy bên phải: Tổng tiền & Thanh toán
            Panel pnlBottomRight = new Panel { Location = new Point(400, 545), Size = new Size(640, 75), BackColor = Color.White };
            Label lblTong = new Label { Text = "TỔNG CỘNG:", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 26), AutoSize = true };
            txtTongTien = new TextBox
            {
                Location = new Point(155, 20),
                Size = new Size(235, 36),
                ReadOnly = true,
                Text = "0 VNĐ",
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(211, 47, 47),
                BackColor = Color.White
            };

            posBtnThanhToan = new Button
            {
                Text = "THANH TOÁN",
                Location = new Point(415, 16),
                Size = new Size(200, 44),
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            posBtnThanhToan.FlatAppearance.BorderSize = 0;
            posBtnThanhToan.Click += PosBtnThanhToan_Click;

            pnlBottomRight.Controls.AddRange(new Control[] { lblTong, txtTongTien, posBtnThanhToan });
            this.Controls.Add(pnlBottomRight);
        }

        private void LoadBanAn()
        {
            flpBanAn.Controls.Clear();
            List<BanAnDTO> danhSachBan = BanAnBLL.Instance.LayDanhSachBan();
            foreach (BanAnDTO ban in danhSachBan)
            {
                Button btn = new Button
                {
                    Width = 98,
                    Height = 98,
                    Text = ban.TenBan + "\n(" + ban.TrangThai + ")",
                    Tag = ban,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = ban.TrangThai == "Trống" ? Color.FromArgb(0, 150, 136) : Color.FromArgb(211, 47, 47),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(6),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += BtnBan_Click;
                flpBanAn.Controls.Add(btn);
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            banDangChon = sender as Button;
            BanAnDTO ban = banDangChon.Tag as BanAnDTO;
            lblTenBanDangChon.Text = "SƠ ĐỒ BÀN  (" + ban.TenBan.ToUpper() + ")";
            this.Text = "POS Bán Hàng - Đang phục vụ: " + ban.TenBan;
        }

        private void LoadMonAn()
        {
            cboMonAn.DataSource = MonAnBLL.Instance.LayDanhSachMonAn();
            cboMonAn.DisplayMember = "TenMon";
            cboMonAn.ValueMember = "MaMon";
        }

        private void CapNhatTongTien()
        {
            tongTien = 0;
            foreach (ListViewItem item in lsvHoaDon.Items)
            {
                double tt = double.Parse(item.SubItems[3].Text.Replace(",", "").Replace(".", ""));
                tongTien += tt;
            }
            txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";

            if (banDangChon != null)
            {
                BanAnDTO ban = banDangChon.Tag as BanAnDTO;
                if (lsvHoaDon.Items.Count == 0)
                {
                    banDangChon.BackColor = Color.FromArgb(0, 150, 136);
                    banDangChon.Text = ban.TenBan + "\n(Trống)";
                }
                else
                {
                    banDangChon.BackColor = Color.FromArgb(211, 47, 47);
                    banDangChon.Text = ban.TenBan + "\n(Có khách)";
                }
            }
        }

        private void PosBtnThem_Click(object sender, EventArgs e)
        {
            if (banDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn một bàn trước khi gọi món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MonAnDTO mon = cboMonAn.SelectedItem as MonAnDTO;
            if (mon == null) return;

            int soLuongThem = (int)posSoLuong.Value;

            // Cộng dồn nếu món đã có sẵn trong hóa đơn
            foreach (ListViewItem item in lsvHoaDon.Items)
            {
                if (item.Text == mon.TenMon)
                {
                    int slCu = int.Parse(item.SubItems[1].Text);
                    int slMoi = slCu + soLuongThem;
                    item.SubItems[1].Text = slMoi.ToString();
                    item.SubItems[3].Text = (mon.DonGia * slMoi).ToString("N0");
                    CapNhatTongTien();
                    posSoLuong.Value = 1;
                    return;
                }
            }

            // Nếu là món mới chưa có trong danh sách
            double thanhTien = mon.DonGia * soLuongThem;
            ListViewItem newItem = new ListViewItem(mon.TenMon);
            newItem.SubItems.Add(soLuongThem.ToString());
            newItem.SubItems.Add(mon.DonGia.ToString("N0"));
            newItem.SubItems.Add(thanhTien.ToString("N0"));
            lsvHoaDon.Items.Add(newItem);

            CapNhatTongTien();
            posSoLuong.Value = 1;
        }

        private void PosBtnXoaMon_Click(object sender, EventArgs e)
        {
            if (lsvHoaDon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy nhấp chọn dòng món cần xóa trong bảng Chi tiết hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListViewItem itemChon = lsvHoaDon.SelectedItems[0];
            string tenMon = itemChon.Text;
            int slHienTai = int.Parse(itemChon.SubItems[1].Text);
            double donGia = double.Parse(itemChon.SubItems[2].Text.Replace(",", "").Replace(".", ""));

            // Nếu số lượng > 1, hỏi giảm bớt 1 phần hay xóa cả dòng
            if (slHienTai > 1)
            {
                DialogResult chon = MessageBox.Show(
                    $"Món '{tenMon}' đang có {slHienTai} phần.\n- Bấm [Yes] để giảm bớt 1 phần.\n- Bấm [No] để xóa toàn bộ món này.",
                    "Xóa / Giảm món",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (chon == DialogResult.Yes)
                {
                    int slMoi = slHienTai - 1;
                    itemChon.SubItems[1].Text = slMoi.ToString();
                    itemChon.SubItems[3].Text = (donGia * slMoi).ToString("N0");
                    CapNhatTongTien();
                }
                else if (chon == DialogResult.No)
                {
                    lsvHoaDon.Items.Remove(itemChon);
                    CapNhatTongTien();
                }
            }
            else
            {
                if (MessageBox.Show($"Xác nhận xóa món '{tenMon}' khỏi hóa đơn?", "Xóa món", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    lsvHoaDon.Items.Remove(itemChon);
                    CapNhatTongTien();
                }
            }
        }

        private void PosBtnThanhToan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || lsvHoaDon.Items.Count == 0) return;

            BanAnDTO ban = banDangChon.Tag as BanAnDTO;

            if (MessageBox.Show("Xác nhận thanh toán tổng số tiền: " + txtTongTien.Text + "?", "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                HoaDonBLL.Instance.LuuHoaDonThanhToan(ban.MaBan, tongTien);

                lsvHoaDon.Items.Clear();
                CapNhatTongTien();
                MessageBox.Show("Thanh toán & Lưu doanh thu thành công!", "Hoàn tất");
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e) => PosBtnThem_Click(sender, e);
        private void btnThanhToan_Click(object sender, EventArgs e) => PosBtnThanhToan_Click(sender, e);
    }
}