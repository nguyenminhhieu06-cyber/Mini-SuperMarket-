using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private void FormQuickReport_Load(object? sender, EventArgs e)
        {
            dtpReportDate.Value = DateTime.Today;
            btnRunReport.PerformClick();
        }

        private void btnRunReport_Click(object? sender, EventArgs e)
        {
            // Lớp bảo vệ thứ 2: chặn cả khi form bị mở sai cách
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // TODO Buổi 5: thay bằng dữ liệu thật từ API / Stored Procedure theo dtpReportDate.Value.Date
            lblTotalOrders.Text = "24";
            lblTotalRevenue.Text = $"{12500000:N0} đ";
            lblBestSeller.Text = "Mì gói Hảo Hảo";
        }
    }
}
