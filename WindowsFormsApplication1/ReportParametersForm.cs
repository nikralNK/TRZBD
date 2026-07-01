namespace WindowsFormsApplication1;

public class ReportParametersForm : Form
{
    private NumericUpDown contractNumberNumericUpDown = null!;
    private DateTimePicker dateFromPicker = null!;
    private DateTimePicker dateToPicker = null!;
    private Button contractNumberReportButton = null!;
    private Button dateRangeReportButton = null!;

    public ReportParametersForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        contractNumberNumericUpDown = new NumericUpDown();
        dateFromPicker = new DateTimePicker();
        dateToPicker = new DateTimePicker();
        contractNumberReportButton = new Button();
        dateRangeReportButton = new Button();

        ((System.ComponentModel.ISupportInitialize)contractNumberNumericUpDown).BeginInit();
        SuspendLayout();

        Controls.Add(CreateLabel("Номер договора", 24, 30));
        contractNumberNumericUpDown.Location = new Point(160, 28);
        contractNumberNumericUpDown.Maximum = 1000000;
        contractNumberNumericUpDown.Name = "contractNumberNumericUpDown";
        contractNumberNumericUpDown.Size = new Size(120, 23);
        contractNumberNumericUpDown.Value = 3;
        Controls.Add(contractNumberNumericUpDown);

        contractNumberReportButton.Location = new Point(310, 24);
        contractNumberReportButton.Name = "contractNumberReportButton";
        contractNumberReportButton.Size = new Size(360, 32);
        contractNumberReportButton.Text = "Сформировать данные о договорах, номера которых больше указанного";
        contractNumberReportButton.UseVisualStyleBackColor = true;
        contractNumberReportButton.Click += contractNumberReportButton_Click;
        Controls.Add(contractNumberReportButton);

        Controls.Add(CreateLabel("Продукция поставлена с", 24, 105));
        dateFromPicker.Format = DateTimePickerFormat.Short;
        dateFromPicker.Location = new Point(210, 102);
        dateFromPicker.Name = "dateFromPicker";
        dateFromPicker.Size = new Size(120, 23);
        dateFromPicker.Value = new DateTime(1999, 9, 3);
        Controls.Add(dateFromPicker);

        Controls.Add(CreateLabel("по", 350, 105));
        dateToPicker.Format = DateTimePickerFormat.Short;
        dateToPicker.Location = new Point(380, 102);
        dateToPicker.Name = "dateToPicker";
        dateToPicker.Size = new Size(120, 23);
        dateToPicker.Value = new DateTime(1999, 9, 30);
        Controls.Add(dateToPicker);

        dateRangeReportButton.Location = new Point(24, 150);
        dateRangeReportButton.Name = "dateRangeReportButton";
        dateRangeReportButton.Size = new Size(646, 38);
        dateRangeReportButton.Text = "Сформировать данные о договорах, заключенных в течение указанного периода времени";
        dateRangeReportButton.UseVisualStyleBackColor = true;
        dateRangeReportButton.Click += dateRangeReportButton_Click;
        Controls.Add(dateRangeReportButton);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 230);
        Name = "ReportParametersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчеты по поставкам";

        ((System.ComponentModel.ISupportInitialize)contractNumberNumericUpDown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static Label CreateLabel(string text, int x, int y)
    {
        return new Label
        {
            AutoSize = true,
            Location = new Point(x, y),
            Text = text
        };
    }

    private void contractNumberReportButton_Click(object? sender, EventArgs e)
    {
        var report = ReportViewerForm.CreateContractsGreaterThanReport((int)contractNumberNumericUpDown.Value);
        report.MdiParent = MdiParent;
        report.Show();
    }

    private void dateRangeReportButton_Click(object? sender, EventArgs e)
    {
        if (dateFromPicker.Value.Date > dateToPicker.Value.Date)
        {
            MessageBox.Show("Начальная дата не должна быть позже конечной.", "Период отчета", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var report = ReportViewerForm.CreateContractsByDateReport(dateFromPicker.Value.Date, dateToPicker.Value.Date);
        report.MdiParent = MdiParent;
        report.Show();
    }
}
