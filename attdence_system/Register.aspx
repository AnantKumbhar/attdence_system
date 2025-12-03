<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="attdence_system.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dynamic Registration</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f9f9f9;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
        }

        form {
            background-color: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 0 20px rgba(0,0,0,0.1);
            width: 350px;
        }

        h2, h3 {
            text-align: center;
            font-weight: bold;
        }

        input[type="text"], input[type="email"], input[type="password"] {
            width: 100%;
            padding: 10px;
            margin-top: 8px;
            margin-bottom: 15px;
            border: 1px solid #ccc;
            border-radius: 8px;
            box-sizing: border-box;
        }

        .div-section {
            margin-bottom: 15px;
        }

        .div-section label {
            font-weight: bold;
            display: block;
            margin-bottom: 5px;
        }

        .div-options {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .div-options input[type="radio"] {
            margin: 0;
        }

        .button-gradient {
            width: 100%;
            padding: 10px;
            background: linear-gradient(to right, #007bff, #e100ff);
            border: none;
            border-radius: 8px;
            color: white;
            font-weight: bold;
            cursor: pointer;
            margin-top: 10px;
            font-size: 16px;
        }

        a {
            display: block;
            text-align: center;
            margin-top: 15px;
            color: #007bff;
            text-decoration: none;
            font-weight: bold;
        }

        a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Register</h2>

        <asp:Button ID="btnStudent" runat="server" Text="Sign Up as Student" CssClass="button-gradient" OnClick="btnStudent_Click" />
        <asp:Button ID="btnTeacher" runat="server" Text="Sign Up as Teacher" CssClass="button-gradient" OnClick="btnTeacher_Click" />
        <asp:Button ID="btnAdmin" runat="server" Text="Sign Up as Admin" CssClass="button-gradient" OnClick="btnAdmin_Click" />

        <br /><br />

        <!-- Student Panel -->
        <asp:Panel ID="pnlStudent" runat="server" Visible="true">
            <h3>Student Registration</h3>

            <asp:TextBox ID="txtStudentName" runat="server" Placeholder="Full Name" TextMode="SingleLine" /><br />
            <asp:TextBox ID="txtRollNumber" runat="server" Placeholder="Roll No" TextMode="SingleLine" /><br />

            <div class="radio-group">
    <asp:RadioButtonList ID="Divbtn" runat="server" RepeatDirection="Horizontal">
        <asp:ListItem Value="DivA">Div A</asp:ListItem>
        <asp:ListItem Value="DivB">Div B</asp:ListItem>
    </asp:RadioButtonList>
</div>

            <asp:TextBox ID="txtStudentEmail" runat="server" Placeholder="Email" TextMode="Email" /><br />
            <asp:TextBox ID="txtStudentPassword" runat="server" Placeholder="Password" TextMode="Password" /><br />
            <asp:Button ID="btnRegisterStudent" runat="server" Text="Register" CssClass="button-gradient" OnClick="btnRegisterStudent_Click" />
        </asp:Panel>

        <!-- Teacher Panel -->
        <asp:Panel ID="pnlTeacher" runat="server" Visible="false">
            <h3>Teacher Registration</h3>
            <asp:TextBox ID="txtTeacherName" runat="server" Placeholder="Name" /><br />
            <asp:TextBox ID="txtTeacherEmail" runat="server" Placeholder="Email" TextMode="Email" /><br />
            <asp:TextBox ID="txtTeacherPassword" runat="server" Placeholder="Password" TextMode="Password" /><br />
            <asp:Button ID="btnRegisterTeacher" runat="server" Text="Register" CssClass="button-gradient" OnClick="btnRegisterTeacher_Click" />
        </asp:Panel>

        <!-- Admin Panel -->
        <asp:Panel ID="pnlAdmin" runat="server" Visible="false">
            <h3>Admin Registration</h3>
            <asp:TextBox ID="txtAdminName" runat="server" Placeholder="Name" /><br />
            <asp:TextBox ID="txtAdminEmail" runat="server" Placeholder="Email" TextMode="Email" /><br />
            <asp:TextBox ID="txtAdminPassword" runat="server" Placeholder="Password" TextMode="Password" /><br />
            <asp:Button ID="btnRegisterAdmin" runat="server" Text="Register" CssClass="button-gradient" OnClick="btnRegisterAdmin_Click" />
        </asp:Panel>

        <a href="Login.aspx">Already have an account? Login</a>
    </form>
</body>
</html>
