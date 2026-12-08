
/*

Список з деревом

*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.НоменклатураВнутрішня_Записи;
using Функції = StorageAndTrade.НоменклатураВнутрішня_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_НоменклатураВнутрішня_Список>("NomenklaturaVnutrishnia_List")]
public partial class НоменклатураВнутрішня_Список : A_НоменклатураВнутрішня_Список
{
    НоменклатураВнутрішня_Папки_Список Папки = НоменклатураВнутрішня_Папки_Список.New();

    partial void Initialize()
    {
        //Папки
        CompositeMode = true;
        AddSwitchUseHierarchy();

        Box vBox = New(Orientation.Vertical, 0);
        vBox.MarginStart = 5;
        vBox.Append(Папки);

        Widget? vBoxStart = HPanedTable.GetStartChild();
        HPanedTable.SetStartChild(vBox);
        HPanedTable.SetEndChild(vBoxStart);
        HPanedTable.Position = 300;
        HPanedTable.StartChild?.MarginEnd = 5;
        HPanedTable.EndChild?.MarginStart = 5;

        Папки.InsertEmptyFirstRow = true;
        Папки.CallBack_Activate = async uniqueID =>
        {
            //Відбір по полю Папка
            ParentWhereList = uniqueID.IsEmpty() ?
                [new(НоменклатураВнутрішня_Const.Папка, Comparison.ISNULL, null, true) { Group = "topLevel" },
                new(Comparison.OR, НоменклатураВнутрішня_Const.Папка, Comparison.EQ, Guid.Empty) { Group = "topLevel" }]
                : [new(НоменклатураВнутрішня_Const.Папка, Comparison.EQ, uniqueID.UGuid)];

            if (!UseHierarchy.Active && TypeWhereState == TypeWhere.Standart)
            {
                PagesClear();
                await LoadRecords();
            }
        };
    }

    protected override async Task BeforeSetValue()
    {
        if (SelectPointerItem != null || DirectoryPointerItem != null)
        {
            НоменклатураВнутрішня_Object? Обєкт = await new НоменклатураВнутрішня_Pointer(SelectPointerItem ?? DirectoryPointerItem ?? new UniqueID()).GetDirectoryObject();
            if (Обєкт != null) Папки.SelectPointerItem = Обєкт.Папка.UniqueID;
        }

        await Папки.SetValue();
    }

    public static НоменклатураВнутрішня_Список New()
    {
        НоменклатураВнутрішня_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }
}