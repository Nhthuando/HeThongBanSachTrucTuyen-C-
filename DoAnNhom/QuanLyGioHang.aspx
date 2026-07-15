<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyGioHang.aspx.cs" Inherits="DoAnNhom.QuanLyGioHang" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản Lý Giỏ Hàng - Admin</title>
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
        .btn-edit { background-color: #ffc107; color: black; }
        .btn-delete { background-color: #dc3545; }
        .btn-detail { background-color: #17a2b8; }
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
            <h2>⚙️ Admin - Quản Lý Giỏ Hàng </h2>
            <div>
                <a href="QuanLySanPham.aspx">Quản Lý Sản Phẩm</a>
                <a href="QuanLyNguoiDung.aspx">Quản Lý Người dùng</a>
                <a href="QuanLyGioHang.aspx">Quản lý Giỏ hàng</a>
                <a href="DangNhap.aspx">Đăng xuất</a>
            </div>
        </div>

        <div class="container">
            <div class="form-panel">
                <h3>Thông Tin Đơn Hàng</h3>
                
                <div class="form-group">
                    <label>Mã Đơn Hàng:</label>
                    <asp:TextBox ID="txtMaDon" runat="server" CssClass="form-control" ReadOnly="true" placeholder="(Tự động tạo)"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Mã Khách Hàng (MaND):</label>
                    <asp:TextBox ID="txtKhachHang" runat="server" CssClass="form-control" placeholder="Nhập ID người dùng (số)..."></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Ngày Đặt:</label>
                    <asp:TextBox ID="txtNgayDat" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Tổng Tiền (VNĐ):</label>
                    <asp:TextBox ID="txtTongTien" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Trạng Thái:</label>
                    <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Chờ xử lý" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Đang giao hàng" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Đã giao thành công" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Đã hủy" Value="3"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="btn-group">
                    <asp:Button ID="btnThem" runat="server" Text="Thêm đơn mới" CssClass="btn btn-detail" OnClick="btnThem_Click" />
                    <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật trạng thái" CssClass="btn btn-edit" OnClick="btnCapNhat_Click" />
                    <asp:Button ID="btnXoa" runat="server" Text="Xóa đơn" CssClass="btn btn-delete" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa đơn hàng này?');" OnClick="btnXoa_Click" />
                </div>
            </div> 

            <div class="grid-panel">
                <h3>Danh Sách Đơn Hàng</h3>
                
                <asp:GridView ID="gvDonHang" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" 
                    DataKeyNames="MaDon,MaND" OnSelectedIndexChanged="gvDonHang_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="MaDon" HeaderText="Mã Đơn" />
                        <asp:BoundField DataField="TenKH" HeaderText="Khách Hàng" />
                        <asp:BoundField DataField="NgayDat" HeaderText="Ngày Đặt" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="TongTien" HeaderText="Tổng Tiền" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="TrangThaiText" HeaderText="Trạng Thái" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Chọn" HeaderText="Thao Tác" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>