namespace WindowsFormsApplication1;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        dataMenuItem = new ToolStripMenuItem();
        suppliersMenuItem = new ToolStripMenuItem();
        generalSuppliersMenuItem = new ToolStripMenuItem();
        physicalPersonsMenuItem = new ToolStripMenuItem();
        legalEntitiesMenuItem = new ToolStripMenuItem();
        deliveriesMenuItem = new ToolStripMenuItem();
        reportsMenuItem = new ToolStripMenuItem();
        contractsReportMenuItem = new ToolStripMenuItem();
        contractsGreaterThanTwoReportMenuItem = new ToolStripMenuItem();
        deliveriesReportsMenuItem = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        menuStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { dataMenuItem, reportsMenuItem, exitMenuItem });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(433, 24);
        menuStrip.TabIndex = 0;
        menuStrip.Text = "menuStrip";
        // 
        // dataMenuItem
        // 
        dataMenuItem.DropDownItems.AddRange(new ToolStripItem[] { suppliersMenuItem, deliveriesMenuItem });
        dataMenuItem.Name = "dataMenuItem";
        dataMenuItem.Size = new Size(62, 20);
        dataMenuItem.Text = "Данные";
        // 
        // suppliersMenuItem
        // 
        suppliersMenuItem.DropDownItems.AddRange(new ToolStripItem[] { generalSuppliersMenuItem, physicalPersonsMenuItem, legalEntitiesMenuItem });
        suppliersMenuItem.Name = "suppliersMenuItem";
        suppliersMenuItem.Size = new Size(180, 22);
        suppliersMenuItem.Text = "Поставщики";
        // 
        // generalSuppliersMenuItem
        // 
        generalSuppliersMenuItem.Name = "generalSuppliersMenuItem";
        generalSuppliersMenuItem.Size = new Size(180, 22);
        generalSuppliersMenuItem.Text = "Общие сведения";
        generalSuppliersMenuItem.Click += generalSuppliersMenuItem_Click;
        // 
        // physicalPersonsMenuItem
        // 
        physicalPersonsMenuItem.Name = "physicalPersonsMenuItem";
        physicalPersonsMenuItem.Size = new Size(180, 22);
        physicalPersonsMenuItem.Text = "Физические лица";
        physicalPersonsMenuItem.Click += physicalPersonsMenuItem_Click;
        // 
        // legalEntitiesMenuItem
        // 
        legalEntitiesMenuItem.Name = "legalEntitiesMenuItem";
        legalEntitiesMenuItem.Size = new Size(180, 22);
        legalEntitiesMenuItem.Text = "Юридические лица";
        legalEntitiesMenuItem.Click += legalEntitiesMenuItem_Click;
        // 
        // deliveriesMenuItem
        // 
        deliveriesMenuItem.Name = "deliveriesMenuItem";
        deliveriesMenuItem.Size = new Size(180, 22);
        deliveriesMenuItem.Text = "Поставки товаров";
        deliveriesMenuItem.Click += deliveriesMenuItem_Click;
        // 
        // reportsMenuItem
        // 
        reportsMenuItem.DropDownItems.AddRange(new ToolStripItem[] { contractsReportMenuItem, contractsGreaterThanTwoReportMenuItem, deliveriesReportsMenuItem });
        reportsMenuItem.Name = "reportsMenuItem";
        reportsMenuItem.Size = new Size(60, 20);
        reportsMenuItem.Text = "Отчеты";
        // 
        // contractsReportMenuItem
        // 
        contractsReportMenuItem.Name = "contractsReportMenuItem";
        contractsReportMenuItem.Size = new Size(230, 22);
        contractsReportMenuItem.Text = "Договоры";
        contractsReportMenuItem.Click += contractsReportMenuItem_Click;
        // 
        // contractsGreaterThanTwoReportMenuItem
        // 
        contractsGreaterThanTwoReportMenuItem.Name = "contractsGreaterThanTwoReportMenuItem";
        contractsGreaterThanTwoReportMenuItem.Size = new Size(230, 22);
        contractsGreaterThanTwoReportMenuItem.Text = "Договоры (номера больше 2)";
        contractsGreaterThanTwoReportMenuItem.Click += contractsGreaterThanTwoReportMenuItem_Click;
        // 
        // deliveriesReportsMenuItem
        // 
        deliveriesReportsMenuItem.Name = "deliveriesReportsMenuItem";
        deliveriesReportsMenuItem.Size = new Size(230, 22);
        deliveriesReportsMenuItem.Text = "Отчеты по поставкам";
        deliveriesReportsMenuItem.Click += deliveriesReportsMenuItem_Click;
        // 
        // exitMenuItem
        // 
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Size = new Size(54, 20);
        exitMenuItem.Text = "Выход";
        exitMenuItem.Click += exitMenuItem_Click;
        // 
        // Form1
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(433, 316);
        Controls.Add(menuStrip);
        IsMdiContainer = true;
        MainMenuStrip = menuStrip;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Поставки";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem dataMenuItem;
    private ToolStripMenuItem suppliersMenuItem;
    private ToolStripMenuItem generalSuppliersMenuItem;
    private ToolStripMenuItem physicalPersonsMenuItem;
    private ToolStripMenuItem legalEntitiesMenuItem;
    private ToolStripMenuItem deliveriesMenuItem;
    private ToolStripMenuItem reportsMenuItem;
    private ToolStripMenuItem contractsReportMenuItem;
    private ToolStripMenuItem contractsGreaterThanTwoReportMenuItem;
    private ToolStripMenuItem deliveriesReportsMenuItem;
    private ToolStripMenuItem exitMenuItem;
}
