<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTSach.aspx.cs" Inherits="QLBanSach.QTSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
     <h2>TRANG QUẢN TRỊ SÁCH</h2>
     <hr />   
     <asp:Panel ID="pnTim" runat="server" DefaultButton="btTraCuu" CssClass="row mb-2">
         <div class="col-md-8">
              <div class="form-inline">
                   Tựa sách <asp:TextBox ID="txtTen" runat="server" placeholder="Nhập tựa sách cần tìm" CssClass="form-control ml-2" Width="300"></asp:TextBox>
                  <asp:Button ID="btTraCuu" runat="server" Text="Tra cứu" CssClass="btn btn-info ml-2" CausesValidation="false" OnClick="btTraCuu_Click" />
              </div>
         </div>
        <div class="col-md-4 text-right">
             <a href="ThemSach.aspx" class="btn btn-success">Thêm sách mới</a>
        </div>
    </asp:Panel>

    <asp:ValidationSummary ID="vsSua" runat="server" ValidationGroup="sua" CssClass="alert alert-danger" />

    <asp:GridView ID="gvSach" runat="server" CssClass="table table-bordered"
        AutoGenerateColumns="False" DataKeyNames="MaSach"
        AllowPaging="True" PageSize="4"
        EmptyDataText="Tìm kiếm không có kết quả nào"
        BorderColor="#CC9966"
        OnPageIndexChanging="gvSach_PageIndexChanging"
        OnRowEditing="gvSach_RowEditing"
        OnRowCancelingEdit="gvSach_RowCancelingEdit"
        OnRowUpdating="gvSach_RowUpdating"
        OnRowDeleting="gvSach_RowDeleting">
        <HeaderStyle BackColor="#990000" ForeColor="#FFFFCC" Font-Bold="True" />
        <RowStyle ForeColor="#330099" VerticalAlign="Middle" />
        <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
        <EmptyDataRowStyle CssClass="alert alert-warning text-center" />
        <Columns>
            <asp:TemplateField HeaderText="Tựa sách">
                <ItemStyle CssClass="align-middle" />
                <ItemTemplate><%#: Eval("TenSach") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtTenSua" runat="server" Text='<%# Bind("TenSach") %>' MaxLength="255" CssClass="form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenSua" ValidationGroup="sua"
                        ErrorMessage="Tên sách không được rỗng" Text="*" ForeColor="Red" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Ảnh bìa">
                <HeaderStyle CssClass="text-center" />
                <ItemStyle CssClass="text-center align-middle" />
                <ItemTemplate>
                    <asp:Image runat="server" ImageUrl='<%# "~/Bia_sach/" + Eval("Hinh") %>' Width="60" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Image runat="server" ImageUrl='<%# "~/Bia_sach/" + Eval("Hinh") %>' Width="60" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Đơn giá">
                <HeaderStyle CssClass="text-center" />
                <ItemStyle CssClass="text-center align-middle" />
                <ItemTemplate><%# DinhDangGia(Eval("Dongia")) %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtGiaSua" runat="server" Text='<%# Bind("Dongia") %>' CssClass="form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtGiaSua" ValidationGroup="sua"
                        ErrorMessage="Đơn giá không được rỗng" Text="*" ForeColor="Red" Display="Dynamic" />
                    <asp:CompareValidator runat="server" ControlToValidate="txtGiaSua" ValidationGroup="sua"
                        Operator="GreaterThan" ValueToCompare="0" Type="Integer"
                        ErrorMessage="Đơn giá phải là số nguyên lớn hơn 0" Text="*" ForeColor="Red" Display="Dynamic" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Khuyến mãi">
                <HeaderStyle CssClass="text-center" />
                <ItemStyle CssClass="text-center align-middle" />
                <ItemTemplate><%# (bool)Eval("KhuyenMai") ? "X" : "" %></ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox ID="chkSua" runat="server" Checked='<%# Bind("KhuyenMai") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Chọn thao tác">
                <HeaderStyle CssClass="text-center" />
                <ItemStyle CssClass="text-center align-middle" />
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Edit" CausesValidation="false" CssClass="btn btn-info">Sửa</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="Delete" CausesValidation="false" CssClass="btn btn-danger"
                        OnClientClick="return confirm('Bạn có chắc muốn xoá sách này không?');">Xoá</asp:LinkButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Update" ValidationGroup="sua" CssClass="btn btn-success">Ghi</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="Cancel" CausesValidation="false" CssClass="btn btn-warning">Không</asp:LinkButton>
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
