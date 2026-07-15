<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LandingPage.aspx.cs" Inherits="DoAnNhom.LandingPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang Chủ - Hệ Thống Bán Sách</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; background-color: #f4f6f9; }
        
        .header { background-color: #007bff; color: white; padding: 15px 20px; display: flex; justify-content: space-between; align-items: center; }
        .header h2 { margin: 0; }
        .header a { color: white; text-decoration: none; font-weight: bold; margin-left: 15px; }
        .header a:hover { text-decoration: underline; }

        .container { 
            display: flex; 
            width: 100%; 
            margin: 20px 0; 
            gap: 20px; 
            padding-left: 0; 
            padding-right: 20px; 
            box-sizing: border-box; 
        }
        
        .sidebar { 
            width: 250px; 
            background: white; 
            padding: 15px; 
            border-radius: 0 8px 8px 0; 
            box-shadow: 2px 2px 5px rgba(0,0,0,0.1); 
            align-self: flex-start; 
        }
        .sidebar h3 { margin-top: 0; border-bottom: 2px solid #007bff; padding-bottom: 10px; color: #333; }
        .category-list { list-style: none; padding: 0; margin: 0; }
        .category-list li { margin-bottom: 10px; }
        .category-list a { text-decoration: none; color: #333; display: block; padding: 10px; border-radius: 4px; background: #f8f9fa; border: 1px solid #ddd; }
        .category-list a:hover { background: #007bff; color: white; border-color: #007bff; }
        
        .main-content { flex: 1; }
        .book-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 20px; }
        
        .book-card { background: white; padding: 15px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); text-align: center; display: flex; flex-direction: column; }
        .book-card img { width: 100%; height: 250px; object-fit: cover; border-radius: 4px; margin-bottom: 10px; }
        .book-title { font-size: 16px; font-weight: bold; color: #333; margin: 5px 0; }
        .book-author { font-size: 14px; color: #777; margin-bottom: 10px; }
        .book-price { font-size: 18px; color: #d9534f; font-weight: bold; margin-bottom: 10px; }
        .book-desc { font-size: 13px; color: #555; text-align: justify; margin-bottom: 15px; flex-grow: 1; display: -webkit-box; -webkit-line-clamp: 3; -webkit-box-orient: vertical; overflow: hidden; }
        .btn-buy { 
            background: #28a745; 
            color: white; 
            border: none; 
            padding: 10px; 
            border-radius: 4px; 
            cursor: pointer; 
            width: 100%; 
            font-weight: bold; 
            display: block; 
            box-sizing: border-box; 
            text-align: center;
            text-decoration: none; 
          }
        .btn-buy:hover { background: #218838; }

        .modal-overlay { 
            display: none; 
            position: fixed; top: 0; left: 0; width: 100%; height: 100%; 
            background: rgba(0,0,0,0.5); z-index: 1000; 
            justify-content: center; align-items: center; 
        }
        .cart-modal { 
            background: white; width: 450px; padding: 20px; 
            border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.2); 
        }
        .cart-modal h3 { margin-top: 0; border-bottom: 2px solid #007bff; padding-bottom: 10px; color: #333; }
        .cart-item { 
            display: flex; justify-content: space-between; 
            margin-bottom: 15px; border-bottom: 1px dashed #ddd; padding-bottom: 10px; 
        }
        .cart-item-info { font-weight: bold; color: #333; }
        .cart-item-price { color: #d9534f; font-weight: bold; }
        .cart-total { text-align: right; font-size: 18px; font-weight: bold; margin-top: 15px; color: #333; }
        .cart-actions { text-align: right; margin-top: 20px; }
        .btn-close { 
            background: #6c757d; color: white; border: none; 
            padding: 10px 15px; border-radius: 4px; cursor: pointer; margin-right: 10px; 
        }
        .btn-checkout { 
            background: #28a745; color: white; border: none; 
            padding: 10px 20px; border-radius: 4px; cursor: pointer; font-weight: bold; 
        }
        .btn-checkout:hover { background: #218838; }
        .btn-close:hover { background: #5a6268; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <h2>📚 Nhà Sách Trực Tuyến</h2>
            <div>
                <a href="#" onclick="moGioHang()">🛒 Giỏ Hàng </a>&nbsp;<a href="DangNhap.aspx">Đăng Xuất </a>&nbsp;
            </div>
        </div>

        <div class="container">
            <div class="sidebar">
                <h3>Thể Loại Sách</h3>
                <ul class="category-list">
                    <li><a href="LandingPage.aspx">Tất cả sách</a></li>
                    
                    <asp:Repeater ID="rptCategories" runat="server">
                        <ItemTemplate>
                            <li>
                                <a href='LandingPage.aspx?idLoai=<%# Eval("MaLoai") %>'>
                                    <%# Eval("TenLoai") %>
                                </a>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </div>

            <div class="main-content">
                <div class="book-grid">
                    <asp:Repeater ID="rptBooks" runat="server" OnItemCommand="rptBooks_ItemCommand">
                        <ItemTemplate>
                            <div class="book-card">
                                <img src='<%# ResolveUrl("~/images/" + Eval("HinhAnh")) %>' alt="Bìa sách"  />
                                <div class="book-title"><%# Eval("TenSach") %></div>
                                <div class="book-author">Tác giả: <%# Eval("TacGia") %></div>
                                <div class="book-price"><%# Eval("GiaTien", "{0:N0}") %> VNĐ</div>
                                <div class="book-desc"><%# Eval("MoTa") %></div>
                                <asp:LinkButton ID="btnAddToCart" runat="server" CssClass="btn-buy" 
                                    CommandName="ThemGio" CommandArgument='<%# Eval("MaSach") %>'>
                                    Thêm vào giỏ
                                </asp:LinkButton>                            
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <asp:Label ID="lblNoData" runat="server" Text="Chưa có sách nào thuộc thể loại này." Visible="false" ForeColor="Red" Font-Bold="true" style="display:block; text-align:center; margin-top:20px;"></asp:Label>
            </div>
        </div>

        <div id="cartModal" class="modal-overlay">
    <div class="cart-modal">
        <h3>Giỏ Hàng Của Bạn</h3>        
        <asp:Repeater ID="rptCart" runat="server">
            <ItemTemplate>
                <div class="cart-item">
                    <span class="cart-item-info"><%# Eval("TenSach") %> (x<%# Eval("SoLuong") %>)</span>
                    <span class="cart-item-price"><%# Eval("ThanhTien", "{0:N0}") %> VNĐ</span>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        
        <div class="cart-total">
            Tổng thanh toán: <asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label> VNĐ
        </div>
        
        <div class="cart-actions">
            <button type="button" class="btn-close" onclick="dongGioHang()">Đóng</button>
        <asp:Button ID="btnCheckout" runat="server" Text="Thanh toán" CssClass="btn-checkout" OnClick="btnCheckout_Click" />        

        </div>
    </div>
</div>
    </form>

    <script>
        function moGioHang() {
            document.getElementById('cartModal').style.display = 'flex';
        }

        function dongGioHang() {
            document.getElementById('cartModal').style.display = 'none';
        }

        function xuLyThanhToan() {
            alert('Thanh toán thành công!');
            dongGioHang();
        }
    </script>
</body>
</html>