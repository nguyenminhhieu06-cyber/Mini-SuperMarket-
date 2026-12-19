using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelInput = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelInput.SuspendLayout();
            SuspendLayout();

            // panelInput (thanh nhập liệu phía trên)
            panelInput.BackColor = Color.White;
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 130;
            panelInput.Name = "panelInput";
            panelInput.Controls.Add(btnToggleLock);
            panelInput.Controls.Add(btnResetPassword);
            panelInput.Controls.Add(btnAddUser);
            panelInput.Controls.Add(cboRole);
            panelInput.Controls.Add(lblRole);
            panelInput.Controls.Add(txtPassword);
            panelInput.Controls.Add(lblPassword);
            panelInput.Controls.Add(txtFullName);
            panelInput.Controls.Add(lblFullName);
            panelInput.Controls.Add(txtUsername);
            panelInput.Controls.Add(lblUsername);

            AddLabel(lblUsername, "lblUsername", "Tên đăng nhập:", 15, 15);
            AddInput(txtUsername, "txtUsername", 15, 38, 200);

            AddLabel(lblFullName, "lblFullName", "Họ và tên:", 235, 15);
            AddInput(txtFullName, "txtFullName", 235, 38, 220);

            AddLabel(lblPassword, "lblPassword", "Mật khẩu:", 475, 15);
            AddInput(txtPassword, "txtPassword", 475, 38, 180);
            txtPassword.UseSystemPasswordChar = true;

            AddLabel(lblRole, "lblRole", "Vai trò:", 675, 15);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(675, 38);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(150, 28);

            AddButton(btnAddUser, "btnAddUser", "Thêm tài khoản", 15, 80);
            AddButton(btnResetPassword, "btnResetPassword", "Đặt lại mật khẩu", 175, 80);
            AddButton(btnToggleLock, "btnToggleLock", "Khóa / Mở khóa", 335, 80);
            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FormUserManagement
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 660);
            Controls.Add(dgvUsers);
            Controls.Add(panelInput);
            Name = "FormUserManagement";
            Text = "FormUserManagement";
            Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            ResumeLayout(false);
        }

        private void AddLabel(Label l, string name, string text, int x, int y)
        {
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.Name = name;
            l.Text = text;
        }

        private void AddInput(TextBox t, string name, int x, int y, int w)
        {
            t.Location = new Point(x, y);
            t.Name = name;
            t.Size = new Size(w, 27);
        }

        private void AddButton(Button b, string name, string text, int x, int y)
        {
            b.Location = new Point(x, y);
            b.Name = name;
            b.Size = new Size(150, 36);
            b.Text = text;
        }

        private Panel panelInput;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
        private DataGridView dgvUsers;
    }
}
