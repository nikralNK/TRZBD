namespace WindowsFormsApplication1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void generalSuppliersMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(new SuppliersForm());
    }

    private void physicalPersonsMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(new PhysicalPersonsForm());
    }

    private void legalEntitiesMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(new LegalEntitiesForm());
    }

    private void deliveriesMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(new DeliveriesForm());
    }

    private void contractsReportMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(ReportViewerForm.CreateContractsReport());
    }

    private void contractsGreaterThanTwoReportMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(ReportViewerForm.CreateContractsGreaterThanReport(2));
    }

    private void deliveriesReportsMenuItem_Click(object sender, EventArgs e)
    {
        ShowChildForm(new ReportParametersForm());
    }

    private void exitMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void ShowChildForm(Form form)
    {
        form.MdiParent = this;
        form.Show();
    }
}
