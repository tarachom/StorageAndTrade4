
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;

using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

using ТабличнийСписок = GeneratedCode.Документи.ТабличніСписки.ПоступленняТоварівТаПослуг_Записи;
using Функції = StorageAndTrade.ПоступленняТоварівТаПослуг_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ПоступленняТоварівТаПослуг_Список>("PostuplenniaTovarivTaPosluh_List")]
public partial class ПоступленняТоварівТаПослуг_Список : A_ПоступленняТоварівТаПослуг_Список
{
    partial void Initialize() { }

    public static ПоступленняТоварівТаПослуг_Список New()
    {
        ПоступленняТоварівТаПослуг_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }

    protected override NameValue<Action<UniqueID[]>>[]? SetPrintMenu() => [
        new("Прибуткова накладна", async (x)=> await ПрибутковаНакладна(x))
    ];

    async Task ПрибутковаНакладна(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, true))
            {
                
            }

            GLib.Bytes bytes = AssemblyResource.Load("ПоступленняТоварівТаПослуг.xlsx");
            using MemoryStream ms = new(bytes.GetRegionSpan<byte>(0, bytes.GetSize()).ToArray());
            IWorkbook workbook = new XSSFWorkbook(ms);

            ISheet sheet = workbook.GetSheetAt(0);

            // Індекс рядка табличної частини
            int tablePartRowIndex = 3;

            //Якщо є рядки після табличної частини їх потрібно зсунути вниз
            if (sheet.LastRowNum > tablePartRowIndex)
            {
                sheet.ShiftRows(
                    startRow: tablePartRowIndex + 1,
                    endRow: sheet.LastRowNum,
                    n: 5 - 1,
                    copyRowHeight: true,
                    resetOriginalRowHeight: false
                );
            }
        }
    }
}