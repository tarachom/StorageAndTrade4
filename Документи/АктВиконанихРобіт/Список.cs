using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;

using NPOI.SS.UserModel;

using ТабличнийСписок = GeneratedCode.Документи.ТабличніСписки.АктВиконанихРобіт_Записи;
using Функції = StorageAndTrade.АктВиконанихРобіт_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_АктВиконанихРобіт_Список>("AktVykonanykhRobit_List")]
public partial class АктВиконанихРобіт_Список : A_АктВиконанихРобіт_Список
{
    partial void Initialize() { }

    public static АктВиконанихРобіт_Список New()
    {
        АктВиконанихРобіт_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }

    #region На основі

    protected override NameValue<Action<UniqueID[]>>[]? SetEnterDocumentBasedMenu() =>
    [
        new(ПрихіднийКасовийОрдер_Const.FULLNAME, async (x) => await НаОснові_ПрихіднийКасовийОрдер(x))
    ];

    static async Task НаОснові_ПрихіднийКасовийОрдер(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            АктВиконанихРобіт_Object Док = new();
            if (await Док.Read(uniqueID, false))
            {
                ПрихіднийКасовийОрдер_Object Новий = new()
                {
                    Організація = Док.Організація,
                    Валюта = Док.Валюта,
                    Каса = Док.Каса,
                    Контрагент = Док.Контрагент,
                    Договір = Док.Договір,
                    СумаДокументу = Док.СумаДокументу,
                    Підстава = Док.GetBasis(),
                    ГосподарськаОперація = ГосподарськіОперації.ПоступленняОплатиВідКлієнта
                };

                await Новий.New();
                await Новий.Save();

                await ПрихіднийКасовийОрдер_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    #endregion

    #region Друк

    protected override NameValue<Action<UniqueID[]>>[]? SetPrintMenu() =>
    [
        new(АктВиконанихРобіт_Const.FULLNAME, async (x) => await Друк_АктВиконанихРобіт(x))
    ];

    /// <summary>
    /// Друк виділених в списку накладних
    /// </summary>
    /// <param name="uniqueIDs">Масив ідентифікаторів</param>
    async Task Друк_АктВиконанихРобіт(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            АктВиконанихРобіт_Object Док = new();
            if (await Док.Read(uniqueID, false))
            {
                //Таблична частина послуги читається окремо зразу із назвами вказівників
                Док.Послуги_TablePart.FillJoin();
                await Док.Послуги_TablePart.Read();

                IWorkbook workbook = ФункціїДляЕксель.GetFromResource("АктВиконанихРобіт.xlsx");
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

                int indexTable = 6; //Індекс першого рядка табличної частини
                int recordsCount = Док.Послуги_TablePart.Records.Count; //Кількість рядків в таб частині
                int indexPidval = indexTable + 2 + recordsCount; //Індекс підвалу із зміщенням

                decimal ЗагальнаСума = 0;

                //Створити пусту таб частину
                sheet.CreateEmptyTablePart(indexTable, recordsCount);

                //Заповнення таб частини
                foreach (var Рядок in Док.Послуги_TablePart.Records)
                {
                    ЗагальнаСума += Рядок.Сума;

                    IRow row = sheet.GetRow(indexTable++);
                    row.SetValues
                    (
                        1,
                        Рядок.НомерРядка + ".",
                        Рядок.Номенклатура,
                        Рядок.Кількість,
                        Рядок.Ціна,
                        Рядок.Сума
                    );
                    row.Height = -1; //Авто висота
                }

                //Підвал
                {
                    ICell cell = sheet.GetCell($"F{indexPidval}");
                    cell.SetCellValue((double)ЗагальнаСума);
                }

                workbook.SaveTmpAndOpen();
            }
        }
    }

    #endregion
}