
/*

Список з деревом

*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.Номенклатура_Записи;
using Функції = StorageAndTrade.Номенклатура_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Номенклатура_Список>("Nomenklatura_List")]
public partial class Номенклатура_Список : A_Номенклатура_Список
{
    Номенклатура_Папки_Список Папки = Номенклатура_Папки_Список.New();

    partial void Initialize()
    {
        //Папки
        CompositeMode = true;
        AddSwitchUseHierarchy();

        Box vBox = New(Orientation.Vertical, 0);
        vBox.MarginStart = 5;
        vBox.Append(Папки);

        //Папки зліва - елементи зправа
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
                [new(Номенклатура_Const.Папка, Comparison.ISNULL, null, true) { Group = "topLevel" },
                new(Comparison.OR, Номенклатура_Const.Папка, Comparison.EQ, Guid.Empty) { Group = "topLevel" }]
                : [new(Номенклатура_Const.Папка, Comparison.EQ, uniqueID.UGuid)];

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
            Номенклатура_Object? Обєкт = await new Номенклатура_Pointer(SelectPointerItem ?? DirectoryPointerItem ?? new UniqueID()).GetDirectoryObject();
            if (Обєкт != null) Папки.SelectPointerItem = Обєкт.Папка.UniqueID;
        }

        await Папки.SetValue();
    }

    public static Номенклатура_Список New()
    {
        Номенклатура_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }
}