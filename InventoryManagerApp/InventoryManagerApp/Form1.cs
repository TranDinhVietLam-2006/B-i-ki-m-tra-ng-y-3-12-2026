using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace InventoryManagerApp
{
    public partial class Form1 : Form
    {
        private readonly string _connectionString = @"Server=localhost;Database=InventoryManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        private BindingList<Product> _productList;
        private BindingSource _bindingSource;
        private bool _isAddingNew = false;
        private string _currentImagePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblCurrentTime.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            InitCategoryComboBox();
            ConfigureDataGridView();
            LoadDataFromDatabase();
            SetupDataBinding();
            UpdateStatusBar();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void UpdateStatusBar()
        {
            if (_productList == null || _productList.Count == 0)
            {
                lblTotalQuantity.Text = "Tổng số lượng tồn: 0";
                lblTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
                return;
            }

            int totalQty = _productList.Sum(p => p.Quantity);
            decimal totalVal = _productList.Sum(p => p.Price * p.Quantity);

            lblTotalQuantity.Text = $"Tổng số lượng tồn: {totalQty:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalVal:N0} VNĐ";
        }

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

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.ColumnHeadersHeight = 35;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã SP",
                DataPropertyName = "ProductId",
                FillWeight = 11,
                MinimumWidth = 65
            };
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                FillWeight = 28,
                MinimumWidth = 140
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = "Category",
                FillWeight = 15,
                MinimumWidth = 90
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = "Price",
                FillWeight = 15,
                MinimumWidth = 100
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = "Quantity",
                FillWeight = 11,
                MinimumWidth = 70
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colImagePath = new DataGridViewTextBoxColumn
            {
                Name = "colImagePath",
                HeaderText = "Đường dẫn ảnh",
                DataPropertyName = "ImagePath",
                FillWeight = 20,
                MinimumWidth = 110
            };

            dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colName, colCategory, colPrice, colQuantity, colImagePath
            });
        }

        private void LoadDataFromDatabase()
        {
            _productList = new BindingList<Product>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT ProductId, ProductName, Category, Price, Quantity, ImagePath FROM Products ORDER BY ProductId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _productList.Add(new Product
                            {
                                ProductId = reader["ProductId"].ToString(),
                                ProductName = reader["ProductName"].ToString(),
                                Category = reader["Category"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                ImagePath = reader["ImagePath"] == DBNull.Value ? string.Empty : reader["ImagePath"].ToString()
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

        private void SetupDataBinding()
        {
            _bindingSource = new BindingSource { DataSource = _productList };
            dgvProducts.DataSource = _bindingSource;

            BindControls();

            _bindingSource.CurrentChanged += (s, e) =>
            {
                if (_isAddingNew && _bindingSource.Current != null)
                {
                    _isAddingNew = false;
                    BindControls();
                }

                if (_bindingSource.Current is Product current)
                {
                    _currentImagePath = current.ImagePath ?? string.Empty;
                    LoadImageToPictureBox(_currentImagePath);
                }
                else
                {
                    _currentImagePath = string.Empty;
                    LoadImageToPictureBox(null);
                }

                errorProvider1.Clear();
            };

            if (_bindingSource.Current is Product firstProduct)
            {
                _currentImagePath = firstProduct.ImagePath ?? string.Empty;
                LoadImageToPictureBox(_currentImagePath);
            }
        }

        private void BindControls()
        {
            ClearControlBindings();

            txtProductId.DataBindings.Add("Text", _bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "0", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        private void ClearControlBindings()
        {
            txtProductId.DataBindings.Clear();
            txtProductName.DataBindings.Clear();
            cboCategory.DataBindings.Clear();
            txtPrice.DataBindings.Clear();
            numQuantity.DataBindings.Clear();
        }

        private void LoadImageToPictureBox(string path)
        {
            if (picProductImage.Image != null)
            {
                var oldImg = picProductImage.Image;
                picProductImage.Image = null;
                oldImg.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        picProductImage.Image = Image.FromStream(fs);
                    }
                }
                catch
                {
                    picProductImage.Image = null;
                }
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện sản phẩm";
                ofd.Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _currentImagePath = ofd.FileName;
                    LoadImageToPictureBox(_currentImagePath);
                }
            }
        }

        private string GenerateNextProductId()
        {
            if (_productList == null || _productList.Count == 0)
                return "SP001";

            int maxNum = 0;
            foreach (var item in _productList)
            {
                if (item.ProductId.StartsWith("SP") && int.TryParse(item.ProductId.Substring(2), out int num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }
            return $"SP{(maxNum + 1):D3}";
        }

        private bool ValidateInput(out decimal parsedPrice)
        {
            bool isValid = true;
            errorProvider1.Clear();
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboCategory.Text))
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục sản phẩm.");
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            _isAddingNew = true;
            ClearControlBindings();
            dgvProducts.ClearSelection();
            errorProvider1.Clear();

            txtProductId.Text = GenerateNextProductId();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;
            _currentImagePath = string.Empty;
            LoadImageToPictureBox(null);
            txtProductName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Validate();

            if (_productList.Any(p => p.ProductId == txtProductId.Text.Trim()))
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại. Vui lòng nhấn 'Làm mới / Hủy' trước khi thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            var newProduct = new Product
            {
                ProductId = txtProductId.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _currentImagePath ?? string.Empty
            };

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Products (ProductId, ProductName, Category, Price, Quantity, ImagePath) VALUES (@Id, @Name, @Cat, @Price, @Qty, @Img)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", newProduct.ProductId);
                        cmd.Parameters.AddWithValue("@Name", newProduct.ProductName);
                        cmd.Parameters.AddWithValue("@Cat", newProduct.Category);
                        cmd.Parameters.AddWithValue("@Price", newProduct.Price);
                        cmd.Parameters.AddWithValue("@Qty", newProduct.Quantity);
                        cmd.Parameters.AddWithValue("@Img", newProduct.ImagePath);
                        cmd.ExecuteNonQuery();
                    }
                }

                _productList.Add(newProduct);
                _isAddingNew = false;

                BindControls();
                int newIndex = _productList.IndexOf(newProduct);
                _bindingSource.Position = newIndex;
                _productList.ResetItem(newIndex);
                dgvProducts.Update();
                UpdateStatusBar();

                MessageBox.Show("Thêm sản phẩm vào kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Validate();

            if (_isAddingNew || _bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trên danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            int currentIndex = _bindingSource.Position;
            Product currentProduct = _productList[currentIndex];

            string newName = txtProductName.Text.Trim();
            string newCategory = cboCategory.SelectedItem.ToString();
            int newQuantity = (int)numQuantity.Value;
            string newImagePath = _currentImagePath ?? string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Products SET ProductName = @Name, Category = @Cat, Price = @Price, Quantity = @Qty, ImagePath = @Img WHERE ProductId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", currentProduct.ProductId);
                        cmd.Parameters.AddWithValue("@Name", newName);
                        cmd.Parameters.AddWithValue("@Cat", newCategory);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Qty", newQuantity);
                        cmd.Parameters.AddWithValue("@Img", newImagePath);
                        cmd.ExecuteNonQuery();
                    }
                }

                currentProduct.ProductName = newName;
                currentProduct.Category = newCategory;
                currentProduct.Price = price;
                currentProduct.Quantity = newQuantity;
                currentProduct.ImagePath = newImagePath;

                _productList.ResetItem(currentIndex);
                dgvProducts.InvalidateRow(currentIndex);
                dgvProducts.Update();
                UpdateStatusBar();

                MessageBox.Show("Cập nhật thông tin sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa sản phẩm
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Product currentProduct))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm '{currentProduct.ProductName}' ({currentProduct.ProductId}) không?",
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
                        string sql = "DELETE FROM Products WHERE ProductId = @Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", currentProduct.ProductId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    _deviceListRemove(currentProduct);
                    dgvProducts.Update();
                    UpdateStatusBar();

                    if (_productList.Count == 0)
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

        private void _deviceListRemove(Product item)
        {
            _productList.Remove(item);
        }

        private void ExportCsv_Click(object sender, EventArgs e)
        {
            if (_productList == null || _productList.Count == 0)
            {
                MessageBox.Show("Danh sách kho đang trống, không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo tồn kho (CSV)";
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = $"BaoCaoTonKho_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("MaSP,TenSanPham,DanhMuc,DonGia,SoLuongTon,DuongDanAnh");

                        foreach (var p in _productList)
                        {
                            string safeName = EscapeCsvField(p.ProductName);
                            string safeCat = EscapeCsvField(p.Category);
                            string safeImg = EscapeCsvField(p.ImagePath);
                            sb.AppendLine($"{p.ProductId},{safeName},{safeCat},{p.Price},{p.Quantity},{safeImg}");
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                        MessageBox.Show("Xuất báo cáo CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ImportCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file CSV dữ liệu sản phẩm";
                ofd.Filter = "CSV Files (*.csv)|*.csv";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        if (lines.Length <= 1)
                        {
                            MessageBox.Show("File CSV không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var importedProducts = new List<Product>();
                        for (int i = 1; i < lines.Length; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;

                            char delimiter = lines[i].Contains(';') && !lines[i].Contains(',') ? ';' : ',';
                            string[] cols = ParseCsvLine(lines[i], delimiter);

                            if (cols.Length >= 5 &&
                                decimal.TryParse(cols[3].Trim(), out decimal price) &&
                                int.TryParse(cols[4].Trim(), out int qty))
                            {
                                importedProducts.Add(new Product
                                {
                                    ProductId = cols[0].Trim(),
                                    ProductName = cols[1].Trim(),
                                    Category = cols[2].Trim(),
                                    Price = price,
                                    Quantity = qty,
                                    ImagePath = cols.Length >= 6 ? cols[5].Trim() : string.Empty
                                });
                            }
                        }

                        if (importedProducts.Count == 0)
                        {
                            MessageBox.Show("Không đọc được dòng dữ liệu hợp lệ nào từ file CSV!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        using (SqlConnection conn = new SqlConnection(_connectionString))
                        {
                            conn.Open();
                            foreach (var item in importedProducts)
                            {
                                string upsertSql = @"
                                    IF EXISTS (SELECT 1 FROM Products WHERE ProductId = @Id)
                                        UPDATE Products SET ProductName = @Name, Category = @Cat, Price = @Price, Quantity = @Qty, ImagePath = @Img WHERE ProductId = @Id
                                    ELSE
                                        INSERT INTO Products (ProductId, ProductName, Category, Price, Quantity, ImagePath) VALUES (@Id, @Name, @Cat, @Price, @Qty, @Img)";

                                using (SqlCommand cmd = new SqlCommand(upsertSql, conn))
                                {
                                    cmd.Parameters.AddWithValue("@Id", item.ProductId);
                                    cmd.Parameters.AddWithValue("@Name", item.ProductName);
                                    cmd.Parameters.AddWithValue("@Cat", item.Category);
                                    cmd.Parameters.AddWithValue("@Price", item.Price);
                                    cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                                    cmd.Parameters.AddWithValue("@Img", item.ImagePath ?? string.Empty);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // Nạp lại vào BindingList<T>
                        _productList.Clear();
                        foreach (var p in importedProducts)
                        {
                            _productList.Add(p);
                        }

                        _isAddingNew = false;
                        BindControls();
                        dgvProducts.Refresh();
                        UpdateStatusBar();

                        MessageBox.Show($"Đã nhập thành công {importedProducts.Count} sản phẩm từ file CSV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đọc file CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        private string[] ParseCsvLine(string line, char delimiter)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '\"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                    {
                        current.Append('\"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            result.Add(current.ToString());
            return result.ToArray();
        }

        private void ExitApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát khỏi chương trình Quản lý kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }

    public class Product : INotifyPropertyChanged
    {
        private string _productId;
        private string _productName;
        private string _category;
        private decimal _price;
        private int _quantity;
        private string _imagePath;

        public string ProductId
        {
            get => _productId;
            set { _productId = value; OnPropertyChanged(); }
        }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(); }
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

        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}