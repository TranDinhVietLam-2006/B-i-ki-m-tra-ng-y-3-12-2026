using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace SupermarketMDIApp
{
    public partial class Form2 : Form
    {
        private readonly string _connectionString = @"Server=localhost;Database=SupermarketMDIDB;Integrated Security=True;TrustServerCertificate=True;";

        private BindingList<ProductItem> _productList;
        private BindingSource _bindingSource;
        private bool _isAddingNew = false;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cboCategory.Items.AddRange(new string[] { "Điện tử", "Thực phẩm", "Tiêu dùng", "Đồ gia dụng", "Thời trang" });
            ConfigureDataGridView();
            LoadDataFromDatabase();
            SetupDataBinding();
        }

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.ColumnHeadersHeight = 42;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = "ProductId", FillWeight = 14, MinimumWidth = 65 };
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colName = new DataGridViewTextBoxColumn { HeaderText = "Tên sản phẩm", DataPropertyName = "ProductName", FillWeight = 36, MinimumWidth = 150 };
            var colCat = new DataGridViewTextBoxColumn { HeaderText = "Ngành hàng", DataPropertyName = "Category", FillWeight = 18, MinimumWidth = 95 };

            var colPrice = new DataGridViewTextBoxColumn { HeaderText = "Đơn giá (VNĐ)", DataPropertyName = "Price", FillWeight = 18, MinimumWidth = 105 };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colQty = new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", DataPropertyName = "Quantity", FillWeight = 14, MinimumWidth = 70 };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colCat, colPrice, colQty });
        }

        private void LoadDataFromDatabase()
        {
            _productList = new BindingList<ProductItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "SELECT ProductId, ProductName, Category, Price, Quantity FROM Products ORDER BY ProductId";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _productList.Add(new ProductItem
                            {
                                ProductId = r["ProductId"].ToString(),
                                ProductName = r["ProductName"].ToString(),
                                Category = r["Category"].ToString(),
                                Price = Convert.ToDecimal(r["Price"]),
                                Quantity = Convert.ToInt32(r["Quantity"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                errorProvider1.Clear();
            };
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

        private string GenerateNextId()
        {
            if (_productList == null || _productList.Count == 0) return "SP001";
            int max = 0;
            foreach (var item in _productList)
            {
                if (item.ProductId.StartsWith("SP") && int.TryParse(item.ProductId.Substring(2), out int num) && num > max)
                    max = num;
            }
            return $"SP{(max + 1):D3}";
        }

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;
            errorProvider1.Clear();
            price = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                valid = false;
            }
            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn ngành hàng.");
                valid = false;
            }
            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá không hợp lệ.");
                valid = false;
            }
            return valid;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _isAddingNew = true;
            ClearControlBindings();
            dgvProducts.ClearSelection();
            errorProvider1.Clear();

            txtProductId.Text = GenerateNextId();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;
            txtProductName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Validate();
            if (_productList.Any(p => p.ProductId == txtProductId.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhấn 'Làm mới / Hủy' trước khi thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out decimal price)) return;

            var item = new ProductItem
            {
                ProductId = txtProductId.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Products (ProductId, ProductName, Category, Price, Quantity) VALUES (@Id, @Name, @Cat, @Price, @Qty)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", item.ProductId);
                        cmd.Parameters.AddWithValue("@Name", item.ProductName);
                        cmd.Parameters.AddWithValue("@Cat", item.Category);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmd.ExecuteNonQuery();
                    }
                }

                _productList.Add(item);
                _isAddingNew = false;
                BindControls();
                int idx = _productList.IndexOf(item);
                _bindingSource.Position = idx;
                _productList.ResetItem(idx);
                dgvProducts.Update();
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Validate();
            if (_isAddingNew || _bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out decimal price)) return;

            int idx = _bindingSource.Position;
            ProductItem current = _productList[idx];

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Products SET ProductName = @Name, Category = @Cat, Price = @Price, Quantity = @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", current.ProductId);
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Cat", cboCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Qty", (int)numQuantity.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                current.ProductName = txtProductName.Text.Trim();
                current.Category = cboCategory.SelectedItem.ToString();
                current.Price = price;
                current.Quantity = (int)numQuantity.Value;

                _productList.ResetItem(idx);
                dgvProducts.InvalidateRow(idx);
                dgvProducts.Update();
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is ProductItem current)) return;

            if (MessageBox.Show($"Xóa sản phẩm '{current.ProductName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductId = @Id", conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", current.ProductId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    _productList.Remove(current);
                    dgvProducts.Update();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public class ProductItem : INotifyPropertyChanged
    {
        private string _id, _name, _cat;
        private decimal _price;
        private int _qty;

        public string ProductId { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string ProductName { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string Category { get => _cat; set { _cat = value; OnPropertyChanged(); } }
        public decimal Price { get => _price; set { _price = value; OnPropertyChanged(); } }
        public int Quantity { get => _qty; set { _qty = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}