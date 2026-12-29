<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ThemSach.aspx.cs" Inherits="QLBanSach.ThemSach" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2>THÊM SÁCH MỚI</h2>
    <hr />
    <div class="w-100">

        <asp:Label ID="lblThongBao" runat="server" EnableViewState="false" />
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="alert alert-danger" HeaderText="Vui lòng kiểm tra lại:" />

        <div class="form-group">
            <label class="font-weight-bold">Tên sách</label>
            <asp:TextBox ID="txtTen" runat="server" MaxLength="255" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTen" runat="server" ControlToValidate="txtTen"
                ErrorMessage="Tên sách không được rỗng" Text="*" ForeColor="Red" />
        </div>
        <div class="form-group">
            <label class="font-weight-bold">Đơn giá</label>
            <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvDonGia" runat="server" ControlToValidate="txtDonGia"
                ErrorMessage="Đơn giá không được rỗng" Text="*" ForeColor="Red" Display="Dynamic" />
            <asp:CompareValidator ID="cvDonGia" runat="server" ControlToValidate="txtDonGia"
                Operator="GreaterThan" ValueToCompare="0" Type="Integer"
                ErrorMessage="Đơn giá phải là số nguyên lớn hơn 0" Text="*" ForeColor="Red" Display="Dynamic" />
        </div>
        <div class="form-group">
            <label class="font-weight-bold">Chủ đề</label>
            <asp:DropDownList ID="ddlChuDe" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="form-group">
            <label class="font-weight-bold">Ảnh bìa sách</label>
            <asp:FileUpload ID="FHinh" runat="server" CssClass="form-control-file" />
            <asp:RequiredFieldValidator ID="rfvHinh" runat="server" ControlToValidate="FHinh"
                ErrorMessage="Ảnh bìa không được bỏ trống" Text="*" ForeColor="Red" />
        </div>
        <div class="form-group">
            <label class="font-weight-bold">Khuyến mãi</label>
            <asp:CheckBox ID="chkKhuyenMai" runat="server" Checked="true" CssClass="form-check" />
        </div>
        <asp:Button ID="btXuLy" runat="server" Text="Lưu" CssClass="btn btn-success" OnClick="btXuLy_Click" />

    </div>
    <br />
</asp:Content>
