<%@ Page Language="C#" AutoEventWireup="true" CodeFile="attendance_table.aspx.cs" Inherits="attdence_system.attendance_table" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Attendance</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f0f2f5;
            padding: 20px;
        }
        
        #gvAttendance {
            width: 100%;
            border-collapse: collapse;
            background: #fff;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }

        #gvAttendance th, #gvAttendance td {
            border: 1px solid #ddd;
            padding: 12px;
            text-align: center;
        }

        #gvAttendance th {
            background-color: #007bff;
            color: white;
        }

        #gvAttendance tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        #gvAttendance tr:hover {
            background-color: #f1f1f1;
        }

        .gradient-button {
            background: linear-gradient(90deg, #007bff, #ff69b4);
            border: none;
            color: white;
            padding: 12px 24px;
            font-size: 16px;
            cursor: pointer;
            border-radius: 8px;
            transition: background 0.3s ease;
            display: block;
            margin: 20px auto;
            text-align: center;
        }

        .gradient-button:hover {
            opacity: 0.9;
            transform: translateY(-2px);
            box-shadow: 0 6px 12px rgba(0, 0, 0, 0.2);
            background: linear-gradient(to right, #e100ff , #007bff);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="False" OnRowDataBound="gvAttendance_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="RollNo" HeaderText="Roll No" />
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:TemplateField HeaderText="Present">
                        <ItemTemplate>
                            <asp:RadioButton ID="rdoPresent" GroupName='<%# Eval("RollNo") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Absent">
                        <ItemTemplate>
                            <asp:RadioButton ID="rdoAbsent" GroupName='<%# Eval("RollNo") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <asp:Button ID="btnSubmit" runat="server" Text="Mark Attendance" CssClass="gradient-button" OnClick="btnSubmit_Click" />
        </div>
    </form>
</body>
</html>
