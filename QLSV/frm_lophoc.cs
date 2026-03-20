using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLSV
{
    public partial class frm_lophoc : Form
    {
       // Khởi tạo context kết nối CSDL đã có trong project 
        private DataClasses1DataContext db = new DataClasses1DataContext();

        public frm_lophoc()
        {
            InitializeComponent();
        }

        private void frm_lophoc_Load(object sender, EventArgs e)
        {
            LoadComboBoxLop();
        }

        // 1. Logic Hiển thị dữ liệu
        private void LoadComboBoxLop()
        {
            cbo_Lop.DataSource = db.tbl_lophocs.ToList();
            cbo_Lop.DisplayMember = "tenlop"; // Hiển thị tên lớp
            cbo_Lop.ValueMember = "malop";    // Giá trị ngầm là mã lớp

            // Sự kiện khi thay đổi lớp trên ComboBox thì tự load SV
            cbo_Lop.SelectedIndexChanged += (s, ev) => LoadSinhVienTheoLop();
        }
        private void LoadSinhVienTheoLop()
        {
            if (cbo_Lop.SelectedValue == null) return;

            string maLop = cbo_Lop.SelectedValue.ToString();
            var dsSV = db.tbl_sinhviens
                         .Where(sv => sv.malop == maLop)
                         .ToList();

            dgvLop.DataSource = dsSV;
            FormatGrid();
        }

        // 2. Logic Thêm Lớp mới
        /*private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLop.Text)) return;

            // Kiểm tra trùng mã
            if (db.tbl_lophocs.Any(l => l.malop == txtMaLop.Text.Trim()))
            {
                MessageBox.Show("Mã lớp đã tồn tại!");
                return;
            }

            tbl_lophoc moi = new tbl_lophoc
            {
                *//*malop = txtMaLop.Text.Trim(),*//*
                tenlop = txtTenLop.Text.Trim()
            };

            db.tbl_lophocs.InsertOnSubmit(moi);
            db.SubmitChanges();
            LoadData();
            ClearInput();
        }*/

        // 3. Logic Tìm kiếm theo mã lớp (Cuộn tìm)
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = cbo_Lop.Text.Trim().ToLower();

            // Tìm kiếm trên toàn bộ bảng sinh viên dựa theo yêu cầu của bạn
            var ketQua = db.tbl_sinhviens
                           .Where(sv => sv.id.Contains(tuKhoa) ||
                                        sv.hoten.ToLower().Contains(tuKhoa) ||
                                        sv.malop.Contains(tuKhoa))
                           .ToList();

            dgvLop.DataSource = ketQua;

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên nào khớp với từ khóa!");
            }
        }
        private void FormatGrid()
        {
            if (dgvLop.Columns["id"] != null) dgvLop.Columns["id"].HeaderText = "MSSV";
            if (dgvLop.Columns["hoten"] != null) dgvLop.Columns["hoten"].HeaderText = "Họ Tên";
            if (dgvLop.Columns["malop"] != null) dgvLop.Columns["malop"].HeaderText = "Mã Lớp";
        }

        // 4. Logic Xóa lớp
        /*private void btnXoa_Click(object sender, EventArgs e)
        {
            var ma = txtMaLop.Text.Trim();
            var lop = db.tbl_lophocs.FirstOrDefault(l => l.malop == ma);
            if (lop != null)
            {
                // Kiểm tra xem có sinh viên nào đang thuộc lớp này không để tránh lỗi khóa ngoại
                if (db.tbl_sinhviens.Any(s => s.malop == ma)) 
                {
                    MessageBox.Show("Không thể xóa lớp đang có sinh viên!");
                    return;
                }
                db.tbl_lophocs.DeleteOnSubmit(lop);
                db.SubmitChanges();
                LoadData();
            }
        }*/

        private void ClearInput()
        {
            /*txt_MaLop.Clear();
*//*            txtTenLop.Clear();*//*
            txt_MaLop.Focus();*/
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}