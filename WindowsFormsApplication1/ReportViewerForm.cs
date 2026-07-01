using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApplication1;

public class ReportViewerForm : Form
{
    private readonly string procedureName;
    private readonly IReadOnlyList<SqlParameter> parameters;
    private readonly DataTable reportTable = new();
    private DataGridView reportDataGridView = null!;
    private ToolStrip toolStrip = null!;
    private ToolStripButton refreshButton = null!;
    private ToolStripButton exportButton = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel rowsStatusLabel = null!;
    private ToolStripStatusLabel totalsStatusLabel = null!;

    public ReportViewerForm(string title, string procedureName, IReadOnlyList<SqlParameter>? parameters = null)
    {
        Text = title;
        this.procedureName = procedureName;
        this.parameters = parameters ?? Array.Empty<SqlParameter>();
        InitializeComponent();
    }

    public static ReportViewerForm CreateContractsReport()
    {
        return new ReportViewerForm("Отчет: договоры", "dbo.sp_dgvr_sum");
    }

    public static ReportViewerForm CreateContractsGreaterThanReport(int minNumber)
    {
        return new ReportViewerForm(
            $"Отчет: договоры с номером больше {minNumber}",
            "dbo.sp_dgvr_sum1",
            new[] { new SqlParameter("@dgvrNumber", SqlDbType.Int) { Value = minNumber } });
    }

    public static ReportViewerForm CreateContractsByDateReport(DateTime dateFrom, DateTime dateTo)
    {
        return new ReportViewerForm(
            $"Отчет: договоры с {dateFrom:d} по {dateTo:d}",
            "dbo.sp_dgvr_agr",
            new[]
            {
                new SqlParameter("@date1", SqlDbType.Date) { Value = dateFrom.Date },
                new SqlParameter("@date2", SqlDbType.Date) { Value = dateTo.Date }
            });
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadReport();
    }

    private void InitializeComponent()
    {
        toolStrip = new ToolStrip();
        refreshButton = new ToolStripButton();
        exportButton = new ToolStripButton();
        reportDataGridView = new DataGridView();
        statusStrip = new StatusStrip();
        rowsStatusLabel = new ToolStripStatusLabel();
        totalsStatusLabel = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)reportDataGridView).BeginInit();
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        refreshButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        refreshButton.Text = "Обновить";
        refreshButton.Click += refreshButton_Click;

        exportButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        exportButton.Text = "Экспорт CSV";
        exportButton.Click += exportButton_Click;

        toolStrip.Items.Add(refreshButton);
        toolStrip.Items.Add(exportButton);
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(820, 25);
        toolStrip.TabIndex = 0;

        reportDataGridView.AllowUserToAddRows = false;
        reportDataGridView.AllowUserToDeleteRows = false;
        reportDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        reportDataGridView.DataSource = reportTable;
        reportDataGridView.Dock = DockStyle.Fill;
        reportDataGridView.Location = new Point(0, 25);
        reportDataGridView.Name = "reportDataGridView";
        reportDataGridView.ReadOnly = true;
        reportDataGridView.Size = new Size(820, 403);
        reportDataGridView.TabIndex = 1;

        rowsStatusLabel.Text = "Строк: 0";
        totalsStatusLabel.Spring = true;
        totalsStatusLabel.TextAlign = ContentAlignment.MiddleRight;

        statusStrip.Items.Add(rowsStatusLabel);
        statusStrip.Items.Add(totalsStatusLabel);
        statusStrip.Location = new Point(0, 428);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(820, 22);
        statusStrip.TabIndex = 2;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 450);
        Controls.Add(reportDataGridView);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Name = "ReportViewerForm";
        StartPosition = FormStartPosition.CenterParent;

        ((System.ComponentModel.ISupportInitialize)reportDataGridView).EndInit();
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void LoadReport()
    {
        try
        {
            using var connection = new SqlConnection(AppDatabase.ConnectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            foreach (var sourceParameter in parameters)
            {
                command.Parameters.Add(CloneParameter(sourceParameter));
            }

            using var adapter = new SqlDataAdapter(command);
            reportTable.Clear();
            adapter.Fill(reportTable);
            UpdateStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static SqlParameter CloneParameter(SqlParameter parameter)
    {
        return new SqlParameter(parameter.ParameterName, parameter.SqlDbType)
        {
            Direction = parameter.Direction,
            Value = parameter.Value
        };
    }

    private void UpdateStatus()
    {
        rowsStatusLabel.Text = $"Строк: {reportTable.Rows.Count}";

        var quantity = reportTable.AsEnumerable()
            .Where(row => !row.IsNull("Количество"))
            .Sum(row => Convert.ToInt32(row["Количество"]));
        var amount = reportTable.AsEnumerable()
            .Where(row => !row.IsNull("СуммаПоставки"))
            .Sum(row => Convert.ToDecimal(row["СуммаПоставки"]));

        totalsStatusLabel.Text = $"Всего единиц: {quantity}; сумма поставки: {amount:N2}";
    }

    private void refreshButton_Click(object? sender, EventArgs e)
    {
        LoadReport();
    }

    private void exportButton_Click(object? sender, EventArgs e)
    {
        if (reportTable.Rows.Count == 0)
        {
            MessageBox.Show("В отчете нет данных для экспорта.", "Экспорт CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = SanitizeFileName(Text) + ".csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, BuildCsv(), Encoding.UTF8);
        MessageBox.Show("Отчет сохранен.", "Экспорт CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private string BuildCsv()
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(";", reportTable.Columns.Cast<DataColumn>().Select(column => EscapeCsv(column.ColumnName))));

        foreach (DataRow row in reportTable.Rows)
        {
            builder.AppendLine(string.Join(";", reportTable.Columns.Cast<DataColumn>().Select(column => EscapeCsv(row[column]))));
        }

        return builder.ToString();
    }

    private static string EscapeCsv(object? value)
    {
        var text = Convert.ToString(value) ?? string.Empty;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    private static string SanitizeFileName(string fileName)
    {
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            fileName = fileName.Replace(invalidChar, '_');
        }

        return fileName;
    }
}
