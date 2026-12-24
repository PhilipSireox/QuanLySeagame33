using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySeagame33
{
    public class FormGhiNhanHuyChuong : Form
    {
        private Label nhanTieuDe;
        private GroupBox khungGhiNhan;
        private Label nhanVDV;
        private Label nhanQuocGia;
        private Label nhanNoiDung;
        private Label nhanMonThi;
        private Label nhanHuyChuong;
        private ComboBox hopVDV;
        private TextBox oQuocGia;
        private ComboBox hopNoiDung;
        private TextBox oMonThi;
        private ComboBox hopHuyChuong;
        private Button nutThemMoi;

        public FormGhiNhanHuyChuong()
        {
            KhoiTaoGiaoDien();
            TaiDuLieuComboBox();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Ghi nhận huy chương";
            Size = new Size(650, 325);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            nhanTieuDe = new Label();
            nhanTieuDe.Text = "Thành tích Huy Chương";
            nhanTieuDe.ForeColor = Color.Red;
            nhanTieuDe.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            nhanTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            nhanTieuDe.Location = new Point(20, 12);
            nhanTieuDe.Size = new Size(595, 36);

            khungGhiNhan = new GroupBox();
            khungGhiNhan.Text = "Ghi nhận huy chương";
            khungGhiNhan.Location = new Point(20, 56);
            khungGhiNhan.Size = new Size(595, 165);

            nhanVDV = new Label { Text = "Vận động viên", Location = new Point(20, 34), Size = new Size(110, 25) };
            hopVDV = new ComboBox
            {
                Location = new Point(135, 31),
                Size = new Size(215, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            hopVDV.SelectedIndexChanged += HopVDV_SelectedIndexChanged;

            nhanQuocGia = new Label { Text = "Quốc tịch", Location = new Point(370, 34), Size = new Size(70, 25) };
            oQuocGia = new TextBox
            {
                Location = new Point(445, 31),
                Size = new Size(130, 25),
                ReadOnly = true
            };

            nhanNoiDung = new Label { Text = "Nội dung thi đấu", Location = new Point(20, 76), Size = new Size(110, 25) };
            hopNoiDung = new ComboBox
            {
                Location = new Point(135, 73),
                Size = new Size(215, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            hopNoiDung.SelectedIndexChanged += HopNoiDung_SelectedIndexChanged;

            nhanMonThi = new Label { Text = "Môn thi", Location = new Point(370, 76), Size = new Size(70, 25) };
            oMonThi = new TextBox
            {
                Location = new Point(445, 73),
                Size = new Size(130, 25),
                ReadOnly = true
            };

            nhanHuyChuong = new Label { Text = "Huy Chương", Location = new Point(20, 118), Size = new Size(110, 25) };
            hopHuyChuong = new ComboBox
            {
                Location = new Point(135, 115),
                Size = new Size(215, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            hopHuyChuong.Items.AddRange(new object[] { "Vàng", "Bạc", "Đồng" });
            hopHuyChuong.SelectedIndex = 0;

            khungGhiNhan.Controls.AddRange(new Control[]
            {
                nhanVDV, hopVDV, nhanQuocGia, oQuocGia,
                nhanNoiDung, hopNoiDung, nhanMonThi, oMonThi,
                nhanHuyChuong, hopHuyChuong
            });

            nutThemMoi = new Button();
            nutThemMoi.Text = "Thêm mới";
            nutThemMoi.Location = new Point(255, 232);
            nutThemMoi.Size = new Size(125, 36);
            nutThemMoi.Click += NutThemMoi_Click;

            Controls.AddRange(new Control[]
            {
                nhanTieuDe,
                khungGhiNhan,
                nutThemMoi
            });
        }

        private void TaiDuLieuComboBox()
        {
            try
            {
                DataTable bangVDV = DuLieu.LayBang("SELECT MaVDV, TenVDV, QuocGia FROM VanDongVien ORDER BY TenVDV");
                hopVDV.DataSource = bangVDV;
                hopVDV.DisplayMember = "TenVDV";
                hopVDV.ValueMember = "MaVDV";

                DataTable bangNoiDung = DuLieu.LayBang("SELECT MaNoiDung, TenNoiDung, MonThi FROM NoiDungThiDau ORDER BY TenNoiDung");
                hopNoiDung.DataSource = bangNoiDung;
                hopNoiDung.DisplayMember = "TenNoiDung";
                hopNoiDung.ValueMember = "MaNoiDung";

                CapNhatQuocGia();
                CapNhatMonThi();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HopVDV_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatQuocGia();
        }

        private void HopNoiDung_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatMonThi();
        }

        private void CapNhatQuocGia()
        {
            if (hopVDV.SelectedItem is DataRowView dong)
            {
                oQuocGia.Text = dong["QuocGia"] == DBNull.Value ? "" : dong["QuocGia"].ToString() ?? "";
            }
            else
            {
                oQuocGia.Clear();
            }
        }

        private void CapNhatMonThi()
        {
            if (hopNoiDung.SelectedItem is DataRowView dong)
            {
                oMonThi.Text = dong["MonThi"] == DBNull.Value ? "" : dong["MonThi"].ToString() ?? "";
            }
            else
            {
                oMonThi.Clear();
            }
        }

        private void NutThemMoi_Click(object? sender, EventArgs e)
        {
            if (hopVDV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vận động viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (hopNoiDung.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nội dung thi đấu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (hopHuyChuong.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại huy chương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maVDV = hopVDV.SelectedValue.ToString() ?? "";
            int maNoiDung = Convert.ToInt32(hopNoiDung.SelectedValue);
            string loaiHuyChuong = hopHuyChuong.SelectedItem.ToString() ?? "";

            try
            {
                int daCoHuyChuong = Convert.ToInt32(DuLieu.LayGiaTriDon(
                    "SELECT COUNT(*) FROM HuyChuong WHERE MaVDV = @MaVDV AND MaNoiDung = @MaNoiDung",
                    new SqlParameter("@MaVDV", maVDV),
                    new SqlParameter("@MaNoiDung", maNoiDung)));

                if (daCoHuyChuong > 0)
                {
                    MessageBox.Show(
                        "Mỗi vận động viên chỉ có thể giành được 1 loại huy chương ở 1 nội dung thi đấu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DuLieu.ThucThi(
                    "INSERT INTO HuyChuong (MaVDV, MaNoiDung, LoaiHuyChuong) VALUES (@MaVDV, @MaNoiDung, @LoaiHuyChuong)",
                    new SqlParameter("@MaVDV", maVDV),
                    new SqlParameter("@MaNoiDung", maNoiDung),
                    new SqlParameter("@LoaiHuyChuong", loaiHuyChuong));

                MessageBox.Show("Ghi nhận huy chương thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Lỗi khi ghi nhận huy chương: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
