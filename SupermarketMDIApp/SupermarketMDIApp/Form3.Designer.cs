namespace SupermarketMDIApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpReport = new System.Windows.Forms.GroupBox();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblReportStatus = new System.Windows.Forms.Label();
            this.btnLoadReport = new System.Windows.Forms.Button();
            this.grpRealtime = new System.Windows.Forms.GroupBox();
            this.lblRealtimeSync = new System.Windows.Forms.Label();
            this.btnToggleSync = new System.Windows.Forms.Button();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.grpReport.SuspendLayout();
            this.grpRealtime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // grpReport
            this.grpReport.Controls.Add(this.lblTotalOrders);
            this.grpReport.Controls.Add(this.lblTotalRevenue);
            this.grpReport.Controls.Add(this.lblReportStatus);
            this.grpReport.Controls.Add(this.btnLoadReport);
            this.grpReport.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpReport.Location = new System.Drawing.Point(14, 12);
            this.grpReport.Name = "grpReport";
            this.grpReport.Size = new System.Drawing.Size(800, 110);
            this.grpReport.TabIndex = 0;
            this.grpReport.TabStop = false;
            this.grpReport.Text = "Thống kê Doanh thu Tổng hợp (Bất đồng bộ Async / Await)";

            this.btnLoadReport.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLoadReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoadReport.ForeColor = System.Drawing.Color.White;
            this.btnLoadReport.Location = new System.Drawing.Point(18, 28);
            this.btnLoadReport.Name = "btnLoadReport";
            this.btnLoadReport.Size = new System.Drawing.Size(210, 42);
            this.btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            this.btnLoadReport.UseVisualStyleBackColor = false;
            this.btnLoadReport.Click += new System.EventHandler(this.btnLoadReport_Click);

            this.lblReportStatus.AutoSize = true;
            this.lblReportStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblReportStatus.Location = new System.Drawing.Point(18, 80);
            this.lblReportStatus.Name = "lblReportStatus";
            this.lblReportStatus.Text = "Trạng thái: Sẵn sàng tải báo cáo (mô phỏng tác vụ nặng 4 giây).";

            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.Location = new System.Drawing.Point(260, 35);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Text = "Tổng số đơn hàng: 0";

            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalRevenue.Location = new System.Drawing.Point(500, 35);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ";

            // grpRealtime
            this.grpRealtime.Controls.Add(this.lblRealtimeSync);
            this.grpRealtime.Controls.Add(this.btnToggleSync);
            this.grpRealtime.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpRealtime.Location = new System.Drawing.Point(14, 132);
            this.grpRealtime.Name = "grpRealtime";
            this.grpRealtime.Size = new System.Drawing.Size(800, 82);
            this.grpRealtime.TabIndex = 1;
            this.grpRealtime.TabStop = false;
            this.grpRealtime.Text = "Đồng bộ Đơn hàng Thời gian thực (Background Thread + Safe Invoke)";

            this.btnToggleSync.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnToggleSync.Location = new System.Drawing.Point(18, 28);
            this.btnToggleSync.Name = "btnToggleSync";
            this.btnToggleSync.Size = new System.Drawing.Size(210, 38);
            this.btnToggleSync.Text = "Dừng Đồng Bộ Tự Động";
            this.btnToggleSync.UseVisualStyleBackColor = true;
            this.btnToggleSync.Click += new System.EventHandler(this.btnToggleSync_Click);

            this.lblRealtimeSync.AutoSize = false;
            this.lblRealtimeSync.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblRealtimeSync.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblRealtimeSync.Location = new System.Drawing.Point(242, 24);
            this.lblRealtimeSync.Name = "lblRealtimeSync";
            this.lblRealtimeSync.Size = new System.Drawing.Size(545, 48);
            this.lblRealtimeSync.Text = "Đang chạy tiến trình ngầm quét đơn hàng mới mỗi 2 giây...";
            this.lblRealtimeSync.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dgvOrders
            this.dgvOrders.Location = new System.Drawing.Point(14, 224);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.Size = new System.Drawing.Size(800, 245);
            this.dgvOrders.TabIndex = 2;

            // Form3
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 485);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.grpRealtime);
            this.Controls.Add(this.grpReport);
            this.Name = "Form3";
            this.Text = "Báo Cáo Thống Kê & Đồng Bộ Bất Đồng Bộ (Form Con 2)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form3_FormClosing);
            this.Load += new System.EventHandler(this.Form3_Load);
            this.grpReport.ResumeLayout(false);
            this.grpReport.PerformLayout();
            this.grpRealtime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpReport;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Label lblReportStatus;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.GroupBox grpRealtime;
        private System.Windows.Forms.Button btnToggleSync;
        private System.Windows.Forms.Label lblRealtimeSync;
        private System.Windows.Forms.DataGridView dgvOrders;
    }
}