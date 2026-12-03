using System;
using System.Linq;
using System.Windows.Forms;

namespace SupermarketMDIApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Scenario A: Kiến trúc điều hướng MDI (Kiểm tra Form đã mở chưa -> Activate hoặc tạo mới)
        private void OpenChildForm<T>() where T : Form, new()
        {
            Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);
            if (existingForm != null)
            {
                if (existingForm.WindowState == FormWindowState.Minimized)
                    existingForm.WindowState = FormWindowState.Normal;
                existingForm.Activate();
                return;
            }

            T childForm = new T
            {
                MdiParent = this,
                StartPosition = FormStartPosition.CenterScreen
            };
            childForm.Show();
        }

        // Phương thức Safe Cross-Thread để các Form con điều khiển StatusStrip & ProgressBar của Form Cha
        public void SetGlobalProgress(bool isLoading, string statusText)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetGlobalProgress(isLoading, statusText)));
                return;
            }

            prgGlobal.Visible = isLoading;
            lblStatusMessage.Text = statusText;
        }

        // Cập nhật thông báo thời gian thực lên StatusStrip Form Cha từ Thread phụ
        public void UpdateLiveStatus(string liveText)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateLiveStatus(liveText)));
                return;
            }

            lblStatusMessage.Text = liveText;
        }

        // Menu Danh mục -> Quản lý Sản phẩm (Form2)
        private void mnuQuanLySanPham_Click(object sender, EventArgs e)
        {
            OpenChildForm<Form2>();
        }

        // Menu Danh mục -> Quản lý Nhập xuất (Mở Form2 và tập trung vào tồn kho)
        private void mnuQuanLyNhapXuat_Click(object sender, EventArgs e)
        {
            OpenChildForm<Form2>();
        }

        // Menu Báo cáo -> Thống kê Doanh thu (Form3)
        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm<Form3>();
        }

        // Menu Cửa sổ -> Sắp xếp MDI
        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // Menu Hệ thống -> Đăng xuất
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có muốn đăng xuất phiên làm việc hiện tại?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                foreach (Form child in this.MdiChildren)
                {
                    child.Close();
                }
                lblCurrentUser.Text = "Người dùng: Khách (Chưa đăng nhập)";
                lblStatusMessage.Text = "Đã đăng xuất hệ thống.";
            }
        }

        // Menu Hệ thống -> Thoát
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có chắc chắn muốn thoát hệ thống siêu thị?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}