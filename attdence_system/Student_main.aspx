<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student_main.aspx.cs" Inherits="attdence_system.Student_main" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Attendance Dashboard</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        body {
            margin: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: #f7f9fc;
        }
        .container {
            max-width: 1200px;
            margin: 30px auto;
            padding: 20px;
            background: #ffffff;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
            border-radius: 10px;
        }
        h2 {
            text-align: center;
            color: #333;
        }
        b {
    text-align: center;
    color: #333;
}
        .welcome-section {
            text-align: center;
            margin-bottom: 20px;
        }
        .charts-section {
            display: flex;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 20px;
            margin-top: 20px;
        }
        .chart-container {
            flex: 1;
            min-width: 300px;
            height: 300px;
            background: #f0f0f0;
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 0 8px rgba(0,0,0,0.05);
        }
        .summary-table {
            margin-top: 30px;
        }
        label {
            font-weight: bold;
            margin-right: 10px;
        }
        #ddlSubjects {
            padding: 5px 10px;
            border-radius: 5px;
        }
        

    .gridview-summary {
        width: 100%;
        border-collapse: collapse;
        margin-top: 10px;
        font-size: 16px;
        text-align: center;
    }

    .gridview-summary th {
        background-color: #4CAF50;
        color: white;
        padding: 10px;
        border: 1px solid #ddd;
    }

    .gridview-summary td {
        background-color: #f9f9f9;
        padding: 10px;
        border: 1px solid #ddd;
    }

    .gridview-summary tr:nth-child(even) td {
        background-color: #f1f1f1;
    }


    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Attendance Dashboard</h2>

            <div class="welcome-section">
                Welcome <b><asp:Label ID="StudentName" runat="server"></asp:Label></b><br /><br />
                <asp:Label ID="lblWarning" runat="server" ForeColor="Red" Font-Bold="true" Visible="false"></asp:Label><br />
                <label for="ddlSubjects">Select Subject:</label>
                <asp:DropDownList ID="ddlSubjects" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubjects_SelectedIndexChanged">
                    <asp:ListItem Value="NLP_Attendence1">NLP</asp:ListItem>
                    <asp:ListItem Value="AWT_Attendence1">AWT</asp:ListItem>
                    <asp:ListItem Value="IS_Attendence1">IS</asp:ListItem>
                    <asp:ListItem Value="AIML_Attendence1">AIML</asp:ListItem>
                    <asp:ListItem Value="UI_Attendence1">UI</asp:ListItem>
                    <asp:ListItem Value="SC_Attendence1">SC</asp:ListItem>
                    <asp:ListItem Value="RM_Attendence1">RM</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="charts-section">

                <div class="chart-container">
                    <canvas id="barChart"></canvas>
                </div>
                <div class="chart-container">
                    <b>Overall Attendance</b>
                    <canvas id="pieChart"></canvas>
                </div>
            </div>

            <div class="summary-table">
                <h3>Subject-wise Attendance Summary</h3>
                <asp:GridView ID="gvSummary" runat="server" AutoGenerateColumns="false" CssClass="gridview-summary">
    <Columns>
        <asp:BoundField DataField="Subject" HeaderText="Subject" />
        <asp:BoundField DataField="Present" HeaderText="Present" />
        <asp:BoundField DataField="Absent" HeaderText="Absent" />
        <asp:BoundField DataField="Percentage" HeaderText="Attendance %" />
    </Columns>
</asp:GridView>

            </div>

        </div>
    </form>

    <script>
        // Example data - you must replace presentCount and absentCount with your real data from backend
        const presentCount = 80;
        const absentCount = 20;

        // Bar Chart
        const ctxBar = document.getElementById('barChart').getContext('2d');
        const barChart = new Chart(ctxBar, {
            type: 'bar',
            data: {
                labels: ['Present', 'Absent'],
                datasets: [{
                    label: 'Attendance',
                    data: [presentCount, absentCount],
                    backgroundColor: ['#4CAF50', '#FF6B6B'],
                    borderRadius: 10
                }]
            },
            options: {
                scales: {
                    y: {
                        beginAtZero: true
                    }
                },
                responsive: true,
                plugins: {
                    legend: {
                        display: false
                    }
                }
            }
        });

        // Pie Chart
        const ctxPie = document.getElementById('pieChart').getContext('2d');
        const pieChart = new Chart(ctxPie, {
            type: 'pie',
            data: {
                labels: ['Present', 'Absent'],
                datasets: [{
                    data: [presentCount, absentCount],
                    backgroundColor: [
                        '#4CAF50', // Soft Green
                        '#FF6B6B'  // Soft Red
                    ],
                    borderColor: '#ffffff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'top',
                        labels: {
                            color: '#333',
                            font: {
                                size: 16
                            }
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                let label = context.label || '';
                                let value = context.raw;
                                let total = context.chart._metasets[context.datasetIndex].total;
                                let percentage = (value / total * 100).toFixed(1);
                                return `${label}: ${percentage}%`;
                            }
                        }
                    }
                }
            }
        });
    </script>

</body>
</html>
