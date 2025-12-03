<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Attendance_main.aspx.cs" Inherits="attdence_system.Attendance_main" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Attendance System</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f6f8;
            margin: 0;
            padding: 0;
        }
        .container {
            width: 400px;
            margin: 80px auto;
            background: white;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0,0,0,0.1);
        }
        label {
            font-weight: bold;
            display: block;
            margin-bottom: 5px;
        }
        .form-group {
            margin-bottom: 20px;
        }
        .gradient-button {
            background: linear-gradient(to right, #007bff, #e100ff);
            border: none;
            color: white;
            padding: 10px 20px;
            text-align: center;
            font-size: 16px;
            border-radius: 5px;
            cursor: pointer;
            width: 100%;
            transition: background 0.3s ease;
        }
        .gradient-button:hover {
            background: linear-gradient(to right, #e100ff , #007bff);
        }
        .dropdown, .textbox {
            width: 100%;
            padding: 8px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="form-group">
                <label for="DropDownList1">Batch :</label>
                <asp:DropDownList ID="DropDownList1" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="DivA">Div A</asp:ListItem>
                    <asp:ListItem Value="DivB">Div B</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label for="TextBox1">Date and Time :</label>
                <asp:TextBox ID="TextBox1" runat="server" CssClass="textbox" TextMode="DateTimeLocal"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="DropDownList2">Subject :</label>
                <asp:DropDownList ID="DropDownList2" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="AWT_Attendence1">AWT</asp:ListItem>
                    <asp:ListItem Value="NLP_Attendence1">NLP</asp:ListItem>
                    <asp:ListItem Value="IS_Attendence1">IS</asp:ListItem>
                    <asp:ListItem Value="RM_Attendence1">RM</asp:ListItem>
                    <asp:ListItem Value="AIML_Attendence1">AIML</asp:ListItem>
                    <asp:ListItem Value="UI_Attendence1">UI</asp:ListItem>
                    <asp:ListItem Value="SC_Attendence1">SC</asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="Take_att_btn" runat="server" CssClass="gradient-button" OnClick="Take_att_btn_Click" Text="Take Attendance" />
        </div>
    </form>
</body>
</html>
