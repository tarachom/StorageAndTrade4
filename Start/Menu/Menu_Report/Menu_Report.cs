using Gtk;
using GObject;
using InterfaceGtk4;

namespace StorageAndTrade;

[Subclass<Box>("Menu_Report")]
[Template<AssemblyResource>("Menu_Report.ui")]
partial class Menu_Report
{
    [Connect("goodsOnWarehouses")] ImageLinkButton goodsOnWarehouses;
    [Connect("nomenclatureTest")] ImageLinkButton nomenclatureTest;
    [Connect("accountingBalances")] ImageLinkButton accountingBalances;

    partial void Initialize()
    {
        {
            string text = "Товари на складах";
            goodsOnWarehouses.SetDefImageAndText(text, async () =>
            {
                Звіт_ТовариНаСкладах page = Звіт_ТовариНаСкладах.New();
                Program.BasicForm?.NotebookFunc?.CreatePage(text, page);
                await page.SetValue();
            });
        }

        {
            string text = "Номенклатура тест";
            nomenclatureTest.SetDefImageAndText(text, () =>
            {
                ReportTest page = ReportTest.New();
                Program.BasicForm?.NotebookFunc?.CreatePage(text, page);
            });
        }

        {
            string text = "Бух Залишки";
            accountingBalances.SetDefImageAndText(text, () =>
            {
                ReportTest2 page = ReportTest2.New();
                Program.BasicForm?.NotebookFunc?.CreatePage(text, page);
            });
        }
    }

    public static Menu_Report New()
    {
        // Реєстрація
        ImageLinkButton.GetGType();
        return NewWithProperties([]);
    }
}