<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="DoAnNhom.DangKy" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đăng Ký - Hệ Thống Bán Sách</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f6f9;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
        }
        .register-box {
            background-color: #ffffff;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            width: 100%;
            max-width: 400px; 
        }
        .register-box h2 {
            text-align: center;
            margin-bottom: 20px;
            color: #333;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #555;
        }
        .form-control {
            width: 100%;
            padding: 10px;
            box-sizing: border-box;
            border: 1px solid #ccc;
            border-radius: 4px;
        }
        .btn-submit {
            border-style: none;
            border-color: inherit;
            border-width: medium;
            padding: 10px;
            background-color: #28a745; 
            color: white;
            border-radius: 4px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
            margin-left: 153px;
        }
        .btn-submit:hover {
            background-color: #218838;
        }
        .error-msg {
            color: red;
            display: block;
            text-align: center;
            margin-top: 15px;
            font-size: 14px;
        }
        .login-link {
            text-align: center;
            margin-top: 15px;
            font-size: 14px;
        }
        .login-link a {
            color: #007bff;
            text-decoration: none;
            font-weight: bold;
        }
        .login-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-box">
            <h2>HỆ THỐNG BÁN SÁCH TRỰC TUYẾN</h2>
            <h2>Đăng Ký Tài Khoản</h2>
            
            <div class="form-group">
                <label>Tên đăng nhập:</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Nhập tài khoản..."></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Nhập địa chỉ email..."></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Mật khẩu:</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu..."></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Nhập lại mật khẩu:</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Xác nhận mật khẩu..."></asp:TextBox>
            </div>
            
            <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="btn-submit" OnClick="btnRegister_Click" Width="930px" />
            
            <div class="login-link">
                Đã có tài khoản? 
                <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="DangNhap.aspx">Đăng nhập ngay</asp:HyperLink>
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="error-msg"></asp:Label>
        </div>
    </form>
</body>
</html>