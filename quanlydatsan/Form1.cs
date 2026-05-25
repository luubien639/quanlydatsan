using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace quanlydatsan
{
    public partial class Form1 : Form
    {
        // ⚠️ HÃY THAY "TEN_SERVER_CUA_BAN" bằng cái Server Name bạn đã copy ở Giai đoạn 1
        string strCon = @"Data Source=TEN_SERVER_CUA_BAN;Initial Catalog=QuanLyDatSan;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        // ==========================================
        // 1. CLICK VÀO BẢNG ĐỂ ĐỔ DỮ LIỆU LÊN TEXTBOX
        // ==========================================
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];

                // Đổ dữ liệu vào các controls 
                txtmakh1.Text = row.Cells["MaKH"].Value?.ToString();
                txthoten1.Text = row.Cells["TenKhachHang"].Value?.ToString();
                cboloaisan.Text = row.Cells["LoaiSan"].Value?.ToString();

                // Xử lý Ngày 
                if (row.Cells["NgayDa"].Value != null)
                {
                    DateTime parsedDate;
                    if (DateTime.TryParse(row.Cells["NgayDa"].Value.ToString(), out parsedDate))
                    {
                        dtpngayda.Value = parsedDate;
                    }
                }
                cboGioBD.Text = row.Cells["ThoiGianBatDau"].Value?.ToString();
                cboGioKT.Text = row.Cells["ThoiGianKetThuc"].Value?.ToString();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        // ==========================================
        // 2. HÀM TỰ ĐỘNG TÍNH TIỀN SÂN
        // ==========================================
        private void TinhTienSan()
        {
            // Kiểm tra xem đã chọn đủ Giờ chưa
            if (string.IsNullOrWhiteSpace(cboGioBD.Text) || string.IsNullOrWhiteSpace(cboGioKT.Text))
            {
                txtthanhtien.Text = "";
                return;
            }

            // Xác định đơn giá theo Loại sân
            double donGia = 0;
            string loaiSan = cboloaisan.Text.ToLower();

            if (loaiSan.Contains("5"))
            {
                donGia = 50000;
            }
            else if (loaiSan.Contains("7"))
            {
                donGia = 100000;
            }
            else if (loaiSan.Contains("11"))
            {
                donGia = 150000;
            }
            else
            {
                txtthanhtien.Text = "Vui lòng chọn Loại sân";
                return;
            }

            // Tính toán tiền
            try
            {
                TimeSpan batDau = TimeSpan.Parse(cboGioBD.Text);
                TimeSpan ketThuc = TimeSpan.Parse(cboGioKT.Text);

                if (ketThuc > batDau)
                {
                    double soGio = (ketThuc - batDau).TotalHours;
                    double tongTien = soGio * donGia;
                    txtthanhtien.Text = tongTien.ToString("N0") + " VNĐ";
                }
                else
                {
                    txtthanhtien.Text = "Giờ không hợp lệ";
                }
            }
            catch
            {
                txtthanhtien.Text = "Lỗi định dạng giờ";
            }
        }

        // ==========================================
        // 3. CÁC SỰ KIỆN TỰ ĐỘNG CẬP NHẬT GIÁ
        // ==========================================
        private void cboGioBD_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTienSan();
        }

        private void cboGioKT_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTienSan();
        }

        private void cboloaisan_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTienSan();
        }

        // ==========================================
        // 4. NÚT THANH TOÁN (Thêm mới)
        // ==========================================
        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtmakh1.Text) || string.IsNullOrWhiteSpace(txthoten1.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra Email và SDT (Giả sử tên control là textEmail và textSDT)
            string email = textEmail.Text.Trim();
            string sdt = textSDT.Text.Trim();

            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) || email.Length <= 10)
            {
                MessageBox.Show("Nhập sai Email, vui lòng nhập lại! (Định dạng: @gmail.com)", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textEmail.Focus();
                return;
            }

            if (sdt.Length != 10 || !sdt.StartsWith("0") || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Nhập sai Số điện thoại, vui lòng nhập lại! ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textSDT.Focus();
                return;
            }

            // Kiểm tra lỗi tiền/giờ
            if (txtthanhtien.Text == "" || txtthanhtien.Text == "Giờ không hợp lệ" || txtthanhtien.Text == "Lỗi định dạng giờ" || txtthanhtien.Text == "Vui lòng chọn Loại sân")
            {
                MessageBox.Show("Vui lòng kiểm tra lại Loại sân và Giờ đá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm vào bảng
            string maKH = txtmakh1.Text;
            string hoTen = txthoten1.Text;
            string loaiSan = cboloaisan.Text;
            DateTime ngayDa = dtpngayda.Value;
            string gioBatDau = cboGioBD.Text;
            string gioKetThuc = cboGioKT.Text;
            string thanhtien = txtthanhtien.Text;

            TimeSpan batDau = TimeSpan.Parse(gioBatDau);
            TimeSpan ketThuc = TimeSpan.Parse(gioKetThuc);
            double soGioDa = (ketThuc - batDau).TotalHours;

            MessageBox.Show($"Khách đá {soGioDa} giờ.\nTổng tiền là: {thanhtien}\n\nThanh toán và lưu thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dgvDanhSach.Rows.Add(
                maKH,
                hoTen,
                loaiSan,
                ngayDa.ToString("dd/MM/yyyy"),
                gioBatDau,
                gioKetThuc,
                thanhtien
            );
        }

        // ==========================================
        // 5. NÚT SỬA (Cập nhật dữ liệu)
        // ==========================================
        private void button2_Click(object sender, EventArgs e)
        {
            TinhTienSan();

            if (dgvDanhSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng dữ liệu dưới bảng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtmakh1.Text) || string.IsNullOrWhiteSpace(txthoten1.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra Email và SDT 
            string email = textEmail.Text.Trim();
            string sdt = textSDT.Text.Trim();

            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) || email.Length <= 10)
            {
                MessageBox.Show("Nhập sai Email, vui lòng nhập lại! (Định dạng: @gmail.com)", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textEmail.Focus();
                return;
            }

            if (sdt.Length != 10 || !sdt.StartsWith("0") || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Nhập sai Số điện thoại, vui lòng nhập lại! ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textSDT.Focus();
                return;
            }

            // Kiểm tra lỗi tiền/giờ
            if (txtthanhtien.Text == "" || txtthanhtien.Text == "Giờ không hợp lệ" || txtthanhtien.Text == "Lỗi định dạng giờ" || txtthanhtien.Text == "Vui lòng chọn Loại sân")
            {
                MessageBox.Show("Vui lòng kiểm tra lại Loại sân và Giờ đá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ghi đè dữ liệu
            DataGridViewRow row = dgvDanhSach.CurrentRow;

            row.Cells[0].Value = txtmakh1.Text;
            row.Cells[1].Value = txthoten1.Text;
            row.Cells[2].Value = cboloaisan.Text;
            row.Cells[3].Value = dtpngayda.Value.ToString("dd/MM/yyyy");
            row.Cells[4].Value = cboGioBD.Text;
            row.Cells[5].Value = cboGioKT.Text;
            row.Cells[6].Value = txtthanhtien.Text;

            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}