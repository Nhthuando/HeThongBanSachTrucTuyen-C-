<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLySanPham.aspx.cs" Inherits="DoAnNhom.QuanLySanPham" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản Lý Sản Phẩm - Admin</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; background-color: #f4f6f9; }
        .header { background-color: #343a40; color: white; padding: 15px 20px; display: flex; justify-content: space-between; align-items: center; }
        .header h2 { margin: 0; }
        .header a { color: white; text-decoration: none; font-weight: bold; margin-left: 15px; }
        .header a:hover { text-decoration: underline; }
        .container { padding: 20px; max-width: 1200px; margin: auto; }
        .form-panel { background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); margin-bottom: 20px; }
        .form-panel h3 { margin-top: 0; border-bottom: 2px solid #007bff; padding-bottom: 10px; color: #333; }
        .form-group { margin-bottom: 15px; display: flex; align-items: flex-start; }
        .form-group label { width: 120px; font-weight: bold; margin-top: 8px; color: #555; }
        .form-control { flex: 1; padding: 10px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
        .btn-group { margin-top: 20px; display: flex; gap: 10px; padding-left: 120px; }
        .btn { padding: 10px 20px; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: bold; font-size: 14px; }
        .btn-add { background-color: #28a745; }
        .btn-edit { background-color: #ffc107; color: black; }
        .btn-delete { background-color: #dc3545; }
        .btn-clear { background-color: #6c757d; }
        .btn:hover { opacity: 0.9; }
        .grid-panel { background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); overflow-x: auto; }
        .grid-panel h3 { margin-top: 0; border-bottom: 2px solid #007bff; padding-bottom: 10px; color: #333; }
        table { width: 100%; border-collapse: collapse; margin-top: 10px; }
        table th, table td { border: 1px solid #ddd; padding: 10px; text-align: left; }
        table th { background-color: #007bff; color: white; }
        table tr:nth-child(even) { background-color: #f9f9f9; }
        table tr:hover { background-color: #f1f1f1; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <h2>⚙️ Admin - Quản Lý Sản Phẩm</h2>
            <div>
                <a href="QuanLySanPham.aspx">Quản Lý Sản Phẩm</a>
                <a href="QuanLyNguoiDung.aspx">Quản Lý Người dùng</a>
                <a href="QuanLyGioHang.aspx">Quản lý Giỏ hàng</a>
                <a href="DangNhap.aspx">Đăng xuất</a>
            </div>
        </div>

        <div class="container">
            <div class="form-panel">
                <h3>Thông Tin Sản Phẩm</h3>
                
                <div class="form-group">
                    <label>Mã Sách:</label>
                    <asp:TextBox ID="txtMaSach" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Hệ thống tự động tạo"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Tên Sách:</label>
                    <asp:TextBox ID="txtTenSach" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Tác Giả:</label>
                    <asp:TextBox ID="txtTacGia" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Giá Tiền:</label>
                    <asp:TextBox ID="txtGiaTien" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Thể Loại:</label>
                    <asp:DropDownList ID="ddlLoaiSach" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
                
                <div class="form-group">
                    <label>Hình Ảnh:</label>
                    <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="form-control" />
                    <asp:HiddenField ID="hfHinhAnhCu" runat="server" /> 
                </div>
                
                <div class="form-group">
                    <label>Mô Tả:</label>
                    <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
                </div>
                
                <div class="btn-group">
                    <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-add" OnClick="btnThem_Click" />
                    <asp:Button ID="btnSua" runat="server" Text="Cập nhật" CssClass="btn btn-edit" OnClick="btnSua_Click" />
                    <asp:Button ID="btnXoa" runat="server" Text="Xóa" CssClass="btn btn-delete" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa sản phẩm này?');" OnClick="btnXoa_Click" />
                    <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới" CssClass="btn btn-clear" OnClick="btnLamMoi_Click" />
                </div>
            </div>

            <div class="grid-panel">
                <h3>Danh Sách Sản Phẩm</h3>
                <asp:GridView ID="gvSanPham" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" 
                    DataKeyNames="MaSach,HinhAnh,MaLoai" OnSelectedIndexChanged="gvSanPham_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="MaSach" HeaderText="Mã" />
                        <asp:BoundField DataField="TenSach" HeaderText="Tên Sách" />
                        <asp:BoundField DataField="TacGia" HeaderText="Tác Giả" />
                        <asp:BoundField DataField="GiaTien" HeaderText="Giá Tiền" DataFormatString="{0:N0}" />
                        <asp:TemplateField HeaderText="Hình Ảnh">
                            <ItemTemplate>
                                <img src='<%# ResolveUrl("~/images/" + Eval("HinhAnh")) %>' width="50" height="70" onerror="this.src='https://via.placeholder.com/50x70'" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:CommandField ShowSelectButton="True" SelectText="Chọn" HeaderText="Thao Tác" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>