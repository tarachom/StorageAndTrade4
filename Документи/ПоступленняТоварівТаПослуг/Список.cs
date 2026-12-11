
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;

using NPOI.SS.UserModel;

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
        new("Прибуткова накладна", async (x) => await ПрибутковаНакладна(x))
    ];

    /// <summary>
    /// Друк виділених в списку накладних
    /// </summary>
    /// <param name="uniqueIDs">Масив ідентифікаторів</param>
    async Task ПрибутковаНакладна(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, false))
            {
                //Таблична частина товари читається окремо зразу із назвами вказівників
                Док.Товари_TablePart.FillJoin();
                await Док.Товари_TablePart.Read();

                IWorkbook workbook = ФункціїДляЕксель.GetFromResource("ПоступленняТоварівТаПослуг.xlsx");
                ISheet sheet = workbook.GetSheetAt(0); //Перший лист

                int positon = 2;

                //Назва
                {
                    ICell cell = sheet.GetCell($"C{positon}");
                    cell.SetCellValue($"{Док.Назва}");
                }

                //Організація
                {
                    ICell cell = sheet.GetCell($"C{++positon}");
                    cell.SetCellValue($"{cell.StringCellValue}: {await Док.Організація.GetPresentation()}");
                }

                //Контрагент
                {
                    ICell cell = sheet.GetCell($"C{++positon}");
                    cell.SetCellValue($"{cell.StringCellValue}: {await Док.Контрагент.GetPresentation()}");
                }

                //Склад
                {
                    ICell cell = sheet.GetCell($"C{++positon}");
                    cell.SetCellValue($"{cell.StringCellValue}: {await Док.Склад.GetPresentation()}");
                }

                int indexTable = 7; //Індекс першого рядка табличної частини
                int recordsCount = Док.Товари_TablePart.Records.Count; //Кількість рядків в таб частині
                int indexPidval = 9 + recordsCount; //Індекс підвалу із зміщенням

                decimal ЗагальнаСума = 0;

                //Створити пусту таб частину
                sheet.CreateEmptyTablePart(indexTable, recordsCount);

                //Заповнення таб частини
                foreach (var Рядок in Док.Товари_TablePart.Records)
                {
                    ЗагальнаСума += Рядок.Сума;

                    IRow row = sheet.GetRow(indexTable++);
                    row.SetValues
                    (
                        1,
                        Рядок.НомерРядка + ".",
                        Рядок.Номенклатура,
                        Рядок.Пакування,
                        Рядок.Кількість,
                        Рядок.Ціна,
                        Рядок.Сума
                    );
                    row.Height = -1; //Авто висота
                }

                //Підвал
                {
                    ICell cell = sheet.GetCell($"G{indexPidval}");
                    cell.SetCellValue((double)ЗагальнаСума);
                }

                ФункціїДляЕксель.SaveTmpAndOpen(workbook, $"{uniqueID}.xlsx");
            }
        }
    }
}