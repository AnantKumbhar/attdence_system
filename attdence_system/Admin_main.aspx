<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin_main.aspx.cs" Inherits="attdence_system.Admin_main" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="styles.css" />
    <title>Export Attendance</title>
    
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Export Attendance Reports</h2>

            subject : <asp:DropDownList ID="sublist" runat="server">
                <asp:ListItem Value="AWT_Attendence1">AWT</asp:ListItem>
                <asp:ListItem Value="NLP_Attendence1">NLP</asp:ListItem>
                <asp:ListItem Value="RM_Attendence1">RM</asp:ListItem>
                <asp:ListItem Value="AIML_Attendence1">AIML</asp:ListItem>
                <asp:ListItem Value="SC_Attendence1">SC</asp:ListItem>
                <asp:ListItem Value="IS_Attendence1">IS</asp:ListItem>
                <asp:ListItem Value="UI_Attendence1">UI</asp:ListItem>
            </asp:DropDownList>
            <br />
            <asp:Button ID="btnSubExport" runat="server" Text="Export Selected Subject in Excel" CssClass="btn" OnClick="btnSubExport_Click" />
<asp:Button ID="btnSubExportPdf" runat="server" Text="Export Selected Subject in PDF" CssClass="btn" OnClick="btnSubExportPdf_Click" />
            <br />
            <asp:Button ID="btnExport" runat="server" Text="Export Overall to Excel" CssClass="btn" OnClick="btnExportExcel_Click" />
            <asp:Button ID="btnExportPdf" runat="server" Text="Export Overall to PDF" CssClass="btn" OnClick="btnExportPDF_Click" />
            <asp:Button ID="btnExportDefaulters" runat="server" Text="Export Defaulters to PDF" CssClass="btn" OnClick="btnExportDefaulters_Click" />
        </div>
    </form>
</body>
</html>

