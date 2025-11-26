using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thuoc_nong_duoc
{
    public partial class Form4 : Form
    {
        // 🔹 Biến để lưu tham chiếu đến Form2 (kho thuốc)
        private Form2 formKho;
        // 🔹 Constructor khi mở Form4 từ Form2
        public Form4(Form2 f2)
        {
            InitializeComponent();
            formKho = f2; // Gán Form2 hiện tại vào biến này
        }
        public Form4()
        {
            InitializeComponent();
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ các ô nhập
            string maThuoc = txtmathuoc.Text;
            string tenThuoc = txttenthuoc.Text;
            string nhaCC = cbonhacc.Text;
            string loai = cboloai.Text; // Lấy loại thuốc từ ComboBox cboloai
            string giaNhap = txtgianhap.Text;
            string nsx = dtpNSX.Text;
            string hsd = dtpHSD.Text;
            string soLuong = txtsoluong.Text;

            // Kiểm tra xem formKho có hợp lệ không
            if (formKho != null)
            {
                // 🚨 SỬA LỖI THỨ TỰ THAM SỐ: Đổi vị trí 'nhaCC' và 'loai' để khớp với Form2
                formKho.CapNhatThuoc(maThuoc, tenThuoc, loai, nhaCC, giaNhap, nsx, hsd, soLuong);

                MessageBox.Show("Đã cập nhật thuốc vào kho thành công!", "Thông báo");
                this.Close(); // Đóng Form4 sau khi thêm xong
            }
            else
            {
                MessageBox.Show("Lỗi: Form kho thuốc chưa được khởi tạo!", "Thông báo");
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // 🔹 Thêm danh sách nhà cung cấp mẫu
            cbonhacc.Items.Add("Công ty  Bình Điền");
            cbonhacc.Items.Add("Công ty An Phát");
            cbonhacc.Items.Add("Công ty Hóa Nông "); 
            

            // 🔹 Tùy chọn: hiển thị sẵn dòng đầu tiên
            cbonhacc.SelectedIndex = 0;

            // 🔹 Nếu bạn có combobox loại thuốc, thêm tương tự
            cboloai.Items.Add("Thuốc trừ sâu");
            cboloai.Items.Add("Thuốc trừ cỏ");
            cboloai.Items.Add("Phân bón");
            cboloai.Items.Add("Thuốc kích thích");
            cboloai.SelectedIndex = 0;


            string maThuoc = txtmathuoc.Text;
            string tenThuoc = txttenthuoc.Text;
            string loai = cboloai.Text;
            string nhaCC = cbonhacc.Text;
            
            // Parse giá nhập
            if (!decimal.TryParse(txtgianhap.Text.Trim(), out decimal giaNhap))
            {
                MessageBox.Show("Giá nhập không hợp lệ. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Parse số lượng
            if (!int.TryParse(txtsoluong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ngày nhập lấy thời gian hiện tại (hoặc từ control nếu bạn có DateTimePicker)
            DateTime ngayNhap = DateTime.Now; // hoặc: dtpNgayNhap.Value;

            // Tạo mã đơn nhập
            string maDonNhap = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

            // Mở form hóa đơn nhập
            Form5 hoaDon = new Form5();
            hoaDon.ShowDialog();
        }
    }
}

