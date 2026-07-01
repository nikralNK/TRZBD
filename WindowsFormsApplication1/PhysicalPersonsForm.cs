using System.Data;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApplication1;

public class PhysicalPersonsForm : Form
{
    private readonly DataTable physicalPersonsTable = new();
    private readonly BindingSource physicalPersonsBindingSource = new();
    private SqlDataAdapter? physicalPersonsAdapter;
    private DataGridView physicalPersonsDataGridView = null!;
    private BindingNavigator physicalPersonsBindingNavigator = null!;
    private ToolStripButton saveToolStripButton = null!;

    public PhysicalPersonsForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadPhysicalPersons();
    }

    private void InitializeComponent()
    {
        physicalPersonsDataGridView = new DataGridView();
        physicalPersonsBindingNavigator = new BindingNavigator(true);
        saveToolStripButton = new ToolStripButton();

        ((System.ComponentModel.ISupportInitialize)physicalPersonsDataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)physicalPersonsBindingNavigator).BeginInit();
        physicalPersonsBindingNavigator.SuspendLayout();
        SuspendLayout();

        physicalPersonsDataGridView.AllowUserToAddRows = true;
        physicalPersonsDataGridView.AllowUserToDeleteRows = true;
        physicalPersonsDataGridView.AutoGenerateColumns = false;
        physicalPersonsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        physicalPersonsDataGridView.DataSource = physicalPersonsBindingSource;
        physicalPersonsDataGridView.Dock = DockStyle.Fill;
        physicalPersonsDataGridView.Location = new Point(0, 25);
        physicalPersonsDataGridView.Name = "physicalPersonsDataGridView";
        physicalPersonsDataGridView.Size = new Size(820, 335);
        physicalPersonsDataGridView.TabIndex = 1;

        saveToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveToolStripButton.Name = "saveToolStripButton";
        saveToolStripButton.Size = new Size(70, 22);
        saveToolStripButton.Text = "Сохранить";
        saveToolStripButton.Click += saveToolStripButton_Click;

        physicalPersonsBindingNavigator.BindingSource = physicalPersonsBindingSource;
        physicalPersonsBindingNavigator.CountItem = null;
        physicalPersonsBindingNavigator.Dock = DockStyle.Top;
        physicalPersonsBindingNavigator.Items.Add(new ToolStripSeparator());
        physicalPersonsBindingNavigator.Items.Add(saveToolStripButton);
        physicalPersonsBindingNavigator.Location = new Point(0, 0);
        physicalPersonsBindingNavigator.Name = "physicalPersonsBindingNavigator";
        physicalPersonsBindingNavigator.Size = new Size(820, 25);
        physicalPersonsBindingNavigator.TabIndex = 0;
        physicalPersonsBindingNavigator.Text = "physicalPersonsBindingNavigator";

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 360);
        Controls.Add(physicalPersonsDataGridView);
        Controls.Add(physicalPersonsBindingNavigator);
        Name = "PhysicalPersonsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Физические лица";

        ((System.ComponentModel.ISupportInitialize)physicalPersonsDataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)physicalPersonsBindingNavigator).EndInit();
        physicalPersonsBindingNavigator.ResumeLayout(false);
        physicalPersonsBindingNavigator.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void LoadPhysicalPersons()
    {
        physicalPersonsAdapter = CreatePhysicalPersonsAdapter();
        physicalPersonsTable.Clear();
        physicalPersonsAdapter.Fill(physicalPersonsTable);
        physicalPersonsBindingSource.DataSource = physicalPersonsTable;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        physicalPersonsDataGridView.Columns.Clear();

        physicalPersonsDataGridView.Columns.Add(new DataGridViewComboBoxColumn
        {
            DataPropertyName = "КодПоставщика",
            DataSource = LoadSupplierLookup(),
            DisplayMember = "Поставщик",
            HeaderText = "Код поставщика",
            Name = "supplierCodeColumn",
            ValueMember = "КодПоставщика"
        });

        physicalPersonsDataGridView.Columns.Add(CreateTextColumn("Фамилия", "Фамилия"));
        physicalPersonsDataGridView.Columns.Add(CreateTextColumn("Имя", "Имя"));
        physicalPersonsDataGridView.Columns.Add(CreateTextColumn("Отчество", "Отчество"));
        physicalPersonsDataGridView.Columns.Add(CreateTextColumn("НомерСвидетельства", "Номер свидетельства"));
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string dataPropertyName, string headerText)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = dataPropertyName,
            HeaderText = headerText,
            Name = dataPropertyName + "Column"
        };
    }

    private static DataTable LoadSupplierLookup()
    {
        using var connection = new SqlConnection(AppDatabase.ConnectionString);
        using var adapter = new SqlDataAdapter(
            "SELECT КодПоставщика, CONCAT(КодПоставщика, N' - ', ISNULL(Адрес, N'')) AS Поставщик FROM dbo.Поставщики ORDER BY КодПоставщика",
            connection);

        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    private static SqlDataAdapter CreatePhysicalPersonsAdapter()
    {
        var connection = new SqlConnection(AppDatabase.ConnectionString);
        var adapter = new SqlDataAdapter(
            "SELECT КодПоставщика, Фамилия, Имя, Отчество, НомерСвидетельства FROM dbo.ФизическиеЛица ORDER BY КодПоставщика",
            connection);

        adapter.InsertCommand = new SqlCommand(
            "INSERT INTO dbo.ФизическиеЛица (КодПоставщика, Фамилия, Имя, Отчество, НомерСвидетельства) VALUES (@КодПоставщика, @Фамилия, @Имя, @Отчество, @НомерСвидетельства)",
            connection);
        adapter.InsertCommand.Parameters.Add("@КодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        adapter.InsertCommand.Parameters.Add("@Фамилия", SqlDbType.NVarChar, 50, "Фамилия");
        adapter.InsertCommand.Parameters.Add("@Имя", SqlDbType.NVarChar, 50, "Имя");
        adapter.InsertCommand.Parameters.Add("@Отчество", SqlDbType.NVarChar, 50, "Отчество");
        adapter.InsertCommand.Parameters.Add("@НомерСвидетельства", SqlDbType.NVarChar, 30, "НомерСвидетельства");

        adapter.UpdateCommand = new SqlCommand(
            "UPDATE dbo.ФизическиеЛица SET Фамилия = @Фамилия, Имя = @Имя, Отчество = @Отчество, НомерСвидетельства = @НомерСвидетельства WHERE КодПоставщика = @OriginalКодПоставщика",
            connection);
        adapter.UpdateCommand.Parameters.Add("@Фамилия", SqlDbType.NVarChar, 50, "Фамилия");
        adapter.UpdateCommand.Parameters.Add("@Имя", SqlDbType.NVarChar, 50, "Имя");
        adapter.UpdateCommand.Parameters.Add("@Отчество", SqlDbType.NVarChar, 50, "Отчество");
        adapter.UpdateCommand.Parameters.Add("@НомерСвидетельства", SqlDbType.NVarChar, 30, "НомерСвидетельства");
        var updateKeyParameter = adapter.UpdateCommand.Parameters.Add("@OriginalКодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        updateKeyParameter.SourceVersion = DataRowVersion.Original;

        adapter.DeleteCommand = new SqlCommand(
            "DELETE FROM dbo.ФизическиеЛица WHERE КодПоставщика = @OriginalКодПоставщика",
            connection);
        var deleteKeyParameter = adapter.DeleteCommand.Parameters.Add("@OriginalКодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        deleteKeyParameter.SourceVersion = DataRowVersion.Original;

        return adapter;
    }

    private void saveToolStripButton_Click(object? sender, EventArgs e)
    {
        try
        {
            Validate();
            physicalPersonsBindingSource.EndEdit();
            physicalPersonsAdapter?.Update(physicalPersonsTable);
            MessageBox.Show("Изменения сохранены.", "Физические лица", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
