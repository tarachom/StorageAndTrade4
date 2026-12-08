
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.ПакуванняОдиниціВиміру_Записи;
using Функції = StorageAndTrade.ПакуванняОдиниціВиміру_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ПакуванняОдиниціВиміру_ШвидкийВибір>("PakuvanniaOdynytsiVymiru_SmallSelect")]
public partial class ПакуванняОдиниціВиміру_ШвидкийВибір : A_ПакуванняОдиниціВиміру_ШвидкийВибір
{
    partial void Initialize() { }

    public static ПакуванняОдиниціВиміру_ШвидкийВибір New()
    {
        ПакуванняОдиниціВиміру_ШвидкийВибір list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }

    /// <summary>
    /// Приховує певні елементи форми. 
    /// Використовується коли форма втроєна як елемент інших форм
    /// </summary>
    public void ПриховатиЕлементиФорми()
    {
        HBoxTop.Visible = false;
    }
}