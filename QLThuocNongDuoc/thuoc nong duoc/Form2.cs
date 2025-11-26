using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace thuoc_nong_duoc
{
    
    public partial class Form2 : Form
    {
        KetNoi kn = new KetNoi();
        DataTable qlThuoc;
        public Form2()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            MessageBox.Show(kn == null ? "KN NULL" : "KN OK");
            qlThuoc = new DataTable();
            qlThuoc.Columns.Add("MaThuoc");
            qlThuoc.Columns.Add("TenThuoc");
            qlThuoc.Columns.Add("Loai");
            qlThuoc.Columns.Add("NhaCC");
            qlThuoc.Columns.Add("GiaBan");
            qlThuoc.Columns.Add("SoLuong");
            qlThuoc.Columns.Add("GiaNhap");
            qlThuoc.Columns.Add("NSX");
            qlThuoc.Columns.Add("HSD");

            dgvthuoc.DataSource = qlThuoc;

            // ====== Cài đặt giao diện bảng ======
            dgvthuoc.ReadOnly = false;
            dgvthuoc.AllowUserToAddRows = false;
            dgvthuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvthuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvthuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvthuoc.EnableHeadersVisualStyles = false;
            dgvthuoc.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;

            // ====== Dữ liệu mẫu ======
            qlThuoc.Rows.Add("T001", "Thuốc trừ sâu Suprathion", "Thuốc trừ sâu", "Công ty Bình Điền", "45000", "100", "38000", "2024-01-10", "2026-01-10");
            qlThuoc.Rows.Add("T002", "Thuốc trừ cỏ Glyphosate", "Thuốc trừ cỏ", "Công ty An Phát", "35000", "200", "29000", "2023-05-15", "2025-05-15");

            // ComboBox loại thuốc
            cboloaithuoc.Items.AddRange(new string[] { "Thuốc trừ sâu", "Thuốc trừ cỏ", "Phân bón", "Thuốc kích thích" });
            cbonhacungcap.Items.AddRange(new string[] { "Công ty Bình Điền-TP. Hồ Chí Minh" +
                "", "Công ty An Phát-Long An ", "Công ty Hóa Nông-Cần Thơ" +
                "" });
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtmathuoc.Focus();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (dgvthuoc.CurrentRow != null)
            {
                // Kiểm tra xem có ô nào đang được chọn không
                if (dgvthuoc.CurrentCell != null)
                {
                    // *** Quan trọng nhất: Bắt đầu chế độ chỉnh sửa cho ô hiện tại ***
                    dgvthuoc.BeginEdit(true);
                }
                else
                {
                    // Thông báo nếu không có ô nào được chọn
                    MessageBox.Show("Vui lòng chọn một ô (cell) để sửa.");
                }
            }

        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvthuoc.CurrentRow != null)
            {
                dgvthuoc.Rows.RemoveAt(dgvthuoc.CurrentRow.Index);
            }
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            if (txtmathuoc.Text == "" || txttenthuoc.Text == "")
            {
                // Kết thúc mọi thao tác chỉnh sửa đang diễn ra trên bảng
                dgvthuoc.EndEdit();

                //  Chấp nhận các thay đổi trong DataTable
                qlThuoc.AcceptChanges();
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            qlThuoc.Rows.Add(
                txtmathuoc.Text,
                txttenthuoc.Text,
                cboloaithuoc.Text,
                cbonhacungcap.Text,
                txtgiaban.Text,
                txtsoluong.Text,
                txtgianhap.Text,
                dtpnsx.Text,
                dtphsd.Text
            );

            string query = @"INSERT INTO thuoc 
            (ma_thuoc, ten_thuoc, MaLoai, nha_cung_cap, gia_ban, so_luong, gia_nhap, ngay_san_xuat, han_su_dung)
            VALUES (@MaThuoc, @TenThuoc, @MaLoai, @NCC, @GiaBan, @SoLuong, @GiaNhap, @NSX, @HSD)";

            try
            {
                kn.MoKetNoi();
                MySqlCommand cmd = new MySqlCommand(query, kn.GetConn());

                cmd.Parameters.AddWithValue("@MaThuoc", txtmathuoc.Text);
                cmd.Parameters.AddWithValue("@TenThuoc", txttenthuoc.Text);

                // CHUYỂN ComboBox sang ID của MySQL
                cmd.Parameters.AddWithValue("@MaLoai", cboloaithuoc.SelectedIndex + 1);
                cmd.Parameters.AddWithValue("@NCC", cbonhacungcap.SelectedIndex + 1);

                cmd.Parameters.AddWithValue("@GiaBan", txtgiaban.Text);
                cmd.Parameters.AddWithValue("@SoLuong", txtsoluong.Text);
                cmd.Parameters.AddWithValue("@GiaNhap", txtgianhap.Text);

                cmd.Parameters.AddWithValue("@NSX", dtpnsx.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@HSD", dtphsd.Value.ToString("yyyy-MM-dd"));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã lưu vào MySQL thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                kn.DongKetNoi();
            }

            ClearInputs();
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearInputs()
        {
            txtmathuoc.Clear();
            txttenthuoc.Clear();
            cboloaithuoc.SelectedIndex = -1;
            cbonhacungcap.SelectedIndex = -1;
            txtgiaban.Clear();
            txtgianhap.Clear();
            txtsoluong.Clear();
            dtpnsx.Value = DateTime.Now;
            dtphsd.Value = DateTime.Now;
        }

        //  NHẬN DỮ LIỆU TỪ FORM4 (CẬP NHẬT VÀO KHO)

        public void CapNhatThuoc(
            string ma, string ten, string loai, string nhaCC,
    string giaNhap, string nsx, string hsd, string soLuong)
        {
            // Chuyển đổi số lượng từ string sang int để tính toán
            if (!int.TryParse(soLuong, out int soLuongNhap) || soLuongNhap <= 0)
            {
                MessageBox.Show("Số lượng nhập không hợp lệ.", "Lỗi dữ liệu");
                return;
            }

            // 1. Tìm dòng thuốc đã tồn tại bằng MaThuoc
            DataRow foundRow = qlThuoc.AsEnumerable()
                                       .FirstOrDefault(row => row.Field<string>("MaThuoc") == ma);

            if (foundRow != null)
            {
                // 🔹 TRƯỜNG HỢP 1: THUỐC ĐÃ TỒN TẠI (Cập nhật số lượng và giá nhập)

                // Cập nhật tổng số lượng
                int soLuongHienTai;
                int.TryParse(foundRow["SoLuong"].ToString(), out soLuongHienTai);
                foundRow["SoLuong"] = (soLuongHienTai + soLuongNhap).ToString();

                // Cập nhật các thông tin nhập mới
                foundRow["GiaNhap"] = giaNhap;
                foundRow["NSX"] = nsx;
                foundRow["HSD"] = hsd;
            }
            else
            {
                // 🔹 TRƯỜNG HỢP 2: THUỐC MỚI (Thêm dòng mới)

                // Ghi chú: Vì Form4 không nhập Giá Bán, ta đặt tạm là 0 hoặc có thể tính toán
                string giaBanMacDinh = "0";

                qlThuoc.Rows.Add(
                    ma, ten, loai, nhaCC, giaBanMacDinh,
                    soLuong, giaNhap, nsx, hsd
                );
            }

            // Đảm bảo DataGridView được cập nhật hiển thị (nếu cần)
            dgvthuoc.Refresh();
        }

        private void btnnhaphang_Click(object sender, EventArgs e)
        {
            // Code mở Form4 và truyền tham chiếu đã đúng
            Form4 f4 = new Form4(this); // truyền Form2 hiện tại
            f4.ShowDialog();           // mở Form4 dạng hộp thoại
        }
    }
}

