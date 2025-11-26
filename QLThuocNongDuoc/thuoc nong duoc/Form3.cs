using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thuoc_nong_duoc
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnin_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ form
            string maHD = txtma.Text;
            string ngayLap = dtpngaylap.Text;
            string tenThuoc = txttenthuoc.Text;
            int soLuong = int.Parse(txtsoluong.Text);
            decimal giaTien = decimal.Parse(txtgiatien.Text);
            decimal tongTien = soLuong * giaTien;

            // Tạo nội dung hóa đơn dạng chuỗi
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========== HÓA ĐƠN BÁN THUỐC ==========");
            sb.AppendLine($"Mã hóa đơn: {maHD}");
            sb.AppendLine($"Ngày lập: {ngayLap}");
            sb.AppendLine("---------------------------------------");
            sb.AppendLine($"Tên thuốc: {tenThuoc}");
            sb.AppendLine($"Số lượng : {soLuong}");
            sb.AppendLine($"Giá tiền : {giaTien:N0} VND");
            sb.AppendLine("---------------------------------------");
            sb.AppendLine($"TỔNG TIỀN: {tongTien:N0} VND");
            sb.AppendLine("=======================================");

            // Hiển thị hóa đơn trong MessageBox (minh họa in)
            MessageBox.Show(sb.ToString(), "In hóa đơn thành công");
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
