
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;

using NPOI.SS.UserModel;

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

                IWorkbook workbook = ФункціїДляЕксель.GetFromResource("ПоступленняТоварівТаПослуг.xlsx");
                ISheet sheet = workbook.GetSheetAt(0);

                //Індекс рядка табличної частини
                int index = 9;

                //Якщо є рядки після табличної частини їх потрібно зсунути вниз
                if (КількістьПозицій > 1 && sheet.LastRowNum > index)
                    sheet.ShiftRows(index + 1, sheet.LastRowNum, КількістьПозицій - 1);

                //Дублюємо порожній рядок
                for (int i = 1; i < КількістьПозицій; i++)
                    sheet.CopyRow(index, index + i);

                foreach (var Рядок in Док.Товари_TablePart.Records)
                {
                    IRow row = sheet.GetRow(index++);

                    ФункціїДляЕксель.SetCellValue(row, 0, Рядок.НомерРядка);
                    ФункціїДляЕксель.SetCellValue(row, 1, Рядок.Номенклатура.Назва);
                    ФункціїДляЕксель.SetCellValue(row, 2, Рядок.Пакування.Назва);
                    ФункціїДляЕксель.SetCellValue(row, 3, Рядок.Кількість);
                    ФункціїДляЕксель.SetCellValue(row, 4, Рядок.Ціна);
                    ФункціїДляЕксель.SetCellValue(row, 5, Рядок.Сума);

                    row.Height = -1;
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