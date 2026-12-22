using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoQuanLyApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Quan Ly App - v1.1.0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Tự động lấy số phiên bản từ AssemblyInfo
            lblVersion.Text = $"Phiên bản hiện tại: v{Application.ProductVersion}";
            this.Text = $"Demo Đóng Gói - HUTECH (v{Application.ProductVersion})";

            // Load ảnh bằng đường dẫn tương đối (CHUẨN, không bị lỗi khi sang máy khác)
            string imgPath = Path.Combine(Application.StartupPath, "Assets", "big.png");
            if (File.Exists(imgPath))
            {
                picLogo.Image = Image.FromFile(imgPath);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Ứng dụng đang chạy ổn định tại:\n{Application.StartupPath}\nPhiên bản: v{Application.ProductVersion}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}
    