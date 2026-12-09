
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;

using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

using ТабличнийСписок = GeneratedCode.Документи.ТабличніСписки.ПоступленняТоварівТаПослуг_Записи;
using Функції = StorageAndTrade.ПоступленняТоварівТаПослуг_Функції;
using System.Diagnostics;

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
        new("Прибуткова накладна", async (x) => await ПрибутковаНакладна(x))
    ];

    private static void SetCellValue(IRow row, int colIndex, string value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value ?? string.Empty);
    }

    private static void SetCellValue(IRow row, int colIndex, decimal value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue((double)value);
    }

    private static void SetCellValue(IRow row, int colIndex, DateTime value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
    }

    async Task ПрибутковаНакладна(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, false))
            {
                //Таблична частина товари читається окремо
                Док.Товари_TablePart.FillJoin();
                await Док.Товари_TablePart.Read();

                //Кількість позицій
                int КількістьПозицій = Док.Товари_TablePart.Records.Count;

                GLib.Bytes bytes = AssemblyResource.Load("ПоступленняТоварівТаПослуг.xlsx");
                using MemoryStream ms = new(bytes.GetRegionSpan<byte>(0, bytes.GetSize()).ToArray());
                IWorkbook workbook = new XSSFWorkbook(ms);

                ISheet sheet = workbook.GetSheetAt(0);

                // Індекс рядка табличної частини
                int tablePartRowIndex = 3;
                int index = tablePartRowIndex;

                //Якщо є рядки після табличної частини їх потрібно зсунути вниз
                if (КількістьПозицій > 1 && sheet.LastRowNum > tablePartRowIndex)
                    sheet.ShiftRows(
                        startRow: tablePartRowIndex + 1,
                        endRow: sheet.LastRowNum,
                        n: КількістьПозицій - 1,
                        copyRowHeight: true,
                        resetOriginalRowHeight: false
                    );

                //Дублюємо порожній рядок
                for (int i = 1; i < КількістьПозицій; i++)
                    sheet.CopyRow(tablePartRowIndex, tablePartRowIndex + i);

                foreach (var Рядок in Док.Товари_TablePart.Records)
                {
                    IRow row = sheet.GetRow(index++);

                    SetCellValue(row, 0, Рядок.НомерРядка);
                    SetCellValue(row, 1, Рядок.Номенклатура.Назва);
                    SetCellValue(row, 2, Рядок.Пакування.Назва);
                    SetCellValue(row, 3, Рядок.Кількість);
                    SetCellValue(row, 4, Рядок.Ціна);
                    SetCellValue(row, 5, Рядок.Сума);
                }

                string tmpDir = Path.Combine(AppContext.BaseDirectory, "tmp");
                if (!Directory.Exists(tmpDir)) Directory.CreateDirectory(tmpDir);

                string filePath = Path.Combine(tmpDir, $"{uniqueID}.xlsx");

                // Окремий блок using, щоб файл гарантовано закрився перед відкриттям
                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    workbook.Write(fileStream);

                // Відкрити файл у програмі за замовчуванням (працює на Windows і Linux)
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
        }
    }
}