/*

Документи

*/

using Gtk;
using GObject;
using InterfaceGtk4;
using GeneratedCode.Документи;

namespace StorageAndTrade;

[Subclass<Box>("Menu_Document")]
[Template<AssemblyResource>("Menu_Document.ui")]
partial class Menu_Document
{
    // Продажі
    [Connect("customerOrder")] ImageLinkButton customerOrder;
    [Connect("closeCustomerOrder")] ImageLinkButton closeCustomerOrder;
    [Connect("invoice")] ImageLinkButton invoice;
    [Connect("closeInvoice")] ImageLinkButton closeInvoice;
    [Connect("salesOfGoodsAndServices")] ImageLinkButton salesOfGoodsAndServices;
    [Connect("actOfCompletedWorks")] ImageLinkButton actOfCompletedWorks;
    [Connect("returnOfGoodsFromCustomer")] ImageLinkButton returnOfGoodsFromCustomer;

    // Закупівлі
    [Connect("supplierOrder")] ImageLinkButton supplierOrder;
    [Connect("closeSupplierOrder")] ImageLinkButton closeSupplierOrder;
    [Connect("receiptOfGoodsAndServices")] ImageLinkButton receiptOfGoodsAndServices;
    [Connect("returnOfGoodsToSupplier")] ImageLinkButton returnOfGoodsToSupplier;

    // Ціноутворення
    [Connect("settingNomenclaturePrices")] ImageLinkButton settingNomenclaturePrices;

    // Роздріб
    [Connect("cashRegisterReceipt")] ImageLinkButton cashRegisterReceipt;

    // Бухгалтерія
    [Connect("accountingOperation")] ImageLinkButton accountingOperation;

    // Каса
    [Connect("incomingCashOrder")] ImageLinkButton incomingCashOrder;
    [Connect("outgoingCashOrder")] ImageLinkButton outgoingCashOrder;
    [Connect("debtAdjustment")] ImageLinkButton debtAdjustment;

    // Склад
    [Connect("movementOfGoods")] ImageLinkButton movementOfGoods;
    [Connect("enteringBalances")] ImageLinkButton enteringBalances;
    [Connect("internalConsumptionOfGoods")] ImageLinkButton internalConsumptionOfGoods;
    [Connect("spoilageOfGoods")] ImageLinkButton spoilageOfGoods;
    [Connect("recountOfGoods")] ImageLinkButton recountOfGoods;

    // Адресне зберігання
    [Connect("placementOfGoodsInWarehouse")] ImageLinkButton placementOfGoodsInWarehouse;
    [Connect("assemblyOfGoodsInWarehouse")] ImageLinkButton assemblyOfGoodsInWarehouse;
    [Connect("movementOfGoodsInWarehouse")] ImageLinkButton movementOfGoodsInWarehouse;

