using System.Data;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApplication1;

public class SuppliersForm : Form
{
    private readonly DataTable suppliersTable = new();
    private readonly BindingSource suppliersBindingSource = new();
    private SqlDataAdapter? suppliersAdapter;
    private DataGridView suppliersDataGridView = null!;
    private BindingNavigator suppliersBindingNavigator = null!;
    private ToolStripButton saveToolStripButton = null!;

    public SuppliersForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadSuppliers();
    }

    private void InitializeComponent()
    {
        suppliersDataGridView = new DataGridView();
        suppliersBindingNavigator = new BindingNavigator(true);
        saveToolStripButton = new ToolStripButton();

        ((System.ComponentModel.ISupportInitialize)suppliersDataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)suppliersBindingNavigator).BeginInit();
        suppliersBindingNavigator.SuspendLayout();
        SuspendLayout();

        suppliersDataGridView.AllowUserToAddRows = true;
        suppliersDataGridView.AllowUserToDeleteRows = true;
        suppliersDataGridView.AutoGenerateColumns = true;
        suppliersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        suppliersDataGridView.DataSource = suppliersBindingSource;
        suppliersDataGridView.Dock = DockStyle.Fill;
        suppliersDataGridView.Location = new Point(0, 25);
        suppliersDataGridView.Name = "suppliersDataGridView";
        suppliersDataGridView.Size = new Size(720, 335);
        suppliersDataGridView.TabIndex = 1;

        saveToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveToolStripButton.Name = "saveToolStripButton";
        saveToolStripButton.Size = new Size(70, 22);
        saveToolStripButton.Text = "Сохранить";
        saveToolStripButton.Click += saveToolStripButton_Click;

        suppliersBindingNavigator.BindingSource = suppliersBindingSource;
        suppliersBindingNavigator.CountItem = null;
        suppliersBindingNavigator.Dock = DockStyle.Top;
        suppliersBindingNavigator.Items.Add(new ToolStripSeparator());
        suppliersBindingNavigator.Items.Add(saveToolStripButton);
        suppliersBindingNavigator.Location = new Point(0, 0);
        suppliersBindingNavigator.Name = "suppliersBindingNavigator";
        suppliersBindingNavigator.Size = new Size(720, 25);
        suppliersBindingNavigator.TabIndex = 0;
        suppliersBindingNavigator.Text = "suppliersBindingNavigator";

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 360);
        Controls.Add(suppliersDataGridView);
        Controls.Add(suppliersBindingNavigator);
        Name = "SuppliersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Поставщики";

        ((System.ComponentModel.ISupportInitialize)suppliersDataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)suppliersBindingNavigator).EndInit();
        suppliersBindingNavigator.ResumeLayout(false);
        suppliersBindingNavigator.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void LoadSuppliers()
    {
        suppliersAdapter = CreateSuppliersAdapter();
        suppliersTable.Clear();
        suppliersAdapter.Fill(suppliersTable);
        suppliersBindingSource.DataSource = suppliersTable;
    }

    private static SqlDataAdapter CreateSuppliersAdapter()
    {
        var connection = new SqlConnection(AppDatabase.ConnectionString);
        var adapter = new SqlDataAdapter(
            "SELECT КодПоставщика, Адрес, Примечание FROM dbo.Поставщики ORDER BY КодПоставщика",
            connection);

        adapter.InsertCommand = new SqlCommand(
            "INSERT INTO dbo.Поставщики (КодПоставщика, Адрес, Примечание) VALUES (@КодПоставщика, @Адрес, @Примечание)",
            connection);
        adapter.InsertCommand.Parameters.Add("@КодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        adapter.InsertCommand.Parameters.Add("@Адрес", SqlDbType.NVarChar, 200, "Адрес");
        adapter.InsertCommand.Parameters.Add("@Примечание", SqlDbType.NVarChar, 200, "Примечание");

        adapter.UpdateCommand = new SqlCommand(
            "UPDATE dbo.Поставщики SET Адрес = @Адрес, Примечание = @Примечание WHERE КодПоставщика = @OriginalКодПоставщика",
            connection);
        adapter.UpdateCommand.Parameters.Add("@Адрес", SqlDbType.NVarChar, 200, "Адрес");
        adapter.UpdateCommand.Parameters.Add("@Примечание", SqlDbType.NVarChar, 200, "Примечание");
        var updateKeyParameter = adapter.UpdateCommand.Parameters.Add("@OriginalКодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        updateKeyParameter.SourceVersion = DataRowVersion.Original;

        adapter.DeleteCommand = new SqlCommand(
            "DELETE FROM dbo.Поставщики WHERE КодПоставщика = @OriginalКодПоставщика",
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
            suppliersBindingSource.EndEdit();
            suppliersAdapter?.Update(suppliersTable);
            MessageBox.Show("Изменения сохранены.", "Поставщики", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
