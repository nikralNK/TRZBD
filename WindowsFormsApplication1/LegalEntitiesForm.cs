using System.Data;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApplication1;

public class LegalEntitiesForm : Form
{
    private readonly DataTable legalEntitiesTable = new();
    private readonly BindingSource legalEntitiesBindingSource = new();
    private SqlDataAdapter? legalEntitiesAdapter;
    private DataGridView legalEntitiesDataGridView = null!;
    private BindingNavigator legalEntitiesBindingNavigator = null!;
    private ToolStripButton saveToolStripButton = null!;

    public LegalEntitiesForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadLegalEntities();
    }

    private void InitializeComponent()
    {
        legalEntitiesDataGridView = new DataGridView();
        legalEntitiesBindingNavigator = new BindingNavigator(true);
        saveToolStripButton = new ToolStripButton();

        ((System.ComponentModel.ISupportInitialize)legalEntitiesDataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)legalEntitiesBindingNavigator).BeginInit();
        legalEntitiesBindingNavigator.SuspendLayout();
        SuspendLayout();

        legalEntitiesDataGridView.AllowUserToAddRows = true;
        legalEntitiesDataGridView.AllowUserToDeleteRows = true;
        legalEntitiesDataGridView.AutoGenerateColumns = false;
        legalEntitiesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        legalEntitiesDataGridView.DataSource = legalEntitiesBindingSource;
        legalEntitiesDataGridView.Dock = DockStyle.Fill;
        legalEntitiesDataGridView.Location = new Point(0, 25);
        legalEntitiesDataGridView.Name = "legalEntitiesDataGridView";
        legalEntitiesDataGridView.Size = new Size(820, 335);
        legalEntitiesDataGridView.TabIndex = 1;

        saveToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveToolStripButton.Name = "saveToolStripButton";
        saveToolStripButton.Size = new Size(70, 22);
        saveToolStripButton.Text = "Сохранить";
        saveToolStripButton.Click += saveToolStripButton_Click;

        legalEntitiesBindingNavigator.BindingSource = legalEntitiesBindingSource;
        legalEntitiesBindingNavigator.CountItem = null;
        legalEntitiesBindingNavigator.Dock = DockStyle.Top;
        legalEntitiesBindingNavigator.Items.Add(new ToolStripSeparator());
        legalEntitiesBindingNavigator.Items.Add(saveToolStripButton);
        legalEntitiesBindingNavigator.Location = new Point(0, 0);
        legalEntitiesBindingNavigator.Name = "legalEntitiesBindingNavigator";
        legalEntitiesBindingNavigator.Size = new Size(820, 25);
        legalEntitiesBindingNavigator.TabIndex = 0;
        legalEntitiesBindingNavigator.Text = "legalEntitiesBindingNavigator";

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 360);
        Controls.Add(legalEntitiesDataGridView);
        Controls.Add(legalEntitiesBindingNavigator);
        Name = "LegalEntitiesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Юридические лица";

        ((System.ComponentModel.ISupportInitialize)legalEntitiesDataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)legalEntitiesBindingNavigator).EndInit();
        legalEntitiesBindingNavigator.ResumeLayout(false);
        legalEntitiesBindingNavigator.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void LoadLegalEntities()
    {
        legalEntitiesAdapter = CreateLegalEntitiesAdapter();
        legalEntitiesTable.Clear();
        legalEntitiesAdapter.Fill(legalEntitiesTable);
        legalEntitiesBindingSource.DataSource = legalEntitiesTable;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        legalEntitiesDataGridView.Columns.Clear();

        legalEntitiesDataGridView.Columns.Add(new DataGridViewComboBoxColumn
        {
            DataPropertyName = "КодПоставщика",
            DataSource = LoadSupplierLookup(),
            DisplayMember = "Поставщик",
            HeaderText = "Код поставщика",
            Name = "supplierCodeColumn",
            ValueMember = "КодПоставщика"
        });

        legalEntitiesDataGridView.Columns.Add(CreateTextColumn("Название", "Название"));
        legalEntitiesDataGridView.Columns.Add(CreateTextColumn("ИНН", "ИНН"));
        legalEntitiesDataGridView.Columns.Add(CreateTextColumn("Телефон", "Телефон"));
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

    private static SqlDataAdapter CreateLegalEntitiesAdapter()
    {
        var connection = new SqlConnection(AppDatabase.ConnectionString);
        var adapter = new SqlDataAdapter(
            "SELECT КодПоставщика, Название, ИНН, Телефон FROM dbo.ЮридическиеЛица ORDER BY КодПоставщика",
            connection);

        adapter.InsertCommand = new SqlCommand(
            "INSERT INTO dbo.ЮридическиеЛица (КодПоставщика, Название, ИНН, Телефон) VALUES (@КодПоставщика, @Название, @ИНН, @Телефон)",
            connection);
        adapter.InsertCommand.Parameters.Add("@КодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        adapter.InsertCommand.Parameters.Add("@Название", SqlDbType.NVarChar, 100, "Название");
        adapter.InsertCommand.Parameters.Add("@ИНН", SqlDbType.NVarChar, 20, "ИНН");
        adapter.InsertCommand.Parameters.Add("@Телефон", SqlDbType.NVarChar, 30, "Телефон");

        adapter.UpdateCommand = new SqlCommand(
            "UPDATE dbo.ЮридическиеЛица SET Название = @Название, ИНН = @ИНН, Телефон = @Телефон WHERE КодПоставщика = @OriginalКодПоставщика",
            connection);
        adapter.UpdateCommand.Parameters.Add("@Название", SqlDbType.NVarChar, 100, "Название");
        adapter.UpdateCommand.Parameters.Add("@ИНН", SqlDbType.NVarChar, 20, "ИНН");
        adapter.UpdateCommand.Parameters.Add("@Телефон", SqlDbType.NVarChar, 30, "Телефон");
        var updateKeyParameter = adapter.UpdateCommand.Parameters.Add("@OriginalКодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        updateKeyParameter.SourceVersion = DataRowVersion.Original;

        adapter.DeleteCommand = new SqlCommand(
            "DELETE FROM dbo.ЮридическиеЛица WHERE КодПоставщика = @OriginalКодПоставщика",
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
            legalEntitiesBindingSource.EndEdit();
            legalEntitiesAdapter?.Update(legalEntitiesTable);
            MessageBox.Show("Изменения сохранены.", "Юридические лица", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
