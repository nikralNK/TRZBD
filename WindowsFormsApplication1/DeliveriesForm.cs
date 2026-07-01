using System.Data;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApplication1;

public class DeliveriesForm : Form
{
    private readonly DataTable contractsTable = new();
    private readonly DataTable contractItemsTable = new();
    private readonly BindingSource contractsBindingSource = new();
    private readonly BindingSource contractItemsBindingSource = new();

    private SqlDataAdapter? contractsAdapter;
    private SqlDataAdapter? contractItemsAdapter;

    private TabControl tabControl = null!;
    private DataGridView contractsDataGridView = null!;
    private DataGridView contractItemsDataGridView = null!;
    private BindingNavigator contractsBindingNavigator = null!;
    private BindingNavigator contractItemsBindingNavigator = null!;
    private ToolStripButton saveContractsButton = null!;
    private ToolStripButton deleteContractButton = null!;
    private ToolStripButton saveItemsButton = null!;
    private ToolStripButton deleteItemButton = null!;
    private ComboBox newContractSupplierComboBox = null!;
    private NumericUpDown newContractNumberNumericUpDown = null!;
    private DateTimePicker newContractDateTimePicker = null!;
    private TextBox newContractCommentTextBox = null!;
    private Button addContractButton = null!;
    private ComboBox newItemProductComboBox = null!;
    private NumericUpDown newItemQuantityNumericUpDown = null!;
    private NumericUpDown newItemPriceNumericUpDown = null!;
    private Button addItemButton = null!;
    private TextBox totalQuantityTextBox = null!;
    private TextBox totalAmountTextBox = null!;

