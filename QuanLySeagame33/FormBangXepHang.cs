using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySeagame33
{
    public class FormBangXepHang : Form
    {
        private MenuStrip thanhMenu;
        private ToolStripMenuItem mucChucNang;
        private ToolStripMenuItem mucThemNoiDung;
        private ToolStripMenuItem mucQuanLyVDV;
        private ToolStripMenuItem mucGhiNhanHuyChuong;
        private Label nhanTieuDe;
        private DataGridView luoiXepHang;

        public FormBangXepHang()
        {
            KhoiTaoGiaoDien();
            TaiBangTongSap();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Bảng xếp hạng";
            Size = new Size(800, 540);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            thanhMenu = new MenuStrip();
            mucChucNang = new ToolStripMenuItem("Chức năng");

            mucThemNoiDung = new ToolStripMenuItem("Thêm nội dung thi đấu");
            mucThemNoiDung.ShortcutKeys = Keys.F1;
            mucThemNoiDung.Click += MucThemNoiDung_Click;

            mucQuanLyVDV = new ToolStripMenuItem("Quản lý vận động viên");
            mucQuanLyVDV.ShortcutKeys = Keys.F2;
            mucQuanLyVDV.Click += MucQuanLyVDV_Click;

            mucGhiNhanHuyChuong = new ToolStripMenuItem("Ghi nhận huy chương");
            mucGhiNhanHuyChuong.ShortcutKeys = Keys.F3;
            mucGhiNhanHuyChuong.Click += MucGhiNhanHuyChuong_Click;

            mucChucNang.DropDownItems.AddRange(new ToolStripItem[]
            {
                mucThemNoiDung,
                mucQuanLyVDV,
                mucGhiNhanHuyChuong
            });

            thanhMenu.Items.Add(mucChucNang);
            MainMenuStrip = thanhMenu;

            nhanTieuDe = new Label();
            nhanTieuDe.Text = "Bảng tổng sắp Huy Chương";
            nhanTieuDe.ForeColor = Color.Red;
            nhanTieuDe.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            nhanTieuDe.AutoSize = false;
            nhanTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            nhanTieuDe.Location = new Point(20, 40);
            nhanTieuDe.Size = new Size(745, 45);
            nhanTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            luoiXepHang = new DataGridView();
            luoiXepHang.Location = new Point(20, 95);
            luoiXepHang.Size = new Size(745, 385);
            luoiXepHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            luoiXepHang.AllowUserToAddRows = false;
            luoiXepHang.AllowUserToDeleteRows = false;
            luoiXepHang.ReadOnly = true;
            luoiXepHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoiXepHang.MultiSelect = false;
            luoiXepHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(thanhMenu);
            Controls.Add(nhanTieuDe);
            Controls.Add(luoiXepHang);
        }

        private void TaiBangTongSap()
        {
            string sql = @"
                SELECT
                    v.QuocGia,
                    SUM(CASE WHEN h.LoaiHuyChuong = N'Vàng' THEN 1 ELSE 0 END) AS Vang,
                    SUM(CASE WHEN h.LoaiHuyChuong = N'Bạc' THEN 1 ELSE 0 END) AS Bac,
                    SUM(CASE WHEN h.LoaiHuyChuong = N'Đồng' THEN 1 ELSE 0 END) AS Dong
                FROM VanDongVien v
                INNER JOIN HuyChuong h ON v.MaVDV = h.MaVDV
                GROUP BY v.QuocGia";

            Dictionary<string, (int Vang, int Bac, int Dong)> thongKe = DuLieu.DanhSachQuocGia
                .ToDictionary(q => q, q => (0, 0, 0));

            try
            {
                DataTable bangCSDL = DuLieu.LayBang(sql);
                foreach (DataRow dong in bangCSDL.Rows)
                {
                    string quocGia = dong["QuocGia"].ToString() ?? "";
                    if (thongKe.ContainsKey(quocGia))
                    {
                        thongKe[quocGia] = (
                            Convert.ToInt32(dong["Vang"]),
                            Convert.ToInt32(dong["Bac"]),
                            Convert.ToInt32(dong["Dong"])
                        );
                    }
                }
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể kết nối CSDL: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            var danhSachSapXep = DuLieu.DanhSachQuocGia
                .Select((quocGia, thuTu) => new
                {
                    QuocGia = quocGia,
                    ThuTu = thuTu,
                    Vang = thongKe[quocGia].Vang,
                    Bac = thongKe[quocGia].Bac,
                    Dong = thongKe[quocGia].Dong,
                    Tong = thongKe[quocGia].Vang + thongKe[quocGia].Bac + thongKe[quocGia].Dong
                })
                .OrderByDescending(x => x.Vang)
                .ThenByDescending(x => x.Bac)
                .ThenByDescending(x => x.Dong)
                .ThenBy(x => x.ThuTu)
                .ToList();

            DataTable bangHienThi = new DataTable();
            bangHienThi.Columns.Add("Hạng", typeof(int));
            bangHienThi.Columns.Add("Quốc gia", typeof(string));
            bangHienThi.Columns.Add("Vàng", typeof(int));
            bangHienThi.Columns.Add("Bạc", typeof(int));
            bangHienThi.Columns.Add("Đồng", typeof(int));
            bangHienThi.Columns.Add("Tổng", typeof(int));

            int hangHienTai = 1;
            for (int i = 0; i < danhSachSapXep.Count; i++)
            {
                var dong = danhSachSapXep[i];
                if (i > 0)
                {
                    var dongTruoc = danhSachSapXep[i - 1];
                    if (dong.Vang != dongTruoc.Vang || dong.Bac != dongTruoc.Bac || dong.Dong != dongTruoc.Dong)
                    {
                        hangHienTai = i + 1;
                    }
                }
                bangHienThi.Rows.Add(hangHienTai, dong.QuocGia, dong.Vang, dong.Bac, dong.Dong, dong.Tong);
            }

            luoiXepHang.DataSource = bangHienThi;
        }

        private void MucThemNoiDung_Click(object? sender, EventArgs e)
        {
            using (FormThemNoiDung form = new FormThemNoiDung())
            {
                form.ShowDialog(this);
            }
            TaiBangTongSap();
        }

        private void MucQuanLyVDV_Click(object? sender, EventArgs e)
        {
            using (FormQuanLyVDV form = new FormQuanLyVDV())
            {
                form.ShowDialog(this);
            }
            TaiBangTongSap();
        }

        private void MucGhiNhanHuyChuong_Click(object? sender, EventArgs e)
        {
            using (FormGhiNhanHuyChuong form = new FormGhiNhanHuyChuong())
            {
                form.ShowDialog(this);
            }
            TaiBangTongSap();
        }
    }
}
