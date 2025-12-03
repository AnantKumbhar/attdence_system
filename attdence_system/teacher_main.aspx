<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="teacher_main.aspx.cs" Inherits="attdence_system.teacher_main" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Teacher Dashboard</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f9f9f9;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: flex-start;
            min-height: 100vh;
            padding-top: 60px;
        }

        form {
            background: #ffffff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            width: 400px;
            text-align: center;
        }

        div {
            font-size: 20px;
            margin-bottom: 30px;
            font-weight: bold;
            color: #333;
        }

        .button-group {
            display: flex;
            flex-direction: column;
            gap: 15px;
        }

        .button-group asp\:Button {
            width: 100%;
        }

        .btn-custom {
            background: linear-gradient(135deg , #007bff , #e100ff); /* blue to pink */
            color: white;
            border: none;
            padding: 12px 20px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 16px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .btn-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 12px rgba(0, 0, 0, 0.2);
            background: linear-gradient(to right, #e100ff , #007bff);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Welcome
        </div>

        <div class="button-group">
            <asp:Button ID="attendence_btn" runat="server" OnClick="Attendence_btn_Click" Text="Mark Attendance" CssClass="btn-custom" />
            <!--<asp:Button ID="Marks_btn" runat="server" Text="Marks Allocation" CssClass="btn-custom" />-->
            <asp:Button ID="View_attendance_btn" runat="server" Text="View Attendance" OnClick="View_attendance_btn_Click" CssClass="btn-custom" />
        </div>

    </form>
</body>
</html>
