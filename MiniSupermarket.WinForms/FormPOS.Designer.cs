using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            panelLeft = new Panel();
            dgvCart = new DataGridView();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            panelRight = new Panel();
            lblPhoneCaption = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            tlpMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();

            // tlpMain: 65% trái - 35% phải
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.Controls.Add(panelLeft, 0, 0);
            tlpMain.Controls.Add(panelRight, 1, 0);

            // panelLeft
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(10);
            panelLeft.Name = "panelLeft";
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(txtBarcode);
            panelLeft.Controls.Add(lblBarcode);

            lblBarcode.Dock = DockStyle.Top;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Height = 25;
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Quét mã vạch (Enter để thêm vào giỏ):";

            txtBarcode.Dock = DockStyle.Top;
            txtBarcode.Font = new Font("Segoe UI", 14F);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelRight
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Fill;
            panelRight.Name = "panelRight";
            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeCaption);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashCaption);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalCaption);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblPhoneCaption);

            lblPhoneCaption.AutoSize = true;
            lblPhoneCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhoneCaption.Location = new Point(15, 15);
            lblPhoneCaption.Name = "lblPhoneCaption";
            lblPhoneCaption.Text = "SĐT khách hàng thân thiết:";

            txtCustomerPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            txtCustomerPhone.Location = new Point(15, 42);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Size = new Size(320, 27);

            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCustomerName.Location = new Point(15, 78);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.Location = new Point(15, 125);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Text = "TỔNG TIỀN CẦN THANH TOÁN";

            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.Crimson;
            lblTotalAmount.Location = new Point(15, 150);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";

            lblCashCaption.AutoSize = true;
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashCaption.Location = new Point(15, 220);
            lblCashCaption.Name = "lblCashCaption";
            lblCashCaption.Text = "Tiền khách đưa:";

            txtCashReceived.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCashReceived.Font = new Font("Segoe UI", 14F);
            txtCashReceived.Location = new Point(15, 245);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Size = new Size(320, 32);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(15, 295);
            lblChangeCaption.Name = "lblChangeCaption";
            lblChangeCaption.Text = "Tiền thừa trả lại:";

            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChange.Location = new Point(15, 320);
            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";

            btnCheckout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.BackColor = Color.FromArgb(22, 130, 60);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(15, 385);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(320, 55);
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnClearCart.BackColor = Color.FromArgb(200, 40, 40);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(15, 450);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(320, 45);
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            // FormPOS
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 660);
            Controls.Add(tlpMain);
            Name = "FormPOS";
            Text = "FormPOS";
            Load += FormPOS_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            tlpMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpMain;
        private Panel panelLeft;
        private Panel panelRight;
        private DataGridView dgvCart;
        private TextBox txtBarcode;
        private Label lblBarcode;
        private Label lblPhoneCaption;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalCaption;
        private Label lblTotalAmount;
        private Label lblCashCaption;
        private TextBox txtCashReceived;
        private Label lblChangeCaption;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;
    }
}