    public DeliveriesForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadContracts();
        LoadContractItems();
        LoadLookupsForNewRecords();
    }

    private void InitializeComponent()
    {
        tabControl = new TabControl();
        var contractsTabPage = new TabPage();
        var newContractTabPage = new TabPage();
        var itemsTabPage = new TabPage();

        contractsDataGridView = new DataGridView();
        contractItemsDataGridView = new DataGridView();
        contractsBindingNavigator = new BindingNavigator(true);
        contractItemsBindingNavigator = new BindingNavigator(true);
        saveContractsButton = new ToolStripButton();
        deleteContractButton = new ToolStripButton();
        saveItemsButton = new ToolStripButton();
        deleteItemButton = new ToolStripButton();
        newContractNumberNumericUpDown = new NumericUpDown();
        newContractDateTimePicker = new DateTimePicker();
        newContractSupplierComboBox = new ComboBox();
        newContractCommentTextBox = new TextBox();
        addContractButton = new Button();
        newItemProductComboBox = new ComboBox();
        newItemQuantityNumericUpDown = new NumericUpDown();
        newItemPriceNumericUpDown = new NumericUpDown();
        addItemButton = new Button();
        totalQuantityTextBox = new TextBox();
        totalAmountTextBox = new TextBox();

        ((System.ComponentModel.ISupportInitialize)contractsDataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)contractItemsDataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)contractsBindingNavigator).BeginInit();
        ((System.ComponentModel.ISupportInitialize)contractItemsBindingNavigator).BeginInit();
        ((System.ComponentModel.ISupportInitialize)newContractNumberNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)newItemQuantityNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)newItemPriceNumericUpDown).BeginInit();
        contractsBindingNavigator.SuspendLayout();
        contractItemsBindingNavigator.SuspendLayout();
        tabControl.SuspendLayout();
        contractsTabPage.SuspendLayout();
        newContractTabPage.SuspendLayout();
        itemsTabPage.SuspendLayout();
        SuspendLayout();

        tabControl.Controls.Add(contractsTabPage);
        tabControl.Controls.Add(newContractTabPage);
        tabControl.Controls.Add(itemsTabPage);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(900, 500);
        tabControl.TabIndex = 0;

        contractsTabPage.Controls.Add(contractsDataGridView);
        contractsTabPage.Controls.Add(contractsBindingNavigator);
        contractsTabPage.Location = new Point(4, 24);
        contractsTabPage.Name = "contractsTabPage";
        contractsTabPage.Padding = new Padding(3);
        contractsTabPage.Size = new Size(892, 472);
        contractsTabPage.TabIndex = 0;
        contractsTabPage.Text = "Список договоров";
        contractsTabPage.UseVisualStyleBackColor = true;

        contractsDataGridView.AllowUserToAddRows = true;
        contractsDataGridView.AllowUserToDeleteRows = true;
        contractsDataGridView.AutoGenerateColumns = false;
        contractsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        contractsDataGridView.DataSource = contractsBindingSource;
        contractsDataGridView.Dock = DockStyle.Fill;
        contractsDataGridView.Location = new Point(3, 28);
        contractsDataGridView.Name = "contractsDataGridView";
        contractsDataGridView.Size = new Size(886, 441);
        contractsDataGridView.TabIndex = 1;
        contractsDataGridView.SelectionChanged += contractsDataGridView_SelectionChanged;

        saveContractsButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveContractsButton.Text = "Сохранить";
        saveContractsButton.Click += saveContractsButton_Click;

        deleteContractButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        deleteContractButton.Text = "Удалить договор";
        deleteContractButton.Click += deleteContractButton_Click;

        contractsBindingNavigator.BindingSource = contractsBindingSource;
        contractsBindingNavigator.CountItem = null;
        contractsBindingNavigator.Dock = DockStyle.Top;
        contractsBindingNavigator.Items.Add(new ToolStripSeparator());
        contractsBindingNavigator.Items.Add(saveContractsButton);
        contractsBindingNavigator.Items.Add(deleteContractButton);
        contractsBindingNavigator.Location = new Point(3, 3);
        contractsBindingNavigator.Size = new Size(886, 25);

        newContractTabPage.Controls.Add(CreateLabel("Номер договора", 24, 28));
        newContractTabPage.Controls.Add(newContractNumberNumericUpDown);
        newContractTabPage.Controls.Add(CreateLabel("Дата договора", 24, 72));
        newContractTabPage.Controls.Add(newContractDateTimePicker);
        newContractTabPage.Controls.Add(CreateLabel("Поставщик", 24, 116));
        newContractTabPage.Controls.Add(newContractSupplierComboBox);
        newContractTabPage.Controls.Add(CreateLabel("Комментарий", 24, 160));
        newContractTabPage.Controls.Add(newContractCommentTextBox);
        newContractTabPage.Controls.Add(addContractButton);
        newContractTabPage.Location = new Point(4, 24);
        newContractTabPage.Name = "newContractTabPage";
        newContractTabPage.Padding = new Padding(3);
        newContractTabPage.Size = new Size(892, 472);
        newContractTabPage.TabIndex = 1;
        newContractTabPage.Text = "Новый договор";
        newContractTabPage.UseVisualStyleBackColor = true;

        newContractNumberNumericUpDown.Location = new Point(160, 26);
        newContractNumberNumericUpDown.Maximum = 1000000;
        newContractNumberNumericUpDown.Minimum = 1;
        newContractNumberNumericUpDown.Name = "newContractNumberNumericUpDown";
        newContractNumberNumericUpDown.Size = new Size(160, 23);
        newContractNumberNumericUpDown.Value = 1;

        newContractDateTimePicker.Format = DateTimePickerFormat.Short;
        newContractDateTimePicker.Location = new Point(160, 70);
        newContractDateTimePicker.Name = "newContractDateTimePicker";
        newContractDateTimePicker.Size = new Size(160, 23);

        newContractSupplierComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        newContractSupplierComboBox.Location = new Point(160, 114);
        newContractSupplierComboBox.Name = "newContractSupplierComboBox";
        newContractSupplierComboBox.Size = new Size(420, 23);

        newContractCommentTextBox.Location = new Point(160, 158);
        newContractCommentTextBox.Multiline = true;
        newContractCommentTextBox.Name = "newContractCommentTextBox";
        newContractCommentTextBox.Size = new Size(420, 90);

        addContractButton.Location = new Point(160, 270);
        addContractButton.Name = "addContractButton";
        addContractButton.Size = new Size(160, 32);
        addContractButton.Text = "Добавить договор";
        addContractButton.UseVisualStyleBackColor = true;
        addContractButton.Click += addContractButton_Click;

        itemsTabPage.Controls.Add(contractItemsDataGridView);
        itemsTabPage.Controls.Add(contractItemsBindingNavigator);
        itemsTabPage.Controls.Add(CreateLabel("Товар", 24, 352));
        itemsTabPage.Controls.Add(newItemProductComboBox);
        itemsTabPage.Controls.Add(CreateLabel("Количество", 310, 352));
        itemsTabPage.Controls.Add(newItemQuantityNumericUpDown);
        itemsTabPage.Controls.Add(CreateLabel("Цена", 510, 352));
        itemsTabPage.Controls.Add(newItemPriceNumericUpDown);
        itemsTabPage.Controls.Add(addItemButton);
        itemsTabPage.Controls.Add(CreateLabel("Всего единиц", 24, 414));
        itemsTabPage.Controls.Add(totalQuantityTextBox);
        itemsTabPage.Controls.Add(CreateLabel("Сумма поставки", 310, 414));
        itemsTabPage.Controls.Add(totalAmountTextBox);
        itemsTabPage.Location = new Point(4, 24);
        itemsTabPage.Name = "itemsTabPage";
        itemsTabPage.Padding = new Padding(3);
        itemsTabPage.Size = new Size(892, 472);
        itemsTabPage.TabIndex = 2;
        itemsTabPage.Text = "Список товаров";
        itemsTabPage.UseVisualStyleBackColor = true;

        contractItemsDataGridView.AllowUserToAddRows = true;
        contractItemsDataGridView.AllowUserToDeleteRows = true;
        contractItemsDataGridView.AutoGenerateColumns = false;
        contractItemsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        contractItemsDataGridView.DataSource = contractItemsBindingSource;
        contractItemsDataGridView.Location = new Point(3, 28);
        contractItemsDataGridView.Name = "contractItemsDataGridView";
        contractItemsDataGridView.Size = new Size(886, 300);
        contractItemsDataGridView.TabIndex = 1;

        saveItemsButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveItemsButton.Text = "Сохранить";
        saveItemsButton.Click += saveItemsButton_Click;

        deleteItemButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        deleteItemButton.Text = "Удалить товар";
        deleteItemButton.Click += deleteItemButton_Click;

        contractItemsBindingNavigator.BindingSource = contractItemsBindingSource;
        contractItemsBindingNavigator.CountItem = null;
        contractItemsBindingNavigator.Dock = DockStyle.Top;
        contractItemsBindingNavigator.Items.Add(new ToolStripSeparator());
        contractItemsBindingNavigator.Items.Add(saveItemsButton);
        contractItemsBindingNavigator.Items.Add(deleteItemButton);
        contractItemsBindingNavigator.Location = new Point(3, 3);
        contractItemsBindingNavigator.Size = new Size(886, 25);

        newItemProductComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        newItemProductComboBox.Location = new Point(74, 349);
        newItemProductComboBox.Name = "newItemProductComboBox";
        newItemProductComboBox.Size = new Size(200, 23);

        newItemQuantityNumericUpDown.Location = new Point(394, 350);
        newItemQuantityNumericUpDown.Maximum = 1000000;
        newItemQuantityNumericUpDown.Minimum = 1;
        newItemQuantityNumericUpDown.Name = "newItemQuantityNumericUpDown";
        newItemQuantityNumericUpDown.Size = new Size(90, 23);
        newItemQuantityNumericUpDown.Value = 1;

        newItemPriceNumericUpDown.DecimalPlaces = 2;
        newItemPriceNumericUpDown.Location = new Point(560, 350);
        newItemPriceNumericUpDown.Maximum = 100000000;
        newItemPriceNumericUpDown.Minimum = 1;
        newItemPriceNumericUpDown.Name = "newItemPriceNumericUpDown";
        newItemPriceNumericUpDown.Size = new Size(110, 23);
        newItemPriceNumericUpDown.Value = 1;

        addItemButton.Location = new Point(700, 345);
        addItemButton.Name = "addItemButton";
        addItemButton.Size = new Size(150, 32);
        addItemButton.Text = "Добавить товар";
        addItemButton.UseVisualStyleBackColor = true;
        addItemButton.Click += addItemButton_Click;

        totalQuantityTextBox.Location = new Point(126, 411);
        totalQuantityTextBox.Name = "totalQuantityTextBox";
        totalQuantityTextBox.ReadOnly = true;
        totalQuantityTextBox.Size = new Size(130, 23);

        totalAmountTextBox.Location = new Point(430, 411);
        totalAmountTextBox.Name = "totalAmountTextBox";
        totalAmountTextBox.ReadOnly = true;
        totalAmountTextBox.Size = new Size(160, 23);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Controls.Add(tabControl);
        Name = "DeliveriesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Поставки товаров";

        ((System.ComponentModel.ISupportInitialize)contractsDataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)contractItemsDataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)contractsBindingNavigator).EndInit();
        ((System.ComponentModel.ISupportInitialize)contractItemsBindingNavigator).EndInit();
        ((System.ComponentModel.ISupportInitialize)newContractNumberNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)newItemQuantityNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)newItemPriceNumericUpDown).EndInit();
        contractsBindingNavigator.ResumeLayout(false);
        contractsBindingNavigator.PerformLayout();
        contractItemsBindingNavigator.ResumeLayout(false);
        contractItemsBindingNavigator.PerformLayout();
        tabControl.ResumeLayout(false);
        contractsTabPage.ResumeLayout(false);
        contractsTabPage.PerformLayout();
        newContractTabPage.ResumeLayout(false);
        newContractTabPage.PerformLayout();
        itemsTabPage.ResumeLayout(false);
        itemsTabPage.PerformLayout();
        ResumeLayout(false);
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

    private void LoadContracts()
    {
        contractsAdapter = CreateContractsAdapter();
        contractsTable.Clear();
        contractsAdapter.Fill(contractsTable);
        contractsBindingSource.DataSource = contractsTable;
        ConfigureContractColumns();
    }

    private void LoadContractItems()
    {
        contractItemsAdapter = CreateContractItemsAdapter();
        contractItemsTable.Clear();
        contractItemsAdapter.Fill(contractItemsTable);
        contractItemsBindingSource.DataSource = contractItemsTable;
        ConfigureItemColumns();
        FilterItemsForSelectedContract();
    }

    private void LoadLookupsForNewRecords()
    {
        newContractSupplierComboBox.DataSource = LoadSupplierLookup();
        newContractSupplierComboBox.DisplayMember = "Поставщик";
        newContractSupplierComboBox.ValueMember = "КодПоставщика";

        newItemProductComboBox.DataSource = LoadProductLookup();
        newItemProductComboBox.DisplayMember = "Товар";
        newItemProductComboBox.ValueMember = "КодТовара";
    }

    private void ConfigureContractColumns()
    {
        contractsDataGridView.Columns.Clear();
        contractsDataGridView.Columns.Add(CreateTextColumn("НомерДоговора", "Номер"));
        contractsDataGridView.Columns.Add(CreateTextColumn("ДатаДоговора", "Дата"));
        contractsDataGridView.Columns.Add(new DataGridViewComboBoxColumn
        {
            DataPropertyName = "КодПоставщика",
            DataSource = LoadSupplierLookup(),
            DisplayMember = "Поставщик",
            HeaderText = "Поставщик",
            Name = "supplierCodeColumn",
            ValueMember = "КодПоставщика"
        });
        contractsDataGridView.Columns.Add(CreateTextColumn("Комментарий", "Комментарий"));
    }

    private void ConfigureItemColumns()
    {
        contractItemsDataGridView.Columns.Clear();
        contractItemsDataGridView.Columns.Add(CreateTextColumn("НомерДоговора", "Номер договора"));
        contractItemsDataGridView.Columns.Add(new DataGridViewComboBoxColumn
        {
            DataPropertyName = "КодТовара",
            DataSource = LoadProductLookup(),
            DisplayMember = "Товар",
            HeaderText = "Товар",
            Name = "productCodeColumn",
            ValueMember = "КодТовара"
        });
        contractItemsDataGridView.Columns.Add(CreateTextColumn("Количество", "Количество"));
        contractItemsDataGridView.Columns.Add(CreateTextColumn("Цена", "Цена"));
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

    private static DataTable LoadProductLookup()
    {
        using var connection = new SqlConnection(AppDatabase.ConnectionString);
        using var adapter = new SqlDataAdapter(
            "SELECT КодТовара, CONCAT(КодТовара, N' - ', Товар) AS Товар FROM dbo.Товары ORDER BY КодТовара",
            connection);

        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    private static SqlDataAdapter CreateContractsAdapter()
    {
        var connection = new SqlConnection(AppDatabase.ConnectionString);
        var adapter = new SqlDataAdapter(
            "SELECT НомерДоговора, ДатаДоговора, КодПоставщика, Комментарий FROM dbo.Договоры ORDER BY НомерДоговора",
            connection);

        adapter.InsertCommand = new SqlCommand(
            "INSERT INTO dbo.Договоры (НомерДоговора, ДатаДоговора, КодПоставщика, Комментарий) VALUES (@НомерДоговора, @ДатаДоговора, @КодПоставщика, @Комментарий)",
            connection);
        adapter.InsertCommand.Parameters.Add("@НомерДоговора", SqlDbType.Int, 0, "НомерДоговора");
        adapter.InsertCommand.Parameters.Add("@ДатаДоговора", SqlDbType.Date, 0, "ДатаДоговора");
        adapter.InsertCommand.Parameters.Add("@КодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        adapter.InsertCommand.Parameters.Add("@Комментарий", SqlDbType.NVarChar, 200, "Комментарий");

        adapter.UpdateCommand = new SqlCommand(
            "UPDATE dbo.Договоры SET ДатаДоговора = @ДатаДоговора, КодПоставщика = @КодПоставщика, Комментарий = @Комментарий WHERE НомерДоговора = @OriginalНомерДоговора",
            connection);
        adapter.UpdateCommand.Parameters.Add("@ДатаДоговора", SqlDbType.Date, 0, "ДатаДоговора");
        adapter.UpdateCommand.Parameters.Add("@КодПоставщика", SqlDbType.Int, 0, "КодПоставщика");
        adapter.UpdateCommand.Parameters.Add("@Комментарий", SqlDbType.NVarChar, 200, "Комментарий");
        var updateKey = adapter.UpdateCommand.Parameters.Add("@OriginalНомерДоговора", SqlDbType.Int, 0, "НомерДоговора");
        updateKey.SourceVersion = DataRowVersion.Original;

        adapter.DeleteCommand = new SqlCommand(
            "DELETE FROM dbo.Договоры WHERE НомерДоговора = @OriginalНомерДоговора",
            connection);
        var deleteKey = adapter.DeleteCommand.Parameters.Add("@OriginalНомерДоговора", SqlDbType.Int, 0, "НомерДоговора");
        deleteKey.SourceVersion = DataRowVersion.Original;

        return adapter;
    }

    private static SqlDataAdapter CreateContractItemsAdapter()
    {
        var connection = new SqlConnection(AppDatabase.ConnectionString);
        var adapter = new SqlDataAdapter(
            "SELECT КодПоставки, НомерДоговора, КодТовара, Количество, Цена FROM dbo.Поставлено ORDER BY НомерДоговора, КодПоставки",
            connection);

        adapter.InsertCommand = new SqlCommand(
            "INSERT INTO dbo.Поставлено (НомерДоговора, КодТовара, Количество, Цена) VALUES (@НомерДоговора, @КодТовара, @Количество, @Цена)",
            connection);
        adapter.InsertCommand.Parameters.Add("@НомерДоговора", SqlDbType.Int, 0, "НомерДоговора");
        adapter.InsertCommand.Parameters.Add("@КодТовара", SqlDbType.Int, 0, "КодТовара");
        adapter.InsertCommand.Parameters.Add("@Количество", SqlDbType.Int, 0, "Количество");
        adapter.InsertCommand.Parameters.Add("@Цена", SqlDbType.Money, 0, "Цена");

        adapter.UpdateCommand = new SqlCommand(
            "UPDATE dbo.Поставлено SET НомерДоговора = @НомерДоговора, КодТовара = @КодТовара, Количество = @Количество, Цена = @Цена WHERE КодПоставки = @OriginalКодПоставки",
            connection);
        adapter.UpdateCommand.Parameters.Add("@НомерДоговора", SqlDbType.Int, 0, "НомерДоговора");
        adapter.UpdateCommand.Parameters.Add("@КодТовара", SqlDbType.Int, 0, "КодТовара");
        adapter.UpdateCommand.Parameters.Add("@Количество", SqlDbType.Int, 0, "Количество");
        adapter.UpdateCommand.Parameters.Add("@Цена", SqlDbType.Money, 0, "Цена");
        var updateKey = adapter.UpdateCommand.Parameters.Add("@OriginalКодПоставки", SqlDbType.Int, 0, "КодПоставки");
        updateKey.SourceVersion = DataRowVersion.Original;

        adapter.DeleteCommand = new SqlCommand(
            "DELETE FROM dbo.Поставлено WHERE КодПоставки = @OriginalКодПоставки",
            connection);
        var deleteKey = adapter.DeleteCommand.Parameters.Add("@OriginalКодПоставки", SqlDbType.Int, 0, "КодПоставки");
        deleteKey.SourceVersion = DataRowVersion.Original;

        return adapter;
    }

    private int? SelectedContractNumber
    {
        get
        {
            if (contractsBindingSource.Current is not DataRowView rowView)
            {
                return null;
            }

            if (rowView.Row.RowState == DataRowState.Detached || rowView.Row.RowState == DataRowState.Deleted)
            {
                return null;
            }

            var value = rowView["НомерДоговора"];
            if (value == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(value);
        }
    }

    private void FilterItemsForSelectedContract()
    {
        var contractNumber = SelectedContractNumber;
        contractItemsBindingSource.Filter = contractNumber.HasValue
            ? $"НомерДоговора = {contractNumber.Value}"
            : "НомерДоговора = -1";

        RefreshContractTotals();
    }

    private void RefreshContractTotals()
    {
        var contractNumber = SelectedContractNumber;
        if (!contractNumber.HasValue)
        {
            totalQuantityTextBox.Text = string.Empty;
            totalAmountTextBox.Text = string.Empty;
            return;
        }

        using var connection = new SqlConnection(AppDatabase.ConnectionString);
        using var command = new SqlCommand("dbo.sumDgvr", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@dgvrNumber", SqlDbType.Int).Value = contractNumber.Value;
        var quantityParameter = command.Parameters.Add("@Kolvo", SqlDbType.Int);
        quantityParameter.Direction = ParameterDirection.Output;
        var amountParameter = command.Parameters.Add("@summa", SqlDbType.Money);
        amountParameter.Direction = ParameterDirection.Output;

        connection.Open();
        command.ExecuteNonQuery();

        totalQuantityTextBox.Text = Convert.ToString(quantityParameter.Value);
        totalAmountTextBox.Text = Convert.ToDecimal(amountParameter.Value).ToString("N2");
    }

    private void contractsDataGridView_SelectionChanged(object? sender, EventArgs e)
    {
        FilterItemsForSelectedContract();
    }

    private void saveContractsButton_Click(object? sender, EventArgs e)
    {
        SaveTable(contractsBindingSource, contractsAdapter, contractsTable, "Договоры");
        LoadContracts();
        FilterItemsForSelectedContract();
    }

    private void saveItemsButton_Click(object? sender, EventArgs e)
    {
        SaveTable(contractItemsBindingSource, contractItemsAdapter, contractItemsTable, "Поставлено");
        LoadContractItems();
    }

    private static void SaveTable(BindingSource bindingSource, SqlDataAdapter? adapter, DataTable table, string title)
    {
        try
        {
            bindingSource.EndEdit();
            adapter?.Update(table);
            MessageBox.Show("Изменения сохранены.", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void addContractButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using var connection = new SqlConnection(AppDatabase.ConnectionString);
            using var command = new SqlCommand(
                "INSERT INTO dbo.Договоры (НомерДоговора, ДатаДоговора, КодПоставщика, Комментарий) VALUES (@number, @date, @supplier, @comment)",
                connection);
            command.Parameters.Add("@number", SqlDbType.Int).Value = Convert.ToInt32(newContractNumberNumericUpDown.Value);
            command.Parameters.Add("@date", SqlDbType.Date).Value = newContractDateTimePicker.Value.Date;
            command.Parameters.Add("@supplier", SqlDbType.Int).Value = Convert.ToInt32(newContractSupplierComboBox.SelectedValue);
            command.Parameters.Add("@comment", SqlDbType.NVarChar, 200).Value = newContractCommentTextBox.Text;

            connection.Open();
            command.ExecuteNonQuery();
            newContractCommentTextBox.Clear();
            LoadContracts();
            MessageBox.Show("Договор добавлен.", "Новый договор", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка добавления договора", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void addItemButton_Click(object? sender, EventArgs e)
    {
        var contractNumber = SelectedContractNumber;
        if (!contractNumber.HasValue)
        {
            MessageBox.Show("Сначала выберите договор в списке договоров.", "Добавление товара", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var connection = new SqlConnection(AppDatabase.ConnectionString);
            using var command = new SqlCommand(
                "INSERT INTO dbo.Поставлено (НомерДоговора, КодТовара, Количество, Цена) VALUES (@contract, @product, @quantity, @price)",
                connection);
            command.Parameters.Add("@contract", SqlDbType.Int).Value = contractNumber.Value;
            command.Parameters.Add("@product", SqlDbType.Int).Value = Convert.ToInt32(newItemProductComboBox.SelectedValue);
            command.Parameters.Add("@quantity", SqlDbType.Int).Value = Convert.ToInt32(newItemQuantityNumericUpDown.Value);
            command.Parameters.Add("@price", SqlDbType.Money).Value = newItemPriceNumericUpDown.Value;

            connection.Open();
            command.ExecuteNonQuery();
            LoadContractItems();
            MessageBox.Show("Товар добавлен.", "Список товаров", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка добавления товара", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void deleteContractButton_Click(object? sender, EventArgs e)
    {
        DeleteCurrentRow(contractsDataGridView);
    }

    private void deleteItemButton_Click(object? sender, EventArgs e)
    {
        DeleteCurrentRow(contractItemsDataGridView);
    }

    private static void DeleteCurrentRow(DataGridView dataGridView)
    {
        if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
        {
            dataGridView.Rows.Remove(dataGridView.CurrentRow);
        }
    }
}
