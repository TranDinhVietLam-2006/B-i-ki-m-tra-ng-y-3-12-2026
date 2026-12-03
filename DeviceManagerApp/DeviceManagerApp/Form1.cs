using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace DeviceManagerApp
{
    public partial class Form1 : Form
    {
        // Chuỗi kết nối SQL Server (Sửa Server= nếu dùng instance khác như .\SQLEXPRESS)
        private readonly string _connectionString = @"Server=localhost;Database=DeviceManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        private BindingList<Device> _deviceList;
        private BindingSource _bindingSource;
        private bool _isAddingNew = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitCategoryComboBox();
            ConfigureDataGridView();
            LoadDataFromDatabase();
            SetupDataBinding();
        }

        // 1. Khởi tạo danh mục cho ComboBox
        private void InitCategoryComboBox()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(new string[]
            {
                "Laptop",
                "Điện thoại",
                "Máy tính bảng",
                "Màn hình",
                "Phụ kiện",
                "Thiết bị mạng"
            });
            cboCategory.SelectedIndex = -1;
        }

        // 2. Cấu hình cột thủ công cho DataGridView hoàn toàn bằng code
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDevices.ColumnHeadersHeight = 35;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã TB",
                DataPropertyName = "DeviceId",
                FillWeight = 14,
                MinimumWidth = 70
            };
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 36,
                MinimumWidth = 150
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 18,
                MinimumWidth = 100
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = "Price",
                FillWeight = 18,
                MinimumWidth = 110
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = "Quantity",
                FillWeight = 14,
                MinimumWidth = 75
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvDevices.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colName, colCategory, colPrice, colQuantity
            });
        }

        // 3. Nạp dữ liệu từ SQL Server vào BindingList<T>
        private void LoadDataFromDatabase()
        {
            _deviceList = new BindingList<Device>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT DeviceId, DeviceName, Category, Price, Quantity FROM Devices ORDER BY DeviceId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _deviceList.Add(new Device
                            {
                                DeviceId = reader["DeviceId"].ToString(),
                                DeviceName = reader["DeviceName"].ToString(),
                                Category = reader["Category"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Quantity = Convert.ToInt32(reader["Quantity"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Thiết lập Data Binding 2 chiều qua BindingSource
        private void SetupDataBinding()
        {
            _bindingSource = new BindingSource { DataSource = _deviceList };
            dgvDevices.DataSource = _bindingSource;

            BindControls();

            _bindingSource.CurrentChanged += (s, e) =>
            {
                if (_isAddingNew && _bindingSource.Current != null)
                {
                    _isAddingNew = false;
                    BindControls();
                }
                errorProvider1.Clear();
            };
        }

        private void BindControls()
        {
            ClearControlBindings();

            txtDeviceId.DataBindings.Add("Text", _bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "0", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        private void ClearControlBindings()
        {
            txtDeviceId.DataBindings.Clear();
            txtDeviceName.DataBindings.Clear();
            cboCategory.DataBindings.Clear();
            txtPrice.DataBindings.Clear();
            numQuantity.DataBindings.Clear();
        }

        private string GenerateNextDeviceId()
        {
            if (_deviceList == null || _deviceList.Count == 0)
                return "TB001";

            int maxNum = 0;
            foreach (var item in _deviceList)
            {
                if (item.DeviceId.StartsWith("TB") && int.TryParse(item.DeviceId.Substring(2), out int num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }
            return $"TB{(maxNum + 1):D3}";
        }

        // 5. Kiểm soát dữ liệu đầu vào bằng ErrorProvider
        private bool ValidateInput(out decimal parsedPrice)
        {
            bool isValid = true;
            errorProvider1.Clear();
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboCategory.Text))
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        // Nút Làm mới / Hủy
        private void btnClear_Click(object sender, EventArgs e)
        {
            _isAddingNew = true;
            ClearControlBindings();
            dgvDevices.ClearSelection();
            errorProvider1.Clear();

            txtDeviceId.Text = GenerateNextDeviceId();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }

        // Nút Thêm mới
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Validate();

            if (_deviceList.Any(d => d.DeviceId == txtDeviceId.Text.Trim()))
            {
                MessageBox.Show("Mã thiết bị đã tồn tại. Vui lòng nhấn 'Làm mới / Hủy' trước khi thêm thiết bị mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            var newDevice = new Device
            {
                DeviceId = txtDeviceId.Text.Trim(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Devices (DeviceId, DeviceName, Category, Price, Quantity) VALUES (@Id, @Name, @Cat, @Price, @Qty)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", newDevice.DeviceId);
                        cmd.Parameters.AddWithValue("@Name", newDevice.DeviceName);
                        cmd.Parameters.AddWithValue("@Cat", newDevice.Category);
                        cmd.Parameters.AddWithValue("@Price", newDevice.Price);
                        cmd.Parameters.AddWithValue("@Qty", newDevice.Quantity);
                        cmd.ExecuteNonQuery();
                    }
                }

                _deviceList.Add(newDevice);
                _isAddingNew = false;

                BindControls();
                int newIndex = _deviceList.IndexOf(newDevice);
                _bindingSource.Position = newIndex;
                _deviceList.ResetItem(newIndex);
                dgvDevices.Update();

                MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Cập nhật
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Validate();

            if (_isAddingNew || _bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            int currentIndex = _bindingSource.Position;
            Device currentDevice = _deviceList[currentIndex];

            string newName = txtDeviceName.Text.Trim();
            string newCategory = cboCategory.SelectedItem.ToString();
            int newQuantity = (int)numQuantity.Value;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Devices SET DeviceName = @Name, Category = @Cat, Price = @Price, Quantity = @Qty WHERE DeviceId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", currentDevice.DeviceId);
                        cmd.Parameters.AddWithValue("@Name", newName);
                        cmd.Parameters.AddWithValue("@Cat", newCategory);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Qty", newQuantity);
                        cmd.ExecuteNonQuery();
                    }
                }

                currentDevice.DeviceName = newName;
                currentDevice.Category = newCategory;
                currentDevice.Price = price;
                currentDevice.Quantity = newQuantity;

                _deviceList.ResetItem(currentIndex);
                dgvDevices.InvalidateRow(currentIndex);
                dgvDevices.Update();

                MessageBox.Show("Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Xóa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Device currentDevice))
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{currentDevice.DeviceName}' ({currentDevice.DeviceId}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM Devices WHERE DeviceId = @Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", currentDevice.DeviceId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    _deviceList.Remove(currentDevice);
                    dgvDevices.Update();

                    if (_deviceList.Count == 0)
                    {
                        btnClear_Click(null, null);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public class Device : INotifyPropertyChanged
    {
        private string _deviceId;
        private string _deviceName;
        private string _category;
        private decimal _price;
        private int _quantity;

        public string DeviceId
        {
            get => _deviceId;
            set { _deviceId = value; OnPropertyChanged(); }
        }

        public string DeviceName
        {
            get => _deviceName;
            set { _deviceName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}