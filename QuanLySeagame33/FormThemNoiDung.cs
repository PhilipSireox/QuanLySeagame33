using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySeagame33
{
    public class FormThemNoiDung : Form
    {
        private Label nhanTieuDe;
        private Label nhanTenNoiDung;
        private Label nhanMonThi;
        private TextBox oTenNoiDung;
        private TextBox oMonThi;
        private Button nutThemMoi;

        public FormThemNoiDung()
        {
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Thêm mới nội dung thi đấu";
            Size = new Size(420, 250);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            nhanTieuDe = new Label();
            nhanTieuDe.Text = "Nội dung thi đấu";
            nhanTieuDe.ForeColor = Color.Red;
            nhanTieuDe.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            nhanTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            nhanTieuDe.Location = new Point(20, 15);
            nhanTieuDe.Size = new Size(365, 35);

            nhanTenNoiDung = new Label();
            nhanTenNoiDung.Text = "Tên nội dung";
            nhanTenNoiDung.Location = new Point(30, 72);
            nhanTenNoiDung.Size = new Size(100, 25);

            oTenNoiDung = new TextBox();
            oTenNoiDung.Location = new Point(135, 69);
            oTenNoiDung.Size = new Size(235, 25);
            oTenNoiDung.MaxLength = 100;

            nhanMonThi = new Label();
            nhanMonThi.Text = "Môn thi";
            nhanMonThi.Location = new Point(30, 112);
            nhanMonThi.Size = new Size(100, 25);

            oMonThi = new TextBox();
            oMonThi.Location = new Point(135, 109);
            oMonThi.Size = new Size(235, 25);
            oMonThi.MaxLength = 50;

            nutThemMoi = new Button();
            nutThemMoi.Text = "Thêm mới";
            nutThemMoi.Location = new Point(155, 155);
            nutThemMoi.Size = new Size(110, 34);
            nutThemMoi.Click += NutThemMoi_Click;

            Controls.AddRange(new Control[]
            {
                nhanTieuDe,
                nhanTenNoiDung,
                oTenNoiDung,
                nhanMonThi,
                oMonThi,
                nutThemMoi
            });
        }

        private void NutThemMoi_Click(object? sender, EventArgs e)
        {
            string tenNoiDung = oTenNoiDung.Text.Trim();
            string monThi = oMonThi.Text.Trim();

            if (string.IsNullOrEmpty(tenNoiDung))
            {
                MessageBox.Show("Tên nội dung không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oTenNoiDung.Focus();
                return;
            }

            try
            {
                string sql = "INSERT INTO NoiDungThiDau (TenNoiDung, MonThi) VALUES (@TenNoiDung, @MonThi)";
                object giaTriMonThi = string.IsNullOrEmpty(monThi) ? DBNull.Value : monThi;

                DuLieu.ThucThi(sql,
                    new SqlParameter("@TenNoiDung", tenNoiDung),
                    new SqlParameter("@MonThi", giaTriMonThi));

                MessageBox.Show("Thêm mới nội dung thi đấu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi thêm nội dung thi đấu: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
