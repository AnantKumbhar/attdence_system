<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="attdence_system.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f2f4f8;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
        }
        .container {
            background: white;
            padding: 30px;
            border-radius: 20px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            text-align: center;
            width: 350px;
        }
        h2 {
            margin-bottom: 20px;
        }
        .gradient-button {
            background: linear-gradient(90deg, #007bff, #e100ff);
            color: white;
            border: none;
            padding: 12px 24px;
            border-radius: 12px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            margin: 8px;
            width: 80%;
            transition: transform 0.2s;
        }
        .gradient-button:hover {
            transform: scale(1.05);
            background: linear-gradient(to right, #e100ff , #007bff);
        }
        .input-box {
            width: 90%;
            padding: 10px;
            margin: 10px 0;
            border: 1px solid #ccc;
            border-radius: 8px;
        }
        .radio-group {
            text-align: left;
            margin-left: 20px;
            margin-top: 10px;
        }
        .login-btn {
           background: linear-gradient(90deg, #007bff, #e100ff);
color: white;
border: none;
padding: 12px 24px;
border-radius: 12px;
font-size: 16px;
font-weight: bold;
cursor: pointer;
margin: 8px;
width: 80%;
transition: transform 0.2s;

        }
        .login-btn:hover {
            background: #f0f0f0;
        }
        a {
            margin-top: 15px;
            display: inline-block;
            color: #007bff;
            font-weight: bold;
            text-decoration: none;
        }

    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Login</h2>

            <asp:Button ID="btnStudent" runat="server" Text="Sign Up as Student" CssClass="gradient-button" OnClick="btnStudent_Click" />
            <asp:Button ID="btnTeacher" runat="server" Text="Sign Up as Teacher" CssClass="gradient-button" OnClick="btnTeacher_Click" />
            <asp:Button ID="btnAdmin" runat="server" Text="Sign Up as Admin" CssClass="gradient-button" OnClick="btnAdmin_Click" />

            <br /><br />

            <!-- Student Panel -->
            <asp:Panel ID="pnlStudent" runat="server" Visible="true">
                <h3>Student Login</h3>
                <asp:TextBox ID="txtstudentName" runat="server" CssClass="input-box" Placeholder="Name" />
                <div class="radio-group">
                    <asp:RadioButtonList ID="Divbtn" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="DivA">Div A</asp:ListItem>
                        <asp:ListItem Value="DivB">Div B</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <asp:TextBox ID="txtStudentPassword" runat="server" CssClass="input-box" Placeholder="Password" TextMode="Password" />
                <br />
                <asp:Button ID="btnRegisterStudent" runat="server" Text="Login" CssClass="login-btn" OnClick="btnRegisterStudent_Click" />
            </asp:Panel>

            <!-- Teacher Panel -->
            <asp:Panel ID="pnlTeacher" runat="server" Visible="false">
                <h3>Teacher Login</h3>
                <asp:TextBox ID="txtTeacherEmail" runat="server" CssClass="input-box" Placeholder="Email" TextMode="Email" />
                <asp:TextBox ID="txtTeacherPassword" runat="server" CssClass="input-box" Placeholder="Password" TextMode="Password" />
                <asp:Button ID="btnRegisterTeacher" runat="server" Text="Login" CssClass="login-btn" OnClick="btnRegisterTeacher_Click" />
            </asp:Panel>

            <!-- Admin Panel -->
            <asp:Panel ID="pnlAdmin" runat="server" Visible="false">
                <h3>Admin Login</h3>
                <asp:TextBox ID="txtAdminEmail" runat="server" CssClass="input-box" Placeholder="Email" TextMode="Email" />
                <asp:TextBox ID="txtAdminPassword" runat="server" CssClass="input-box" Placeholder="Password" TextMode="Password" />
                <asp:Button ID="btnRegisterAdmin" runat="server" Text="Login" CssClass="login-btn" OnClick="btnRegisterAdmin_Click" />
            </asp:Panel>

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br />
            <a href="Register.aspx">New User? Sign Up</a>
        </div>
    </form>
</body>
</html>
