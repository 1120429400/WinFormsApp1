using WinFormsApp1.Controls;

namespace WinFormsApp1;

partial class StatisticsForm
{
    private System.ComponentModel.IContainer components = null;
    private DateTimePicker dtpFromDate;
    private DateTimePicker dtpToDate;
    private Button btnRefresh;
    private GroupBox grpDashboard;
    private Panel pnlOrdersCard;
    private Panel pnlRevenueCard;
    private Panel pnlCustomersCard;
    private Panel pnlAverageCard;
    private Label lblTotalOrders;
    private Label lblTotalRevenue;
    private Label lblTotalCustomers;
    private Label lblAverageOrder;
    private StatisticsChart barChart;
    private StatisticsChart pieChart;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Label lblTitle = new();
        Label lblFrom = new();
        Label lblTo = new();
        dtpFromDate = new DateTimePicker();
        dtpToDate = new DateTimePicker();
        btnRefresh = new Button();
        grpDashboard = new GroupBox();
        pnlOrdersCard = CreateCard("TOTAL ORDERS", out _, out lblTotalOrders);
        pnlRevenueCard = CreateCard("TOTAL REVENUE", out _, out lblTotalRevenue);
        pnlCustomersCard = CreateCard("CUSTOMERS", out _, out lblTotalCustomers);
        pnlAverageCard = CreateCard("AVERAGE ORDER", out _, out lblAverageOrder);
        barChart = new StatisticsChart(StatisticsChartType.Bar);
        pieChart = new StatisticsChart(StatisticsChartType.Pie);
        grpDashboard.SuspendLayout();
        SuspendLayout();
        // Header
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.Location = new Point(28, 20);
        lblTitle.Text = "Statistics Dashboard";
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(500, 35);
        lblFrom.Text = "From:";
        lblTo.AutoSize = true;
        lblTo.Location = new Point(690, 35);
        lblTo.Text = "To:";
        dtpFromDate.Format = DateTimePickerFormat.Short;
        dtpFromDate.Location = new Point(540, 31);
        dtpFromDate.Size = new Size(135, 27);
        dtpToDate.Format = DateTimePickerFormat.Short;
        dtpToDate.Location = new Point(715, 31);
        dtpToDate.Size = new Size(135, 27);
        btnRefresh.Location = new Point(875, 27);
        btnRefresh.Size = new Size(145, 34);
        btnRefresh.Text = "REFRESH DATA";
        btnRefresh.Click += btnRefresh_Click;
        // Dashboard
        grpDashboard.Controls.Add(pnlOrdersCard);
        grpDashboard.Controls.Add(pnlRevenueCard);
        grpDashboard.Controls.Add(pnlCustomersCard);
        grpDashboard.Controls.Add(pnlAverageCard);
        grpDashboard.Controls.Add(barChart);
        grpDashboard.Controls.Add(pieChart);
        grpDashboard.Location = new Point(24, 82);
        grpDashboard.Size = new Size(1038, 530);
        grpDashboard.Text = "Overview";
        pnlOrdersCard.Location = new Point(18, 30);
        pnlRevenueCard.Location = new Point(274, 30);
        pnlCustomersCard.Location = new Point(530, 30);
        pnlAverageCard.Location = new Point(786, 30);
        barChart.Location = new Point(18, 135);
        barChart.Size = new Size(500, 370);
        barChart.Title = "Orders by day";
        pieChart.Location = new Point(530, 135);
        pieChart.Size = new Size(490, 370);
        pieChart.Title = "Revenue by category";
        // StatisticsForm
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1085, 640);
        Controls.Add(lblTitle);
        Controls.Add(lblFrom);
        Controls.Add(dtpFromDate);
        Controls.Add(lblTo);
        Controls.Add(dtpToDate);
        Controls.Add(btnRefresh);
        Controls.Add(grpDashboard);
        Name = "StatisticsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Statistics Dashboard";
        Load += StatisticsForm_Load;
        grpDashboard.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private static Panel CreateCard(string caption, out Label captionLabel, out Label valueLabel)
    {
        Panel card = new() { Size = new Size(238, 78), BackColor = Color.FromArgb(239, 246, 255), BorderStyle = BorderStyle.FixedSingle };
        captionLabel = new Label { AutoSize = true, Location = new Point(14, 10), Text = caption, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        valueLabel = new Label { AutoSize = true, Location = new Point(14, 32), Text = "0", ForeColor = Color.FromArgb(30, 64, 175), Font = new Font("Segoe UI Semibold", 17F) };
        card.Controls.Add(captionLabel);
        card.Controls.Add(valueLabel);
        return card;
    }
}
