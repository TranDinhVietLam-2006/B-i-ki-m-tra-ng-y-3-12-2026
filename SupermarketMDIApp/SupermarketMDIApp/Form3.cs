using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupermarketMDIApp
{
    public partial class Form3 : Form
    {
        private readonly string _connectionString = @"Server=localhost;Database=SupermarketMDIDB;Integrated Security=True;TrustServerCertificate=True;";

        private BindingList<OrderRecord> _orderList;
        private BindingSource _bindingSource;
        private CancellationTokenSource _syncCts;
        private bool _isSyncRunning = false;
        private int _orderCounter = 1003;

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            ConfigureDataGridView();
            _orderList = new BindingList<OrderRecord>();
            _bindingSource = new BindingSource { DataSource = _orderList };
            dgvOrders.DataSource = _bindingSource;

            // Lấy số thứ tự hóa đơn lớn nhất hiện có trong DB để tránh trùng khóa chính
            InitializeOrderCounterFromDb();

            // Khởi động tiến trình chạy ngầm quét đơn hàng mỗi 2 giây
            StartBackgroundSync();
        }

        private void InitializeOrderCounterFromDb()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "SELECT MAX(TRY_CAST(SUBSTRING(OrderId, 3, 10) AS INT)) FROM RevenueOrders WHERE OrderId LIKE 'HD%'";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            _orderCounter = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch
            {
                _orderCounter = (int)(DateTime.Now.Ticks % 90000) + 1000;
            }
        }

        private void ConfigureDataGridView()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOrders.ColumnHeadersHeight = 42;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvOrders.RowTemplate.Height = 30;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn { HeaderText = "Mã Hóa Đơn", DataPropertyName = "OrderId", FillWeight = 16, MinimumWidth = 90 };
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colTime = new DataGridViewTextBoxColumn { HeaderText = "Thời Gian Giao Dịch", DataPropertyName = "OrderTime", FillWeight = 24, MinimumWidth = 130 };
            colTime.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

            var colCust = new DataGridViewTextBoxColumn { HeaderText = "Khách Hàng", DataPropertyName = "CustomerName", FillWeight = 25, MinimumWidth = 130 };

            var colAmount = new DataGridViewTextBoxColumn { HeaderText = "Tổng Tiền (VNĐ)", DataPropertyName = "TotalAmount", FillWeight = 20, MinimumWidth = 110 };
            colAmount.DefaultCellStyle.Format = "N0";
            colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colStatus = new DataGridViewTextBoxColumn { HeaderText = "Trạng Thái", DataPropertyName = "Status", FillWeight = 15, MinimumWidth = 95 };
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvOrders.Columns.AddRange(new DataGridViewColumn[] { colId, colTime, colCust, colAmount, colStatus });
        }

        // =========================================================================
        // SCENARIO B: Tải dữ liệu bất đồng bộ (async / await + Task.Run)
        // =========================================================================
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            lblReportStatus.Text = "Đang truy xuất CSDL và tổng hợp doanh thu (4 giây)... Giao diện vẫn thao tác bình thường!";

            if (this.MdiParent is Form1 mainForm)
            {
                mainForm.SetGlobalProgress(true, "Đang tải báo cáo doanh thu từ SQL Server...");
            }

            try
            {
                List<OrderRecord> loadedOrders = await Task.Run(async () =>
                {
                    await Task.Delay(4000);

                    var list = new List<OrderRecord>();
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        string sql = "SELECT OrderId, OrderTime, CustomerName, TotalAmount, Status FROM RevenueOrders ORDER BY OrderTime DESC";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                list.Add(new OrderRecord
                                {
                                    OrderId = r["OrderId"].ToString(),
                                    OrderTime = Convert.ToDateTime(r["OrderTime"]),
                                    CustomerName = r["CustomerName"].ToString(),
                                    TotalAmount = Convert.ToDecimal(r["TotalAmount"]),
                                    Status = r["Status"].ToString()
                                });
                            }
                        }
                    }
                    return list;
                });

                _orderList.Clear();
                foreach (var item in loadedOrders)
                {
                    _orderList.Add(item);
                }

                UpdateSummaryLabels();
                lblReportStatus.Text = $"Hoàn tất tải báo cáo lúc {DateTime.Now:HH:mm:ss}. Tổng cộng {_orderList.Count} hóa đơn.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblReportStatus.Text = "Tải báo cáo thất bại.";
            }
            finally
            {
                btnLoadReport.Enabled = true;
                if (this.MdiParent is Form1 mainForm2)
                {
                    mainForm2.SetGlobalProgress(false, "Tải báo cáo doanh thu hoàn tất.");
                }
            }
        }

        private void UpdateSummaryLabels()
        {
            lblTotalOrders.Text = $"Tổng số đơn hàng: {_orderList.Count:N0}";
            decimal totalRev = _orderList.Sum(o => o.TotalAmount);
            lblTotalRevenue.Text = $"Tổng doanh thu: {totalRev:N0} VNĐ";
        }

        // =========================================================================
        // SCENARIO C: Background Task chạy ngầm mỗi 2 giây + Safe Cross-Thread Invoke
        // =========================================================================
        private void StartBackgroundSync()
        {
            if (_isSyncRunning) return;

            _isSyncRunning = true;
            btnToggleSync.Text = "Dừng Đồng Bộ Tự Động";
            lblRealtimeSync.ForeColor = Color.DarkGreen;
            _syncCts = new CancellationTokenSource();
            CancellationToken token = _syncCts.Token;

            string[] sampleCustomers = { "Phạm Minh Tuấn", "Hoàng Lan Anh", "Đỗ Quốc Bảo", "Vũ Thu Hà", "Bùi Đức Mạnh" };
            decimal[] sampleAmounts = { 450000, 1290000, 3400000, 820000, 15600000 };
            Random rnd = new Random();

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);
                        if (token.IsCancellationRequested) break;

                        int nextNum = Interlocked.Increment(ref _orderCounter);
                        var newOrder = new OrderRecord
                        {
                            OrderId = $"HD{nextNum}",
                            OrderTime = DateTime.Now,
                            CustomerName = sampleCustomers[rnd.Next(sampleCustomers.Length)],
                            TotalAmount = sampleAmounts[rnd.Next(sampleAmounts.Length)],
                            Status = "Mới đồng bộ"
                        };

                        using (SqlConnection conn = new SqlConnection(_connectionString))
                        {
                            conn.Open();
                            string insertSql = @"
                                IF NOT EXISTS (SELECT 1 FROM RevenueOrders WHERE OrderId = @Id)
                                    INSERT INTO RevenueOrders (OrderId, OrderTime, CustomerName, TotalAmount, Status) 
                                    VALUES (@Id, @Time, @Cust, @Amt, @Status)";
                            using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", newOrder.OrderId);
                                cmd.Parameters.AddWithValue("@Time", newOrder.OrderTime);
                                cmd.Parameters.AddWithValue("@Cust", newOrder.CustomerName);
                                cmd.Parameters.AddWithValue("@Amt", newOrder.TotalAmount);
                                cmd.Parameters.AddWithValue("@Status", newOrder.Status);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (this.IsHandleCreated && !this.IsDisposed)
                        {
                            this.Invoke(new Action(() =>
                            {
                                _orderList.Insert(0, newOrder);
                                UpdateSummaryLabels();
                                lblRealtimeSync.ForeColor = Color.DarkGreen;
                                lblRealtimeSync.Text = $"[Đồng bộ lúc {DateTime.Now:HH:mm:ss}] Vừa nhận đơn {newOrder.OrderId} ({newOrder.TotalAmount:N0} VNĐ)";

                                if (this.MdiParent is Form1 parentForm)
                                {
                                    parentForm.UpdateLiveStatus($"Đồng bộ thời gian thực: Đơn hàng mới {newOrder.OrderId} - {newOrder.CustomerName} ({newOrder.TotalAmount:N0} VNĐ)");
                                }
                            }));
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (this.IsHandleCreated && !this.IsDisposed)
                        {
                            this.Invoke(new Action(() =>
                            {
                                lblRealtimeSync.ForeColor = Color.Red;
                                lblRealtimeSync.Text = "Lỗi đồng bộ ngầm: " + ex.Message;
                            }));
                        }
                    }
                }
            }, token);
        }

        private void StopBackgroundSync()
        {
            if (!_isSyncRunning) return;

            _isSyncRunning = false;
            _syncCts?.Cancel();
            btnToggleSync.Text = "Bật Đồng Bộ Tự Động";
            lblRealtimeSync.ForeColor = Color.DimGray;
            lblRealtimeSync.Text = "Đã tạm dừng tiến trình đồng bộ tự động.";
        }

        private void btnToggleSync_Click(object sender, EventArgs e)
        {
            if (_isSyncRunning)
                StopBackgroundSync();
            else
                StartBackgroundSync();
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            _syncCts?.Cancel();
        }
    }

    public class OrderRecord
    {
        public string OrderId { get; set; }
        public DateTime OrderTime { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}