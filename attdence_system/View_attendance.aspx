<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="View_attendance.aspx.cs" Inherits="attdence_system.View_attendance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
    <link rel="stylesheet" href="styles.css" />

    <title>Attendance Bar Chart</title>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        canvas {
            max-width: 900px;
            height: 400px !important;
            display: block;
            margin: 30px auto;
        }
        .form-controls {
            text-align: center;
            margin: 20px auto;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
        <div style="text-align: center;">
            <h2>Attendance Charts</h2>
        </div>
        <div style="text-align: center;">
            <p>Select Subject :
                <asp:DropDownList ID="Sub" runat="server">
                    <asp:ListItem Value="AWT_Attendence1">AWT</asp:ListItem>
                    <asp:ListItem Value="NLP_Attendence1">NLP</asp:ListItem>
                    <asp:ListItem Value="IS_Attendence1">IS</asp:ListItem>
                    <asp:ListItem Value="RM_Attendence1">RM</asp:ListItem>
                    <asp:ListItem Value="AIML_Attendence1">AIML</asp:ListItem>
                    <asp:ListItem Value="UI_Attendence1">UI</asp:ListItem>
                    <asp:ListItem Value="SC_Attendence1">SC</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="sub_btn" runat="server" OnClick="sub_btn_Click" Text="Select" CssClass="gradient-button"/>
            </p>
        </div>

        <div class="form-controls">
            From Status:
            <asp:DropDownList ID="ddlFromStatus" runat="server"></asp:DropDownList>
            To Status:
            <asp:DropDownList ID="ddlToStatus" runat="server"></asp:DropDownList>
            <asp:Button ID="btnGenerate" runat="server" OnClick="btnGenerate_Click" Text="Generate Charts" CssClass="gradient-button" />
        </div>

        <!-- Bar Chart -->
        <canvas id="attendanceBarChart"></canvas>

        <!-- Hidden JSON output -->
       <div style="display: none;">
    <asp:Literal ID="ChartDataJson" runat="server" Mode="PassThrough" EnableViewState="false" />
</div>


    </form>

    <script>
        function renderBarChart(attendanceData) {
            const labels = attendanceData.map(x => x.DateLabel);
            const present = attendanceData.map(x => x.PresentCount);
            const absent = attendanceData.map(x => x.AbsentCount);

            const ctx = document.getElementById('attendanceBarChart').getContext('2d');

            // Destroy previous instance if exists
            if (window.barChartInstance) {
                window.barChartInstance.destroy();
            }

            window.barChartInstance = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [
                        {
                            label: 'Present',
                            data: present,
                            backgroundColor: 'rgba(54, 162, 235, 0.7)'
                        },
                        {
                            label: 'Absent',
                            data: absent,
                            backgroundColor: 'rgba(255, 99, 132, 0.7)'
                        }
                    ]
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: { position: 'top' },
                        title: { display: true, text: 'Attendance Over Time' }
                    },
                    scales: {
                        x: {
                            ticks: {
                                autoSkip: false,
                                maxRotation: 45,
                                minRotation: 45
                            }
                        },
                        y: {
                            beginAtZero: true,
                            stepSize: 1
                        }
                    }
                }
            });
        }

        $(function () {
            try {
                var chartData = JSON.parse('<%= ChartDataJson.Text %>');
                if (Array.isArray(chartData) && chartData.length > 0) {
                    renderBarChart(chartData);
                }
            } catch (e) {
                console.error("Chart JSON parse error:", e);
            }
        });
    </script>
</body>
</html>