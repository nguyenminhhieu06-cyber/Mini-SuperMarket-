using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        // [BUOI 2] Tạo HttpClient có gắn Bearer Token lấy từ SessionManager
        // (Đảm bảo Port khớp với Backend của bạn)
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7036/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // [BUOI 2] Xử lý chung mã lỗi trả về từ API (400, 401, 403, 404...)
        // Trả về true nếu thành công, false nếu thất bại (đã hiện thông báo)
        private async Task<bool> HandleResponseAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return true;

            switch (response.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                    string body = await response.Content.ReadAsStringAsync();
                    try
                    {
                        using var doc = JsonDocument.Parse(body);
                        var messages = doc.RootElement.GetProperty("errors").EnumerateObject()
                            .SelectMany(p => p.Value.EnumerateArray().Select(x => x.GetString()));
                        MessageBox.Show(string.Join("\n", messages), "Dữ liệu không hợp lệ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch
                    {
                        // Server trả 400 nhưng không theo định dạng validation (VD: số điện thoại trùng)
                        MessageBox.Show("Dữ liệu không hợp lệ! Kiểm tra lại thông tin hoặc số điện thoại bị trùng.",
                            "Lỗi 400", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;

                case HttpStatusCode.Unauthorized:
                    MessageBox.Show("Phiên đăng nhập hết hạn hoặc chưa đăng nhập!", "Lỗi 401",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case HttpStatusCode.Forbidden:
                    MessageBox.Show("Bạn không có quyền thực hiện thao tác này!", "Lỗi 403",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case HttpStatusCode.NotFound:
                    MessageBox.Show("Không tìm thấy dữ liệu trên Server!", "Lỗi 404",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                default:
                    MessageBox.Show($"Lỗi từ Server (mã {(int)response.StatusCode})!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
            return false;
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // [BUOI 2] Phân quyền giao diện: Chỉ Admin mới được thao tác nút Xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // [BUOI 2] Hiển thị vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show("Phiên đăng nhập hết hạn hoặc chưa đăng nhập!", "Lỗi 401",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
            {
                MessageBox.Show("Bạn không có quyền truy cập dữ liệu này!", "Lỗi 403",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (await HandleResponseAsync(response))
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            int.TryParse(txtRewardPoints.Text, out int points);

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (await HandleResponseAsync(response))
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE) - API chỉ cho phép Admin, nút này cũng bị khóa với Cashier
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (await HandleResponseAsync(response))
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show("Phiên đăng nhập hết hạn hoặc chưa đăng nhập!", "Lỗi 401",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
            {
                MessageBox.Show("Bạn không có quyền thực hiện thao tác này!", "Lỗi 403",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}