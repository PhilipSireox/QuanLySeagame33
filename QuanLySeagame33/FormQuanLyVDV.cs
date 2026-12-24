using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySeagame33
{
    public class FormQuanLyVDV : Form
    {
        private Label nhanTieuDe;
        private GroupBox khungThongTin;
        private Label nhanMaVDV;
        private Label nhanTenVDV;
        private Label nhanGioiTinh;
        private Label nhanQuocGia;
        private TextBox oMaVDV;
        private TextBox oTenVDV;
        private RadioButton nutNam;
        private RadioButton nutNu;
        private ComboBox hopQuocGia;
        private Button nutCapNhat;
        private Button nutXoa;
        private DataGridView luoiVDV;

        public FormQuanLyVDV()
        {
            KhoiTaoGiaoDien();
            TaiDanhSachVDV();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Quản lý vận động viên";
            Size = new Size(920, 480);
            StartPosition = FormStartPosition.CenterParent;

            nhanTieuDe = new Label();
            nhanTieuDe.Text = "Danh Sách Vận Động Viên";
            nhanTieuDe.ForeColor = Color.Red;
            nhanTieuDe.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            nhanTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            nhanTieuDe.Location = new Point(20, 12);
            nhanTieuDe.Size = new Size(865, 40);
            nhanTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            khungThongTin = new GroupBox();
            khungThongTin.Text = "Thông tin";
            khungThongTin.Location = new Point(20, 62);
            khungThongTin.Size = new Size(340, 355);
            khungThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            nhanMaVDV = new Label { Text = "Mã VĐV", Location = new Point(18, 40), Size = new Size(75, 25) };
            oMaVDV = new TextBox { Location = new Point(100, 37), Size = new Size(215, 25), MaxLength = 10 };

            nhanTenVDV = new Label { Text = "Tên VĐV", Location = new Point(18, 85), Size = new Size(75, 25) };
            oTenVDV = new TextBox { Location = new Point(100, 82), Size = new Size(215, 25), MaxLength = 100 };

            nhanGioiTinh = new Label { Text = "Giới tính", Location = new Point(18, 132), Size = new Size(75, 25) };
            nutNam = new RadioButton { Text = "Nam", Location = new Point(100, 130), Size = new Size(70, 25) };
            nutNu = new RadioButton { Text = "Nữ", Location = new Point(180, 130), Size = new Size(70, 25), Checked = true };

            nhanQuocGia = new Label { Text = "Quốc gia", Location = new Point(18, 178), Size = new Size(75, 25) };
            hopQuocGia = new ComboBox
            {
                Location = new Point(100, 175),
                Size = new Size(215, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (string quocGia in DuLieu.DanhSachQuocGia)
            {
                hopQuocGia.Items.Add(quocGia);
            }
            if (hopQuocGia.Items.Count > 0)
            {
                hopQuocGia.SelectedIndex = 0;
            }

            nutCapNhat = new Button { Text = "Cập nhật", Location = new Point(55, 240), Size = new Size(105, 34) };
            nutCapNhat.Click += NutCapNhat_Click;

            nutXoa = new Button { Text = "Xóa", Location = new Point(180, 240), Size = new Size(105, 34) };
            nutXoa.Click += NutXoa_Click;

            khungThongTin.Controls.AddRange(new Control[]
            {
                nhanMaVDV, oMaVDV,
                nhanTenVDV, oTenVDV,
                nhanGioiTinh, nutNam, nutNu,
                nhanQuocGia, hopQuocGia,
                nutCapNhat, nutXoa
            });

            luoiVDV = new DataGridView();
            luoiVDV.Location = new Point(378, 70);
            luoiVDV.Size = new Size(507, 347);
            luoiVDV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            luoiVDV.AllowUserToAddRows = false;
            luoiVDV.AllowUserToDeleteRows = false;
            luoiVDV.ReadOnly = true;
            luoiVDV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoiVDV.MultiSelect = false;
            luoiVDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            luoiVDV.CellClick += LuoiVDV_CellClick;

            Controls.AddRange(new Control[]
            {
                nhanTieuDe,
                khungThongTin,
                luoiVDV
            });
        }

        private void TaiDanhSachVDV()
        {
            string sql = @"
                SELECT
                    MaVDV AS [Mã VĐV],
                    TenVDV AS [Họ tên],
                    CASE WHEN GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
                    QuocGia AS [Quốc gia]
                FROM VanDongVien
                ORDER BY MaVDV";

            try
            {
                luoiVDV.DataSource = DuLieu.LayBang(sql);
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi tải danh sách vận động viên: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LuoiVDV_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow dong = luoiVDV.Rows[e.RowIndex];
            oMaVDV.Text = dong.Cells["Mã VĐV"].Value?.ToString() ?? "";
            oTenVDV.Text = dong.Cells["Họ tên"].Value?.ToString() ?? "";

            string gioiTinh = dong.Cells["Giới tính"].Value?.ToString() ?? "Nữ";
            if (gioiTinh == "Nam")
            {
                nutNam.Checked = true;
            }
            else
            {
                nutNu.Checked = true;
            }

            string quocGia = dong.Cells["Quốc gia"].Value?.ToString() ?? "";
            hopQuocGia.SelectedItem = quocGia;
        }

        private void NutCapNhat_Click(object? sender, EventArgs e)
        {
            string maVDV = oMaVDV.Text.Trim();
            string tenVDV = oTenVDV.Text.Trim();

            if (string.IsNullOrEmpty(maVDV))
            {
                MessageBox.Show("Mã VĐV không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oMaVDV.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tenVDV))
            {
                MessageBox.Show("Tên VĐV không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oTenVDV.Focus();
                return;
            }

            if (hopQuocGia.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn quốc gia", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool gioiTinhNam = nutNam.Checked;
            string quocGia = hopQuocGia.SelectedItem.ToString() ?? "";

            try
            {
                int tonTai = Convert.ToInt32(DuLieu.LayGiaTriDon(
                    "SELECT COUNT(*) FROM VanDongVien WHERE MaVDV = @MaVDV",
                    new SqlParameter("@MaVDV", maVDV)));

                if (tonTai == 0)
                {
                    DuLieu.ThucThi(
                        "INSERT INTO VanDongVien (MaVDV, TenVDV, GioiTinh, QuocGia) VALUES (@MaVDV, @TenVDV, @GioiTinh, @QuocGia)",
                        new SqlParameter("@MaVDV", maVDV),
                        new SqlParameter("@TenVDV", tenVDV),
                        new SqlParameter("@GioiTinh", gioiTinhNam),
                        new SqlParameter("@QuocGia", quocGia));
                }
                else
                {
                    DuLieu.ThucThi(
                        "UPDATE VanDongVien SET TenVDV = @TenVDV, GioiTinh = @GioiTinh, QuocGia = @QuocGia WHERE MaVDV = @MaVDV",
                        new SqlParameter("@MaVDV", maVDV),
                        new SqlParameter("@TenVDV", tenVDV),
                        new SqlParameter("@GioiTinh", gioiTinhNam),
                        new SqlParameter("@QuocGia", quocGia));
                }

                MessageBox.Show("cập nhật vận động viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachVDV();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi cập nhật vận động viên: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NutXoa_Click(object? sender, EventArgs e)
        {
            string maVDV = oMaVDV.Text.Trim();
            if (string.IsNullOrEmpty(maVDV))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Mã VĐV cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oMaVDV.Focus();
                return;
            }

            try
            {
                int tonTai = Convert.ToInt32(DuLieu.LayGiaTriDon(
                    "SELECT COUNT(*) FROM VanDongVien WHERE MaVDV = @MaVDV",
                    new SqlParameter("@MaVDV", maVDV)));

                if (tonTai == 0)
                {
                    MessageBox.Show("Không tìm thấy vận động viên có mã này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int soHuyChuong = Convert.ToInt32(DuLieu.LayGiaTriDon(
                    "SELECT COUNT(*) FROM HuyChuong WHERE MaVDV = @MaVDV",
                    new SqlParameter("@MaVDV", maVDV)));

                if (soHuyChuong > 0)
                {
                    DialogResult xacNhan = MessageBox.Show(
                        "Vận động viên này đã có huy chương. Bạn có chắc chắn muốn xóa vận động viên cùng dữ liệu huy chương liên quan không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (xacNhan != DialogResult.Yes)
                    {
                        return;
                    }

                    DuLieu.ThucThi(
                        "DELETE FROM HuyChuong WHERE MaVDV = @MaVDV",
                        new SqlParameter("@MaVDV", maVDV));
                }

                DuLieu.ThucThi(
                    "DELETE FROM VanDongVien WHERE MaVDV = @MaVDV",
                    new SqlParameter("@MaVDV", maVDV));

                MessageBox.Show("Xóa vận động viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachVDV();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi xóa vận động viên: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiNhapLieu()
        {
            oMaVDV.Clear();
            oTenVDV.Clear();
            nutNu.Checked = true;
            if (hopQuocGia.Items.Count > 0)
            {
                hopQuocGia.SelectedIndex = 0;
            }
        }
    }
}
