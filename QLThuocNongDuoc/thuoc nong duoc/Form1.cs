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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Thêm các lựa chọn form trong ComboBox
            cbochon.Items.Add("Quản lý thuốc");
            cbochon.Items.Add("Hóa đơn bán thuốc");
            cbochon.Items.Add("Hóa đơn nhập hàng");
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            string user = txtnhap.Text.Trim();
            string pass = txtmatkhau.Text.Trim();
            string formChon = cbochon.SelectedItem?.ToString();

            // Kiểm tra nhập đầy đủ
            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            // Xác thực đơn giản
            if (user == "admin" && pass == "123")
            {
                // Mở form tương ứng với lựa chọn
                if (formChon == "Quản lý thuốc")
                {
                    Form2 f2 = new Form2();
                    f2.Show();
                }
                else if (formChon == "Hóa đơn bán thuốc")
                {
                    Form3 f3 = new Form3();
                    f3.Show();
                }
                else if (formChon == "Hóa đơn nhập hàng")
                {
                    Form4 f4 = new Form4();
                    f4.Show();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn Form muốn đăng nhập!");
                }
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            txtnhap.Clear();
            txtmatkhau.Clear();
            cbochon.SelectedIndex = -1;
        }
    }
}
