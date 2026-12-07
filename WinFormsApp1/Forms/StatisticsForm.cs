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
            int dayCount = LoadChart(connection, DailyOrdersQuery, fromDate, toDate, barChart);
            int categoryCount = LoadChart(connection, CategoryRevenueQuery, fromDate, toDate, pieChart);
            barChart.Title = dayCount == 1 ? "Orders by day (1 day with data)" : "Orders by day";
            pieChart.Title = categoryCount == 1 ? "Revenue by category (1 category)" : "Revenue by category";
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

    private static int LoadChart(SqlConnection connection, string query, DateTime fromDate, DateTime toDate, StatisticsChart chart)
    {
        List<string> labels = [];
        List<double> values = [];
        using SqlCommand command = CreateDateCommand(query, connection, fromDate, toDate);
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            labels.Add(reader.GetString(0));
            values.Add(Convert.ToDouble(reader.GetValue(1), System.Globalization.CultureInfo.InvariantCulture));
        }

        chart.SetData(labels, values);

        return labels.Count;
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

    private const string DailyOrdersQuery = @"
        SELECT CONVERT(varchar(10), CAST(o.Order_Date AS date), 103),
               COUNT(o.Order_ID)
        FROM [Order] o
        WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
        GROUP BY CAST(o.Order_Date AS date)
        ORDER BY CAST(o.Order_Date AS date)";

    private const string CategoryRevenueQuery = @"
        SELECT COALESCE(NULLIF(m.Category, ''), 'Other'),
               SUM(od.Quantity * m.Price)
        FROM Menu_Item m
        INNER JOIN Order_Detail od ON m.Item_ID = od.Item_ID
        INNER JOIN [Order] o ON od.Order_ID = o.Order_ID
        WHERE o.Order_Date >= @FromDate AND o.Order_Date < @ToDate
        GROUP BY COALESCE(NULLIF(m.Category, ''), 'Other')
        ORDER BY SUM(od.Quantity * m.Price) DESC";
}
