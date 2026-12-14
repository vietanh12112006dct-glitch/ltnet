using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class frmDoanhThu : Form
    {
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private DataGridView dgvDoanhThu;
        private Label lblTongDoanhThu, lblSoHoaDon;

        public frmDoanhThu()
        {
            SetupModernUI();
            LoadDoanhThu();
        }

        private void SetupModernUI()
        {
            this.Text = "Thống Kê Doanh Thu";
            this.Size = new Size(920, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(211, 47, 47) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "📊  THỐNG KÊ DOANH THU BÁN HÀNG",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            });
            this.Controls.Add(pnlHeader);

            Panel pnlFilter = new Panel { Location = new Point(20, 75), Size = new Size(865, 75), BackColor = Color.White };
            Label lblTu = new Label { Text = "Từ ngày:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(20, 26), AutoSize = true };
            dtpTuNgay = new DateTimePicker { Location = new Point(95, 22), Size = new Size(180, 30), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(-7) };

            Label lblDen = new Label { Text = "Đến ngày:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(305, 26), AutoSize = true };
            dtpDenNgay = new DateTimePicker { Location = new Point(390, 22), Size = new Size(180, 30), Format = DateTimePickerFormat.Short, Value = DateTime.Now };

            Button btnThongKe = new Button
            {
                Text = "XEM DOANH THU",
                Location = new Point(600, 18),
                Size = new Size(240, 38),
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.Click += (s, e) => LoadDoanhThu();

            pnlFilter.Controls.AddRange(new Control[] { lblTu, dtpTuNgay, lblDen, dtpDenNgay, btnThongKe });
            this.Controls.Add(pnlFilter);

            Panel pnlGrid = new Panel { Location = new Point(20, 165), Size = new Size(865, 315), BackColor = Color.White };
            dgvDoanhThu = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(835, 285),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 10F)
            };
            dgvDoanhThu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 71, 79);
            dgvDoanhThu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDoanhThu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvDoanhThu.EnableHeadersVisualStyles = false;
            dgvDoanhThu.RowTemplate.Height = 32;
            pnlGrid.Controls.Add(dgvDoanhThu);
            this.Controls.Add(pnlGrid);

            Panel pnlSummary = new Panel { Location = new Point(20, 495), Size = new Size(865, 70), BackColor = Color.White };
            lblSoHoaDon = new Label { Text = "Tổng số đơn: 0", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 71, 79), Location = new Point(25, 23), AutoSize = true };
            lblTongDoanhThu = new Label { Text = "TỔNG DOANH THU: 0 VNĐ", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(211, 47, 47), Location = new Point(450, 20), AutoSize = true };
            pnlSummary.Controls.AddRange(new Control[] { lblSoHoaDon, lblTongDoanhThu });
            this.Controls.Add(pnlSummary);
        }

        private void LoadDoanhThu()
        {
            DataTable dt = HoaDonBLL.Instance.LayDoanhThuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvDoanhThu.DataSource = dt;

            if (dgvDoanhThu.Columns.Contains("Tổng Tiền (VNĐ)"))
                dgvDoanhThu.Columns["Tổng Tiền (VNĐ)"].DefaultCellStyle.Format = "N0";

            double tong = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Tổng Tiền (VNĐ)"] != DBNull.Value)
                    tong += Convert.ToDouble(row["Tổng Tiền (VNĐ)"]);
            }

            lblSoHoaDon.Text = "Tổng số đơn đã thanh toán: " + dt.Rows.Count + " đơn";
            lblTongDoanhThu.Text = "TỔNG DOANH THU: " + tong.ToString("N0") + " VNĐ";
        }
    }
}