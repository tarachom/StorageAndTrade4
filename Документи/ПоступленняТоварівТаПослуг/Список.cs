
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Документи;

using NPOI.SS.UserModel;

using ТабличнийСписок = GeneratedCode.Документи.ТабличніСписки.ПоступленняТоварівТаПослуг_Записи;
using Функції = StorageAndTrade.ПоступленняТоварівТаПослуг_Функції;
using GeneratedCode.Перелічення;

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

    #region На основі

    protected override NameValue<Action<UniqueID[]>>[]? SetEnterDocumentBasedMenu() => [
        new(РозхіднийКасовийОрдер_Const.FULLNAME, async (x) => await НаОснові_РозхіднийКасовийОрдер(x)),
        new(ПоверненняТоварівПостачальнику_Const.FULLNAME, async (x) => await НаОснові_ПоверненняТоварівПостачальнику(x)),
        new(РозміщенняТоварівНаСкладі_Const.FULLNAME, async (x) => await НаОснові_РозміщенняТоварівНаСкладі(x)),
        new(ВнутрішнєСпоживанняТоварів_Const.FULLNAME, async (x) => await НаОснові_ВнутрішнєСпоживанняТоварів(x)),
        new(ПереміщенняТоварів_Const.FULLNAME, async (x) => await НаОснові_ПереміщенняТоварів(x))
    ];

    static async Task НаОснові_РозхіднийКасовийОрдер(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, false))
            {
                РозхіднийКасовийОрдер_Object Новий = new()
                {
                    Організація = Док.Організація,
                    Валюта = Док.Валюта,
                    Каса = Док.Каса,
                    Контрагент = Док.Контрагент,
                    Договір = Док.Договір,
                    СумаДокументу = Док.СумаДокументу,
                    Підстава = Док.GetBasis(),
                    ГосподарськаОперація = ГосподарськіОперації.ОплатаПостачальнику
                };

                await Новий.New();
                await Новий.Save();

                await РозхіднийКасовийОрдер_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    static async Task НаОснові_ПоверненняТоварівПостачальнику(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, true))
            {
                ПоверненняТоварівПостачальнику_Object Новий = new()
                {
                    Організація = Док.Організація,
                    Валюта = Док.Валюта,
                    Каса = Док.Каса,
                    Контрагент = Док.Контрагент,
                    Договір = Док.Договір,
                    Склад = Док.Склад,
                    СумаДокументу = Док.СумаДокументу,
                    Підстава = Док.GetBasis()
                };

                await Новий.New();
                if (await Новий.Save())
                {
                    //Товари
                    foreach (var record in Док.Товари_TablePart.Records)
                        Новий.Товари_TablePart.Records.Add(new()
                        {
                            Номенклатура = record.Номенклатура,
                            ХарактеристикаНоменклатури = record.ХарактеристикаНоменклатури,
                            Серія = record.Серія,
                            Пакування = record.Пакування,
                            Коєфіціент = record.Коєфіціент,
                            Кількість = record.Кількість,
                            Ціна = record.Ціна,
                            Сума = record.Сума,
                            ДокументПоступлення = Док.GetDocumentPointer()
                        });

                    await Новий.Товари_TablePart.Save(false);
                }

                await ПоверненняТоварівПостачальнику_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    static async Task НаОснові_РозміщенняТоварівНаСкладі(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, true))
            {
                РозміщенняТоварівНаСкладі_Object Новий = new()
                {
                    Організація = Док.Організація,
                    Склад = Док.Склад,
                    Автор = Док.Автор,
                    Підрозділ = Док.Підрозділ,
                    Підстава = Док.GetBasis(),
                    ДокументПоступлення = Док.GetDocumentPointer()
                };

                await Новий.New();
                if (await Новий.Save())
                {
                    //Товари
                    foreach (var record in Док.Товари_TablePart.Records)
                        Новий.Товари_TablePart.Records.Add(new()
                        {
                            Номенклатура = record.Номенклатура,
                            ХарактеристикаНоменклатури = record.ХарактеристикаНоменклатури,
                            Серія = record.Серія,
                            Пакування = record.Пакування,
                            Коєфіціент = record.Коєфіціент,
                            Кількість = record.Кількість
                        });

                    await Новий.Товари_TablePart.Save(false);
                }

                await РозміщенняТоварівНаСкладі_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    static async Task НаОснові_ВнутрішнєСпоживанняТоварів(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, true))
            {
                ВнутрішнєСпоживанняТоварів_Object Новий = new()
                {
                    Організація = Док.Організація,
                    Склад = Док.Склад,
                    Валюта = Док.Валюта,
                    Автор = Док.Автор,
                    Підрозділ = Док.Підрозділ,
                    Підстава = Док.GetBasis()
                };

                await Новий.New();
                if (await Новий.Save())
                {
                    //Товари
                    foreach (var record in Док.Товари_TablePart.Records)
                        Новий.Товари_TablePart.Records.Add(new()
                        {
                            Номенклатура = record.Номенклатура,
                            ХарактеристикаНоменклатури = record.ХарактеристикаНоменклатури,
                            Серія = record.Серія,
                            Пакування = record.Пакування,
                            Коєфіціент = record.Коєфіціент,
                            Кількість = record.Кількість,
                            Ціна = record.Ціна,
                            Сума = record.Сума
                        });

                    await Новий.Товари_TablePart.Save(false);
                }

                await ВнутрішнєСпоживанняТоварів_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    static async Task НаОснові_ПереміщенняТоварів(UniqueID[] uniqueIDs)
    {
        foreach (UniqueID uniqueID in uniqueIDs)
        {
            ПоступленняТоварівТаПослуг_Object Док = new();
            if (await Док.Read(uniqueID, true))
            {
                ПереміщенняТоварів_Object Новий = new()
                {
                    Організація = Док.Організація,
                    СкладВідправник = Док.Склад,
                    Автор = Док.Автор,
                    Підрозділ = Док.Підрозділ,
                    Підстава = Док.GetBasis()
                };

                await Новий.New();
                if (await Новий.Save())
                {
                    //Товари
                    foreach (var record in Док.Товари_TablePart.Records)
                        Новий.Товари_TablePart.Records.Add(new()
                        {
                            Номенклатура = record.Номенклатура,
                            ХарактеристикаНоменклатури = record.ХарактеристикаНоменклатури,
                            Серія = record.Серія,
                            Пакування = record.Пакування,
                            Коєфіціент = record.Коєфіціент,
                            Кількість = record.Кількість
                        });

                    await Новий.Товари_TablePart.Save(false);
                }

                await ПереміщенняТоварів_Функції.OpenPageElement(false, Новий.UniqueID);
            }
        }
    }

    #endregion

    #region Друк

    protected override NameValue<Action<UniqueID[]>>[]? SetPrintMenu() => [
        new(ПоступленняТоварівТаПослуг_Const.FULLNAME, async (x) => await Друк_ПрибутковаНакладна(x))
    ];

    /// <summary>
    /// Друк виділених в списку накладних
    /// </summary>
    /// <param name="uniqueIDs">Масив ідентифікаторів</param>
    async Task Друк_ПрибутковаНакладна(UniqueID[] uniqueIDs)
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
                int indexPidval = indexTable + 2 + recordsCount; //Індекс підвалу із зміщенням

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

                workbook.SaveTmpAndOpen();
            }
        }
    }

    #endregion
}