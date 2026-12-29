/*

Довідники

*/

using Gtk;
using GObject;
using InterfaceGtk4;
using GeneratedCode.Довідники;

namespace StorageAndTrade;

[Subclass<Box>("Menu_Directory")]
[Template<AssemblyResource>("Menu_Directory.ui")]
partial class Menu_Directory
{
    [Connect("counterparties")] ImageLinkButton counterparties;
    [Connect("nomenclature")] ImageLinkButton nomenclature;
    [Connect("warehouses")] ImageLinkButton warehouses;
    [Connect("currencies")] ImageLinkButton currencies;
    [Connect("cashboxes")] ImageLinkButton cashboxes;
    [Connect("organizations")] ImageLinkButton organizations;
    [Connect("notebook")] ImageLinkButton notebook;
    [Connect("nomenclatureCharacteristics")] ImageLinkButton nomenclatureCharacteristics;
    [Connect("warehouseCells")] ImageLinkButton warehouseCells;

    [Connect("chartOfAccounts")] ImageLinkButton chartOfAccounts;
    [Connect("categories")] ImageLinkButton categories;
    [Connect("articles")] ImageLinkButton articles;

    partial void Initialize()
    {
        // Торгівля
        counterparties.SetDefImageAndText(Контрагенти_Const.FULLNAME, async () => await Контрагенти_Функції.OpenPageList());
        nomenclature.SetDefImageAndText(Номенклатура_Const.FULLNAME, async () => await Номенклатура_Функції.OpenPageList());
        warehouses.SetDefImageAndText(Склади_Const.FULLNAME, async () => await Склади_Функції.OpenPageList());
        currencies.SetDefImageAndText(Валюти_Const.FULLNAME, async () => await Валюти_Функції.OpenPageList());
        cashboxes.SetDefImageAndText(Каси_Const.FULLNAME, async () => await Каси_Функції.OpenPageList());
        organizations.SetDefImageAndText(Організації_Const.FULLNAME, async () => await Організації_Функції.OpenPageList());
        notebook.SetDefImageAndText(Блокнот_Const.FULLNAME, async () => await Блокнот_Функції.OpenPageList());
        nomenclatureCharacteristics.SetDefImageAndText(ХарактеристикиНоменклатури_Const.FULLNAME, async () => await ХарактеристикиНоменклатури_Функції.OpenPageList());
        warehouseCells.SetDefImageAndText(СкладськіКомірки_Const.FULLNAME, async () => await СкладськіКомірки_Функції.OpenPageList());

        // Бухгалтерія
        chartOfAccounts.SetDefImageAndText(ПланРахунків_Const.FULLNAME, async () => await ПланРахунків_Функції.OpenPageList());
        categories.SetDefImageAndText(Категорії_Const.FULLNAME, async () => await Категорії_Функції.OpenPageList());
        articles.SetDefImageAndText(Статті_Const.FULLNAME, async () => await Статті_Функції.OpenPageList());
    }

    public static Menu_Directory New()
    {
        // Реєстрація
        ImageLinkButton.GetGType();
        return NewWithProperties([]);
    }
}