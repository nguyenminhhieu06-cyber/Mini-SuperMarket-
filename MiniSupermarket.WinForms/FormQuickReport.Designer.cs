using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            panelOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();
            panelRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();
            panelBest = new Panel();
            lblBestCaption = new Label();
            lblBestSeller = new Label();
            panelOrders.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelBest.SuspendLayout();
            SuspendLayout();

            // Chọn ngày + nút xem báo cáo
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.Location = new Point(25, 28);
            lblDate.Name = "lblDate";
            lblDate.Text = "Ngày báo cáo:";

            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(140, 24);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(160, 27);

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(320, 20);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(140, 35);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            // 3 thẻ KPI
            ConfigCard(panelOrders, "panelOrders", Color.FromArgb(41, 100, 180), 25, 90,
                lblOrdersCaption, "lblOrdersCaption", "Tổng số hóa đơn",
                lblTotalOrders, "lblTotalOrders");

            ConfigCard(panelRevenue, "panelRevenue", Color.FromArgb(22, 130, 60), 355, 90,
                lblRevenueCaption, "lblRevenueCaption", "Tổng doanh thu",
                lblTotalRevenue, "lblTotalRevenue");

            ConfigCard(panelBest, "panelBest", Color.FromArgb(220, 120, 20), 685, 90,
                lblBestCaption, "lblBestCaption", "Mặt hàng bán chạy nhất",
                lblBestSeller, "lblBestSeller");

            // FormQuickReport
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(panelBest);
            Controls.Add(panelRevenue);
            Controls.Add(panelOrders);
            Controls.Add(btnRunReport);
            Controls.Add(dtpReportDate);
            Controls.Add(lblDate);
            Name = "FormQuickReport";
            Text = "FormQuickReport";
            Load += FormQuickReport_Load;
            panelOrders.ResumeLayout(false);
            panelRevenue.ResumeLayout(false);
            panelBest.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigCard(Panel card, string cardName, Color color, int x, int y,
            Label caption, string captionName, string captionText,
            Label value, string valueName)
        {
            card.BackColor = color;
            card.Location = new Point(x, y);
            card.Name = cardName;
            card.Size = new Size(300, 150);
            card.Controls.Add(value);
            card.Controls.Add(caption);

            caption.AutoSize = true;
            caption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            caption.ForeColor = Color.White;
            caption.Location = new Point(15, 15);
            caption.Name = captionName;
            caption.Text = captionText;

            value.AutoSize = false;
            value.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            value.ForeColor = Color.White;
            value.Location = new Point(15, 55);
            value.Name = valueName;
            value.Size = new Size(270, 80);
            value.Text = "0";
            value.TextAlign = ContentAlignment.MiddleLeft;
        }

        private Label lblDate;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private Panel panelOrders;
        private Label lblOrdersCaption;
        private Label lblTotalOrders;
        private Panel panelRevenue;
        private Label lblRevenueCaption;
        private Label lblTotalRevenue;
        private Panel panelBest;
        private Label lblBestCaption;
        private Label lblBestSeller;
    }
}
