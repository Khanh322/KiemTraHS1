using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using QLBanSach.Models;

namespace QLBanSach
{
    public partial class ThemSach : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlChuDe.DataSource = new ChuDeDAO().getAll();
                ddlChuDe.DataTextField = "TenCD";
                ddlChuDe.DataValueField = "MaCD";
                ddlChuDe.DataBind();
            }
        }

        protected void btXuLy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string duoi = Path.GetExtension(FHinh.FileName).ToLower();
            if (!FHinh.HasFile || (duoi != ".jpg" && duoi != ".jpeg" && duoi != ".png" && duoi != ".gif"))
            {
                ThongBao("Thêm mới thất bại: ảnh bìa phải là tập tin jpg, jpeg, png hoặc gif.", false);
                return;
            }

            string duongDan = null;
            try
            {
                string thuMuc = Server.MapPath("~/Bia_sach/");
                string tenFile = Path.GetFileName(FHinh.FileName);
                // Tránh ghi đè ảnh đã có
                if (File.Exists(Path.Combine(thuMuc, tenFile)))
                    tenFile = Guid.NewGuid().ToString("N") + duoi;

                duongDan = Path.Combine(thuMuc, tenFile);
                FHinh.SaveAs(duongDan);

                var sach = new Sach
                {
                    TenSach = txtTen.Text.Trim(),
                    Dongia = int.Parse(txtDonGia.Text),
                    MaCD = int.Parse(ddlChuDe.SelectedValue),
                    Hinh = tenFile,
                    KhuyenMai = chkKhuyenMai.Checked,
                    NgayCapNhat = DateTime.Now
                };
                if (new SachDAO().Insert(sach) > 0)
                {
                    ThongBao("Thêm mới thành công!", true);
                    txtTen.Text = "";
                    txtDonGia.Text = "";
                }
                else
                {
                    File.Delete(duongDan);
                    ThongBao("Thêm mới thất bại!", false);
                }
            }
            catch (Exception ex)
            {
                if (duongDan != null && File.Exists(duongDan))
                    File.Delete(duongDan);
                ThongBao("Thêm mới thất bại: " + Server.HtmlEncode(ex.Message), false);
            }
        }

        private void ThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.CssClass = "d-block alert " + (thanhCong ? "alert-success" : "alert-danger");
            lblThongBao.Text = noiDung;
        }
    }
}