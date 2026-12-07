using Microsoft.Data.SqlClient;
using System.Data;
using WinFormsApp1.Controls;

namespace WinFormsApp1;

public partial class StatisticsForm : Form
{
    public StatisticsForm()
    {
        InitializeComponent();
    }

    private void StatisticsForm_Load(object? sender, EventArgs e)
    {
        dtpToDate.Value = DateTime.Now;
        SetDefaultFromDate();
        LoadStatistics();
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        DateTime fromDate = dtpFromDate.Value.Date;
        DateTime toDate = dtpToDate.Value.Date.AddDays(1);

        if (fromDate >= toDate)
        {
            MessageBox.Show("The start date must be before the end date.", "Invalid date range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using SqlConnection connection = new(DatabaseHelper.ConnectionString);
            connection.Open();

            LoadSummary(connection, fromDate, toDate);
            LoadReportGroupCharts(connection, fromDate, toDate);
        }
        catch (Exception ex)
        {
            ResetStatistics();
            MessageBox.Show("Unable to load statistics:\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSummary(SqlConnection connection, DateTime fromDate, DateTime toDate)
    {
        using SqlCommand command = CreateDateCommand(SummaryQuery, connection, fromDate, toDate);
        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return;
        }

        int totalOrders = Convert.ToInt32(reader.GetValue(0));
        decimal totalRevenue = Convert.ToDecimal(reader.GetValue(1));
        int totalCustomers = Convert.ToInt32(reader.GetValue(2));
        decimal averageOrder = Convert.ToDecimal(reader.GetValue(3));
        lblTotalOrders.Text = totalOrders.ToString("N0");
        lblTotalRevenue.Text = totalRevenue.ToString("N0") + " ₫";
        lblTotalCustomers.Text = totalCustomers.ToString("N0");
        lblAverageOrder.Text = averageOrder.ToString("N0") + " ₫";
    }

    private void LoadReportGroupCharts(SqlConnection connection, DateTime fromDate, DateTime toDate)
    {
        List<string> labels = [];
        List<double> values = [];
        using SqlCommand command = CreateDateCommand(ReportGroupsQuery, connection, fromDate, toDate);
        using SqlDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            labels.Add("Daily Orders");
            values.Add(Convert.ToDouble(reader.GetValue(0), System.Globalization.CultureInfo.InvariantCulture));
            labels.Add("Sales Summary");
            values.Add(Convert.ToDouble(reader.GetValue(1), System.Globalization.CultureInfo.InvariantCulture));
            labels.Add("Customer Orders");
            values.Add(Convert.ToDouble(reader.GetValue(2), System.Globalization.CultureInfo.InvariantCulture));
            labels.Add("Menu Item Sales");
            values.Add(Convert.ToDouble(reader.GetValue(3), System.Globalization.CultureInfo.InvariantCulture));
        }

        barChart.SetData(labels, values);
        pieChart.SetData(labels, values);
        barChart.Title = "Rows returned by report group";
        pieChart.Title = "Row distribution by report group";
        barChart.Invalidate();
        pieChart.Invalidate();
    }

    private void SetDefaultFromDate()
    {
        try
        {
            using SqlConnection connection = new(DatabaseHelper.ConnectionString);
            connection.Open();
            using SqlCommand command = new("SELECT MIN(Order_Date) FROM [Order]", connection);
            object? result = command.ExecuteScalar();
            if (result is not null && result != DBNull.Value)
            {
                DateTime firstOrderDate = Convert.ToDateTime(result);
                dtpFromDate.Value = firstOrderDate.Date;
                return;
            }
        }
        catch
        {
            // LoadStatistics displays the connection error and the date picker keeps its default value.
        }

        dtpFromDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
    }

    private static SqlCommand CreateDateCommand(string query, SqlConnection connection, DateTime fromDate, DateTime toDate)
    {
        SqlCommand command = new(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = fromDate;
        command.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value = toDate;
        return command;
    }

    private void ResetStatistics()
    {
        lblTotalOrders.Text = "0";
        lblTotalRevenue.Text = "0 ₫";
        lblTotalCustomers.Text = "0";
        lblAverageOrder.Text = "0 ₫";
        barChart.SetData([], []);
        pieChart.SetData([], []);
    }

    private const string SummaryQuery = @"
        SELECT COUNT(o.Order_ID),
               COALESCE(SUM(o.Total_Amount), 0),
               COUNT(DISTINCT o.Customer_ID),
               COALESCE(AVG(o.Total_Amount), 0)
        FROM [Order] o
        WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate";

    private const string ReportGroupsQuery = @"
        SELECT
            (SELECT COUNT(*)
             FROM
             (
                 SELECT CAST(o.Order_Date AS date) AS OrderDay
                 FROM [Order] o
                 WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
                 GROUP BY CAST(o.Order_Date AS date)
             ) AS DailyOrderRows),
            (SELECT CASE WHEN EXISTS
             (
                 SELECT 1
                 FROM [Order] o
                 WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
             ) THEN 1 ELSE 0 END),
            (SELECT COUNT(*)
             FROM
             (
                 SELECT DISTINCT o.Customer_ID
                 FROM [Order] o
                 WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
                   AND o.Customer_ID IS NOT NULL
             ) AS CustomerOrderRows),
            (SELECT COUNT(*)
             FROM
             (
                 SELECT DISTINCT od.Item_ID
                 FROM Order_Detail od
                 INNER JOIN [Order] o ON od.Order_ID = o.Order_ID
                 WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
             ) AS MenuItemSalesRows)";
}
