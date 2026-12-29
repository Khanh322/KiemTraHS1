using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using QLBanSach.Models;

namespace QLBanSach
{
    public partial class QTSach : System.Web.UI.Page
    {
        private readonly SachDAO sachDAO = new SachDAO();

        // Lưu từ khoá đã tra cứu để giữ kết quả khi phân trang, sửa, xoá
        private string TuKhoa
        {
            get { return ViewState["TuKhoa"] as string ?? ""; }
            set { ViewState["TuKhoa"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                NapDuLieu();
        }

        private void NapDuLieu()
        {
            gvSach.DataSource = sachDAO.laySachTheoTen(TuKhoa);
            gvSach.DataBind();
        }

        // 850000 -> "850.000 đồng"
        protected string DinhDangGia(object gia)
        {
            return string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đồng", gia);
        }

        protected void btTraCuu_Click(object sender, EventArgs e)
        {
            TuKhoa = txtTen.Text.Trim();
            gvSach.PageIndex = 0;
            gvSach.EditIndex = -1;
            NapDuLieu();
        }

        protected void gvSach_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSach.PageIndex = e.NewPageIndex;
            gvSach.EditIndex = -1;
            NapDuLieu();
        }

        protected void gvSach_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSach.EditIndex = e.NewEditIndex;
            NapDuLieu();
        }

        protected void gvSach_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSach.EditIndex = -1;
            NapDuLieu();
        }

        protected void gvSach_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!Page.IsValid) return;

            GridViewRow row = gvSach.Rows[e.RowIndex];
            var sach = new Sach
            {
                MaSach = (int)gvSach.DataKeys[e.RowIndex].Value,
                TenSach = ((TextBox)row.FindControl("txtTenSua")).Text.Trim(),
                Dongia = int.Parse(((TextBox)row.FindControl("txtGiaSua")).Text),
                KhuyenMai = ((CheckBox)row.FindControl("chkSua")).Checked
            };
            sachDAO.Update(sach);

            gvSach.EditIndex = -1;
            NapDuLieu();
        }

        protected void gvSach_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            sachDAO.Delete(new Sach { MaSach = (int)gvSach.DataKeys[e.RowIndex].Value });
            gvSach.EditIndex = -1;
            NapDuLieu();
        }
    }
}