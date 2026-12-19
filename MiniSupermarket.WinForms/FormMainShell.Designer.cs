namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            btnUserManage = new Button();
            btnReports = new Button();
            btnCustomer = new Button();
            btnProduct = new Button();
            btnCategory = new Button();
            btnPOS = new Button();
            lblLogo = new Label();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // panelSidebar
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 720);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);

            // lblLogo
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 60);
            lblLogo.Text = "🛒 MiniMart POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // 6 nút chức năng
            ConfigMenuButton(btnPOS, "btnPOS", "🛒 Bán hàng (POS)", 70);
            ConfigMenuButton(btnCategory, "btnCategory", "📁 Quản lý Danh mục", 115);
            ConfigMenuButton(btnProduct, "btnProduct", "📦 Quản lý Sản phẩm", 160);
            ConfigMenuButton(btnCustomer, "btnCustomer", "👥 Quản lý Khách hàng", 205);
            ConfigMenuButton(btnReports, "btnReports", "📊 Báo cáo Doanh thu", 250);
            ConfigMenuButton(btnUserManage, "btnUserManage", "🛡 Quản trị Tài khoản", 295);

            btnPOS.Click += btnPOS_Click;
            btnCategory.Click += btnCategory_Click;
            btnProduct.Click += btnProduct_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnReports.Click += btnReports_Click;
            btnUserManage.Click += btnUserManage_Click;

            // panelUserFooter + btnLogout
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Size = new Size(230, 60);
            panelUserFooter.Controls.Add(btnLogout);

            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = Color.FromArgb(24, 30, 48);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += btnLogout_Click;

            // panelTopHeader
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1050, 60);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 15, 0);
            lblUserInfo.Size = new Size(420, 60);
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // panelMainContent
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";

            // FormMainShell (Fill thêm đầu tiên, Left thêm cuối)
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Load += FormMainShell_Load;
            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigMenuButton(Button b, string name, string text, int y)
        {
            b.BackColor = Color.FromArgb(24, 30, 48);
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10F);
            b.Location = new Point(0, y);
            b.Size = new Size(230, 45);
            b.Name = name;
            b.Text = text;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(15, 0, 0, 0);
            b.Cursor = Cursors.Hand;
        }

        private Panel panelSidebar;
        private Panel panelUserFooter;
        private Panel panelTopHeader;
        private Panel panelMainContent;
        private Button btnLogout;
        private Button btnUserManage;
        private Button btnReports;
        private Button btnCustomer;
        private Button btnProduct;
        private Button btnCategory;
        private Button btnPOS;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblUserInfo;
    }
}