    partial void Initialize()
    {
        // Продажі
        customerOrder.SetDefImageAndText(ЗамовленняКлієнта_Const.FULLNAME, async () => await ЗамовленняКлієнта_Функції.OpenPageList());
        closeCustomerOrder.SetDefImageAndText("Закриття", async () => await ЗакриттяЗамовленняКлієнта_Функції.OpenPageList());
        invoice.SetDefImageAndText(РахунокФактура_Const.FULLNAME, async () => await РахунокФактура_Функції.OpenPageList());
        closeInvoice.SetDefImageAndText("Закриття", async () => await ЗакриттяРахункуФактури_Функції.OpenPageList());
        salesOfGoodsAndServices.SetDefImageAndText(РеалізаціяТоварівТаПослуг_Const.FULLNAME, async () => await РеалізаціяТоварівТаПослуг_Функції.OpenPageList());
        actOfCompletedWorks.SetDefImageAndText(АктВиконанихРобіт_Const.FULLNAME, async () => await АктВиконанихРобіт_Функції.OpenPageList());
        returnOfGoodsFromCustomer.SetDefImageAndText(ПоверненняТоварівВідКлієнта_Const.FULLNAME, async () => await ПоверненняТоварівВідКлієнта_Функції.OpenPageList());

        // Закупівлі
        supplierOrder.SetDefImageAndText(ЗамовленняПостачальнику_Const.FULLNAME, async () => await ЗамовленняПостачальнику_Функції.OpenPageList());
        closeSupplierOrder.SetDefImageAndText("Закриття", async () => await ЗакриттяЗамовленняПостачальнику_Функції.OpenPageList());
        receiptOfGoodsAndServices.SetDefImageAndText(ПоступленняТоварівТаПослуг_Const.FULLNAME, async () => await ПоступленняТоварівТаПослуг_Функції.OpenPageList());
        returnOfGoodsToSupplier.SetDefImageAndText(ПоверненняТоварівПостачальнику_Const.FULLNAME, async () => await ПоверненняТоварівПостачальнику_Функції.OpenPageList());

        // Ціноутворення
        settingNomenclaturePrices.SetDefImageAndText(ВстановленняЦінНоменклатури_Const.FULLNAME, async () => await ВстановленняЦінНоменклатури_Функції.OpenPageList());

        // Роздріб
        cashRegisterReceipt.SetDefImageAndText(ЧекККМ_Const.FULLNAME, async () => await ЧекККМ_Функції.OpenPageList());

        // Бухгалтерія
        accountingOperation.SetDefImageAndText(БухгалтерськаОперація_Const.FULLNAME, async () => await БухгалтерськаОперація_Функції.OpenPageList());

        // Каса
        incomingCashOrder.SetDefImageAndText(ПрихіднийКасовийОрдер_Const.FULLNAME, async () => await ПрихіднийКасовийОрдер_Функції.OpenPageList());
        outgoingCashOrder.SetDefImageAndText(РозхіднийКасовийОрдер_Const.FULLNAME, async () => await РозхіднийКасовийОрдер_Функції.OpenPageList());
        debtAdjustment.SetDefImageAndText(КорегуванняБоргу_Const.FULLNAME, async () => await КорегуванняБоргу_Функції.OpenPageList());

        // Склад
        movementOfGoods.SetDefImageAndText(ПереміщенняТоварів_Const.FULLNAME, async () => await ПереміщенняТоварів_Функції.OpenPageList());
        enteringBalances.SetDefImageAndText(ВведенняЗалишків_Const.FULLNAME, async () => await ВведенняЗалишків_Функції.OpenPageList());
        internalConsumptionOfGoods.SetDefImageAndText(ВнутрішнєСпоживанняТоварів_Const.FULLNAME, async () => await ВнутрішнєСпоживанняТоварів_Функції.OpenPageList());
        spoilageOfGoods.SetDefImageAndText(ПсуванняТоварів_Const.FULLNAME, async () => await ПсуванняТоварів_Функції.OpenPageList());
        recountOfGoods.SetDefImageAndText(ПерерахунокТоварів_Const.FULLNAME, async () => await ПерерахунокТоварів_Функції.OpenPageList());

        // Адресне зберігання
        placementOfGoodsInWarehouse.SetDefImageAndText(РозміщенняТоварівНаСкладі_Const.FULLNAME, async () => await РозміщенняТоварівНаСкладі_Функції.OpenPageList());
        assemblyOfGoodsInWarehouse.SetDefImageAndText(ЗбіркаТоварівНаСкладі_Const.FULLNAME, async () => await ЗбіркаТоварівНаСкладі_Функції.OpenPageList());
        movementOfGoodsInWarehouse.SetDefImageAndText(ПереміщенняТоварівНаСкладі_Const.FULLNAME, async () => await ПереміщенняТоварівНаСкладі_Функції.OpenPageList());
    }

    public static Menu_Document New()
    {
        // Реєстрація
        ImageLinkButton.GetGType();
        return NewWithProperties([]);
    }
}