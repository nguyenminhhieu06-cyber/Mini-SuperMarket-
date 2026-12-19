using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblSearch = new Label();
            txtSearchBarcode = new TextBox();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            tlpMain = new TableLayoutPanel();
            dgvProducts = new DataGridView();
            panelDetail = new Panel();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            panelTop.SuspendLayout();
            tlpMain.SuspendLayout();
            panelDetail.SuspendLayout();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 55;
            panelTop.Name = "panelTop";
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(cboFilterCategory);
            panelTop.Controls.Add(txtSearchBarcode);
            panelTop.Controls.Add(lblSearch);

            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(15, 18);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Mã vạch:";

            txtSearchBarcode.Location = new Point(80, 14);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.Size = new Size(200, 27);

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(295, 14);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(220, 28);

            btnSearch.Location = new Point(530, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            // tlpMain: 68% trái - 32% phải
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.Controls.Add(dgvProducts, 0, 0);
            tlpMain.Controls.Add(panelDetail, 1, 0);

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // panelDetail
            panelDetail.BackColor = Color.White;
            panelDetail.Dock = DockStyle.Fill;
            panelDetail.Name = "panelDetail";
            panelDetail.Controls.Add(btnDelete);
            panelDetail.Controls.Add(btnUpdate);
            panelDetail.Controls.Add(btnAdd);
            panelDetail.Controls.Add(btnLoad);
            panelDetail.Controls.Add(cboCategory);
            panelDetail.Controls.Add(lblCategory);
            panelDetail.Controls.Add(nudStock);
            panelDetail.Controls.Add(lblStock);
            panelDetail.Controls.Add(nudPrice);
            panelDetail.Controls.Add(lblPrice);
            panelDetail.Controls.Add(txtProductName);
            panelDetail.Controls.Add(lblName);
            panelDetail.Controls.Add(txtBarcode);
            panelDetail.Controls.Add(lblBarcode);
            panelDetail.Controls.Add(txtId);
            panelDetail.Controls.Add(lblId);

            AddLabel(lblId, "lblId", "ID:", 15, 15);
            AddInput(txtId, "txtId", 15, 38);
            txtId.ReadOnly = true;

            AddLabel(lblBarcode, "lblBarcode", "Mã vạch:", 15, 75);
            AddInput(txtBarcode, "txtBarcode", 15, 98);

            AddLabel(lblName, "lblName", "Tên sản phẩm:", 15, 135);
            AddInput(txtProductName, "txtProductName", 15, 158);

            AddLabel(lblPrice, "lblPrice", "Đơn giá:", 15, 195);
            nudPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudPrice.Location = new Point(15, 218);
            nudPrice.Maximum = 1000000000;
            nudPrice.Increment = 1000;
            nudPrice.ThousandsSeparator = true;
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(280, 27);

            AddLabel(lblStock, "lblStock", "Tồn kho:", 15, 255);
            nudStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudStock.Location = new Point(15, 278);
            nudStock.Maximum = 1000000;
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(280, 27);

            AddLabel(lblCategory, "lblCategory", "Nhóm hàng:", 15, 315);
            cboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(15, 338);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(280, 28);

            AddButton(btnLoad, "btnLoad", "Tải lại", 15, 385);
            AddButton(btnAdd, "btnAdd", "Thêm", 155, 385);
            AddButton(btnUpdate, "btnUpdate", "Cập nhật", 15, 430);
            AddButton(btnDelete, "btnDelete", "Xóa", 155, 430);
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            // FormProductManagement
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 660);
            Controls.Add(tlpMain);
            Controls.Add(panelTop);
            Name = "FormProductManagement";
            Text = "FormProductManagement";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            tlpMain.ResumeLayout(false);
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            ResumeLayout(false);
        }

        private void AddLabel(Label l, string name, string text, int x, int y)
        {
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.Name = name;
            l.Text = text;
        }

        private void AddInput(TextBox t, string name, int x, int y)
        {
            t.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            t.Location = new Point(x, y);
            t.Name = name;
            t.Size = new Size(280, 27);
        }

        private void AddButton(Button b, string name, string text, int x, int y)
        {
            b.Location = new Point(x, y);
            b.Name = name;
            b.Size = new Size(125, 38);
            b.Text = text;
        }

        private Panel panelTop;
        private Label lblSearch;
        private TextBox txtSearchBarcode;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private TableLayoutPanel tlpMain;
        private DataGridView dgvProducts;
        private Panel panelDetail;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
