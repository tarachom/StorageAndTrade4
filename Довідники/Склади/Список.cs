
/*

Список з деревом

*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.Склади_Записи;
using Функції = StorageAndTrade.Склади_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Склади_Список>("Sklady_List")]
public partial class Склади_Список : A_Склади_Список
{
    Склади_Папки_Список Папки = Склади_Папки_Список.New();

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
                [new(Склади_Const.Папка, Comparison.ISNULL, null, true) { Group = "topLevel" },
                new(Comparison.OR, Склади_Const.Папка, Comparison.EQ, Guid.Empty) { Group = "topLevel" }]
                : [new(Склади_Const.Папка, Comparison.EQ, uniqueID.UGuid)];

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
            Склади_Object? Обєкт = await new Склади_Pointer(SelectPointerItem ?? DirectoryPointerItem ?? new UniqueID()).GetDirectoryObject();
            if (Обєкт != null) Папки.SelectPointerItem = Обєкт.Папка.UniqueID;
        }

        await Папки.SetValue();
    }

    public static Склади_Список New()
    {
        Склади_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }
}