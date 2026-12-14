using Gtk;
using InterfaceGtk4;
using InterfaceGtk4.Icon;
using AccountingSoftware;
using GeneratedCode.Константи;
using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;

namespace StorageAndTrade;

[GObject.Subclass<A_Організації_ТабличнаЧастина_Контакти>("Orhanizatsii_TablePart_Kontakty")]
public partial class Організації_ТабличнаЧастина_Контакти : A_Організації_ТабличнаЧастина_Контакти
{
    partial void Initialize() { }

    #region Функції

    protected override async Task ПісляДодаванняНового(ItemRow row)
    {
        row.Значення = "Додано";
    }

    #endregion

    public static Організації_ТабличнаЧастина_Контакти New()
    {
        Організації_ТабличнаЧастина_Контакти tablePart = NewWithProperties([]);
        tablePart.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return tablePart;
    }
}