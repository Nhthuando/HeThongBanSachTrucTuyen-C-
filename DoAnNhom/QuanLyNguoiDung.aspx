<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyNguoiDung.aspx.cs" Inherits="DoAnNhom.QuanLyNguoiDung" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản Lý Người Dùng - Admin</title>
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
        .form-group label { width: 150px; font-weight: bold; margin-top: 8px; color: #555; }
        .form-control { flex: 1; padding: 10px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
        
        .btn-group { margin-top: 20px; display: flex; gap: 10px; padding-left: 150px; }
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
            <h2>⚙️ Admin - Quản Lý Người Dùng</h2>
            <div>
                <a href="QuanLySanPham.aspx">Quản Lý Sản Phẩm</a>
                <a href="QuanLyNguoiDung.aspx">Quản Lý Người dùng</a>
                <a href="QuanLyGioHang.aspx">Quản lý Giỏ hàng</a>
                <a href="DangNhap.aspx">Đăng xuất</a>
            </div>
        </div>

        <div class="container">
            <div class="form-panel">
                <h3>Thông Tin Người Dùng</h3>
                
                <div class="form-group">
                    <label>Mã Người Dùng:</label>
                    <asp:TextBox ID="txtMaND" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Hệ thống tự động tạo"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Tên Đăng Nhập:</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Mật Khẩu:</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Họ và Tên:</label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Email:</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label>Quyền (Role):</label>
                    <asp:DropDownList ID="ddlQuyen" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Khách hàng" Value="User"></asp:ListItem>
                        <asp:ListItem Text="Quản trị viên" Value="Admin"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                
                <div class="btn-group">
                    <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-add" OnClick="btnThem_Click" />
                    <asp:Button ID="btnSua" runat="server" Text="Cập nhật" CssClass="btn btn-edit" OnClick="btnSua_Click" />
                    <asp:Button ID="btnXoa" runat="server" Text="Xóa" CssClass="btn btn-delete" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa người dùng này?');" OnClick="btnXoa_Click" />
                    <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới" CssClass="btn btn-clear" OnClick="btnLamMoi_Click" />
                </div>
            </div>

            <div class="grid-panel">
                <h3>Danh Sách Người Dùng</h3>
                <asp:GridView ID="gvNguoiDung" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" 
                    DataKeyNames="MaND" OnSelectedIndexChanged="gvNguoiDung_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="MaND" HeaderText="Mã ND" />
                        <asp:BoundField DataField="Username" HeaderText="Tên Đăng Nhập" />
                        <asp:BoundField DataField="HoTen" HeaderText="Họ và Tên" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Quyen" HeaderText="Quyền" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Chọn" HeaderText="Thao Tác" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>