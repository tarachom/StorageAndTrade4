
using Gtk;
using InterfaceGtk4;
using InterfaceGtk4.Report;

using AccountingSoftware;
using GeneratedCode;
using GeneratedCode.Довідники;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

//Регістр ТовариНаСкладах
using ТовариНаСкладах = GeneratedCode.РегістриНакопичення.ТовариНаСкладах_Const;

//Таблиці агрегованих даних
using Залишки = GeneratedCode.РегістриНакопичення.ТовариНаСкладах_Залишки_TablePart;
using ЗалишкиТаОбороти = GeneratedCode.РегістриНакопичення.ТовариНаСкладах_ЗалишкиТаОбороти_TablePart;

namespace StorageAndTrade;

[GObject.Subclass<FormReport>("Report_WarehouseStock")]
public partial class Звіт_ТовариНаСкладах : FormReport
{
    #region Модель

    [GObject.Subclass<GObject.Object>("Base")]
    public abstract partial class Модель_Основа
    {
        public Номенклатура_Pointer Номенклатура { get; set; } = new();
        public ХарактеристикиНоменклатури_Pointer Характеристика { get; set; } = new();
        public Склади_Pointer Склад { get; set; } = new();
        public СеріїНоменклатури_Pointer Серія { get; set; } = new();
        public ПакуванняОдиниціВиміру_Pointer ОдиницяВиміру { get; set; } = new();
    }

    [GObject.Subclass<Модель_Основа>("Ostatok")]
    public partial class Модель_Залишки : Модель_Основа
    {
        public static Модель_Залишки New() => NewWithProperties([]);
        public decimal ВНаявності { get; set; } = 0;
    }

    [GObject.Subclass<Модель_Основа>("Oborot")]
    public partial class Модель_Обороти : Модель_Основа
    {
        public static Модель_Обороти New() => NewWithProperties([]);
        public decimal ПочатковийЗалишок { get; set; } = 0;
        public decimal Прихід { get; set; } = 0;
        public decimal Розхід { get; set; } = 0;
        public decimal КінцевийЗалишок { get; set; } = 0;
    }

    [GObject.Subclass<Модель_Основа>("Document")]
    public partial class Модель_Документи : Модель_Основа
    {
        public static Модель_Документи New() => NewWithProperties([]);
        public DateTime Період { get; set; } = DateTime.MinValue;
        public string Рух { get; set; } = "";
        public Guid Документ { get; set; } = new();
        public NameAndText ДокументТип { get; set; } = new();
        public string ДокументНазва { get; set; } = "";
        public decimal ВНаявності { get; set; } = 0;
    }

    #endregion

    partial void Initialize()
    {
        {
            Button button = Button.NewWithLabel("Залишки");
            button.MarginEnd = 10;
            button.OnClicked += async (_, _) =>
            {
                button.Sensitive = false;
                await Сформувати_Залишки();
                button.Sensitive = true;
            };
            HBoxTop.Append(button);
        }

        {
            Button button = Button.NewWithLabel("Залишки та обороти");
            button.MarginEnd = 10;
            button.OnClicked += async (_, _) =>
            {
                button.Sensitive = false;
                await Сформувати_ЗалишкиТаОбороти();
                button.Sensitive = true;
            };
            HBoxTop.Append(button);
        }

        {
            Button button = Button.NewWithLabel("Документи");
            button.MarginEnd = 10;
            button.OnClicked += async (_, _) =>
            {
                button.Sensitive = false;
                await Сформувати_Документи();
                button.Sensitive = true;
            };
            HBoxTop.Append(button);
        }

        //Період
        Період.OnlyDate = true;
        Період.Period = PeriodForJournal.TypePeriod.ThisMonth;

        Номенклатура_Папка.Caption = "Номенклатура папка";
        Склад_Папка.Caption = "Склад папка";
    }

    public static Звіт_ТовариНаСкладах New()
    {
        Звіт_ТовариНаСкладах page = NewWithProperties([]);
        page.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return page;
    }

    #region Interface

    PeriodControl Період = PeriodControl.New();
    Номенклатура_PointerControl Номенклатура = Номенклатура_PointerControl.New();
    Номенклатура_Папки_PointerControl Номенклатура_Папка = Номенклатура_Папки_PointerControl.New();
    ХарактеристикиНоменклатури_PointerControl ХарактеристикиНоменклатури = ХарактеристикиНоменклатури_PointerControl.New();
    Склади_PointerControl Склад = Склади_PointerControl.New();
    Склади_Папки_PointerControl Склад_Папка = Склади_Папки_PointerControl.New();
    СеріїНоменклатури_PointerControl Серія = СеріїНоменклатури_PointerControl.New();

    protected override void BuildInterface(Box hBoxBody)
    {
        FunctionForInterfaces.ReportTwoBoxes Interface = FunctionForInterfaces.ForReportTwoBoxes();
        hBoxBody.Append(Interface.MainBox);

        CreatePeriod(Interface.PeriodStartBox);
        CreateStart(Interface.TopStartBox);
        CreateEnd(Interface.TopEndBox);
    }

    void CreatePeriod(Box vBox)
    {
        //Період
        CreateField(vBox, null, Період, Align.Start);
    }

    void CreateStart(Box vBox)
    {
        //Номенклатура
        CreateField(vBox, null, Номенклатура);

        //ХарактеристикиНоменклатури
        CreateField(vBox, null, ХарактеристикиНоменклатури);
        ХарактеристикиНоменклатури.BeforeClickOpenFunc = () => ХарактеристикиНоменклатури.Власник = Номенклатура.Pointer;

        //Склад
        CreateField(vBox, null, Склад);
    }

    void CreateEnd(Box vBox)
    {
        //Номенклатура папка
        CreateField(vBox, null, Номенклатура_Папка);

        //Склад папка
        CreateField(vBox, null, Склад_Папка);

        //Серія
        CreateField(vBox, null, Серія);
    }

    #endregion

    async Task Сформувати_Залишки()
    {
        #region SELECT

        bool isExistParent = false;

        string query = $@"
SELECT 
    ТовариНаСкладах.{Залишки.Номенклатура} AS Номенклатура, 
    Довідник_Номенклатура.{Номенклатура_Const.Назва} AS Номенклатура_Назва, 
    ТовариНаСкладах.{Залишки.ХарактеристикаНоменклатури} AS Характеристика,
    Довідник_ХарактеристикиНоменклатури.{ХарактеристикиНоменклатури_Const.Назва} AS Характеристика_Назва,
    ТовариНаСкладах.{Залишки.Склад} AS Склад,
    Довідник_Склади.{Склади_Const.Назва} AS Склад_Назва,
    ТовариНаСкладах.{Залишки.Серія} AS Серія,
    Довідник_СеріїНоменклатури.{СеріїНоменклатури_Const.Номер} AS Серія_Номер,
    Довідник_ПакуванняОдиниціВиміру.uid AS ОдиницяВиміру,
    Довідник_ПакуванняОдиниціВиміру.{ПакуванняОдиниціВиміру_Const.Назва} AS ОдиницяВиміру_Назва,
    ROUND(SUM(ТовариНаСкладах.{Залишки.ВНаявності}), 2) AS ВНаявності    
FROM 
    {Залишки.TABLE} AS ТовариНаСкладах
    LEFT JOIN {Номенклатура_Const.TABLE} AS Довідник_Номенклатура ON Довідник_Номенклатура.uid = 
        ТовариНаСкладах.{Залишки.Номенклатура}
    LEFT JOIN {ХарактеристикиНоменклатури_Const.TABLE} AS Довідник_ХарактеристикиНоменклатури ON Довідник_ХарактеристикиНоменклатури.uid = 
        ТовариНаСкладах.{Залишки.ХарактеристикаНоменклатури}
    LEFT JOIN {Склади_Const.TABLE} AS Довідник_Склади ON Довідник_Склади.uid = 
        ТовариНаСкладах.{Залишки.Склад}
    LEFT JOIN {СеріїНоменклатури_Const.TABLE} AS Довідник_СеріїНоменклатури ON Довідник_СеріїНоменклатури.uid = 
        ТовариНаСкладах.{Залишки.Серія}
    LEFT JOIN {ПакуванняОдиниціВиміру_Const.TABLE} AS Довідник_ПакуванняОдиниціВиміру ON Довідник_ПакуванняОдиниціВиміру.uid = 
        Довідник_Номенклатура.{Номенклатура_Const.ОдиницяВиміру}
";
        #region WHERE

        //Відбір по всіх вкладених папках вибраної папки Номенклатури
        if (!Номенклатура_Папка.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Номенклатура.{Номенклатура_Const.Папка} IN 
(
    WITH RECURSIVE r AS 
    (
        SELECT uid
        FROM {Номенклатура_Папки_Const.TABLE}
        WHERE {Номенклатура_Папки_Const.TABLE}.uid = '{Номенклатура_Папка.Pointer.UniqueID}'
        UNION ALL
        SELECT {Номенклатура_Папки_Const.TABLE}.uid
        FROM {Номенклатура_Папки_Const.TABLE}
            JOIN r ON {Номенклатура_Папки_Const.TABLE}.{Номенклатура_Папки_Const.Родич} = r.uid
    ) SELECT uid FROM r
)
";
        }

        //Відбір по вибраному елементу Номенклатура
        if (!Номенклатура.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Номенклатура.uid = '{Номенклатура.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Характеристики Номенклатури
        if (!ХарактеристикиНоменклатури.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_ХарактеристикиНоменклатури.uid = '{ХарактеристикиНоменклатури.Pointer.UniqueID}'
";
        }

        //Відбір по всіх вкладених папках вибраної папки Склади
        if (!Склад_Папка.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Склади.{Склади_Const.Папка} IN 
(
    WITH RECURSIVE r AS 
    (
        SELECT uid
        FROM {Склади_Папки_Const.TABLE}
        WHERE {Склади_Папки_Const.TABLE}.uid = '{Склад_Папка.Pointer.UniqueID}'
        UNION ALL
        SELECT {Склади_Папки_Const.TABLE}.uid
        FROM {Склади_Папки_Const.TABLE}
            JOIN r ON {Склади_Папки_Const.TABLE}.{Склади_Папки_Const.Родич} = r.uid
    ) SELECT uid FROM r
)
";
        }

        //Відбір по вибраному елементу Склади
        if (!Склад.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Склади.uid = '{Склад.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Серії Номенклатури
        if (!Серія.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_СеріїНоменклатури.uid = '{Серія.Pointer.UniqueID}'
";
        }

        #endregion

        query += $@"
GROUP BY 
    GROUPING SETS (
    (
        Номенклатура, Номенклатура_Назва, 
        Характеристика, Характеристика_Назва,
        Склад, Склад_Назва,
        Серія, Серія_Номер,
        ОдиницяВиміру, ОдиницяВиміру_Назва
    ), ())
HAVING
    SUM(ТовариНаСкладах.{Залишки.ВНаявності}) != 0  
ORDER BY 
    Номенклатура_Назва
";
        #endregion

        SelectRequest_Record res = await Config.Kernel.DataBase.SelectRequest(query);
        IEnumerable<Модель_Залишки> data = res.ListRow.Select(item =>
        {
            Модель_Залишки row = Модель_Залишки.New();
            row.Номенклатура = new(item["Номенклатура"], item["Номенклатура_Назва"]);
            row.Характеристика = new(item["Характеристика"], item["Характеристика_Назва"]);
            row.Склад = new(item["Склад"], item["Склад_Назва"]);
            row.Серія = new(item["Серія"], item["Серія_Номер"]);
            row.ОдиницяВиміру = new(item["ОдиницяВиміру"], item["ОдиницяВиміру_Назва"]);
            row.ВНаявності = (decimal)item["ВНаявності"];
            return row;
        });

        Columns<Модель_Залишки>[] columns = [
            new()
            {
                Title = "Номенклатура",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Номенклатура_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Номенклатура]
            },
            new()
            {
                Title = "Характеристика",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ХарактеристикиНоменклатури_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Залишки row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.Характеристика]
            },
            new()
            {
                Title = "Склад",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Склади_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Склад]
            },
            new()
            {
                Title = "Серія",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await СеріїНоменклатури_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Серія]
            },
            new()
            {
                Title = "Од.",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ПакуванняОдиниціВиміру_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Залишки row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.ОдиницяВиміру]
            },
            new()
            {
                Title = "В наявності",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.ВНаявності]
            },
        ];

        ReportPage report = ReportPage.New();
        report.Create(columns, data);
        report.OnExcel = async () =>
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Залишки");

            int index = 0;

            //Header
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 11;
                font.FontName = "Arial";
                font.IsBold = true;

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                style.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;

                style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                IRow row = sheet.CreateRow(index);
                for (int i = 0; i < columns.Length; i++)
                {
                    ICell cell = row.SetCellValue(i, columns[i].Title);
                    cell.CellStyle = style;
                }

                sheet.CreateFreezePane(0, index + 1); //Закріпити заголовок
                sheet.AutoSizeRow(index);
            }

            index++;

            //Body
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 10;
                font.FontName = "Arial";

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                foreach (var item in data)
                {
                    IRow row = sheet.CreateRow(index);
                    row.RowStyle = style;
                    row.SetValues(
                        item.Номенклатура,
                        item.Характеристика,
                        item.Склад,
                        item.Серія,
                        item.ОдиницяВиміру,
                        item.ВНаявності
                    );

                    sheet.AutoSizeRow(index);

                    index++;
                }
            }

            //Фільтр для колонок 
            if (data.Any())
                sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, data.Count() - 1, 0, columns.Length - 1));

            //Авторозмір для колонок
            for (int i = 0; i < columns.Length; i++)
                sheet.AutoSizeColumn(i);


            workbook.SaveTmpAndOpen("report_1.xlsx");
        };

        NotebookFuncReport.CreatePage("Залишки", report);
    }

    async Task Сформувати_ЗалишкиТаОбороти()
    {
        #region SELECT

        bool isExistParent = false;

        string query = $@"
WITH 
ПочатковийЗалишок AS
(
    SELECT 
        ТовариНаСкладах.{Залишки.Номенклатура} AS Номенклатура, 
        ТовариНаСкладах.{Залишки.ХарактеристикаНоменклатури} AS Характеристика,
        ТовариНаСкладах.{Залишки.Склад} AS Склад,
        ТовариНаСкладах.{Залишки.Серія} AS Серія,
        SUM(ТовариНаСкладах.{Залишки.ВНаявності}) AS ВНаявності
    FROM 
        {Залишки.TABLE} AS ТовариНаСкладах
    WHERE
        ТовариНаСкладах.{Залишки.Період} < @ПочатокПеріоду
    GROUP BY Номенклатура, Характеристика, Склад, Серія
),
ЗалишкиТаОборотиЗаПеріод AS
(
    SELECT 
        ТовариНаСкладах.{ЗалишкиТаОбороти.Номенклатура} AS Номенклатура, 
        ТовариНаСкладах.{ЗалишкиТаОбороти.ХарактеристикаНоменклатури} AS Характеристика,
        ТовариНаСкладах.{ЗалишкиТаОбороти.Склад} AS Склад,
        ТовариНаСкладах.{ЗалишкиТаОбороти.Серія} AS Серія,
        SUM(ТовариНаСкладах.{ЗалишкиТаОбороти.ВНаявностіПрихід}) AS ВНаявностіПрихід,
        SUM(ТовариНаСкладах.{ЗалишкиТаОбороти.ВНаявностіРозхід}) AS ВНаявностіРозхід,
        SUM(ТовариНаСкладах.{ЗалишкиТаОбороти.ВНаявностіЗалишок}) AS ВНаявностіЗалишок
    FROM 
        {ЗалишкиТаОбороти.TABLE} AS ТовариНаСкладах
    WHERE
        ТовариНаСкладах.{ЗалишкиТаОбороти.Період} >= @ПочатокПеріоду AND
        ТовариНаСкладах.{ЗалишкиТаОбороти.Період} <= @КінецьПеріоду
    GROUP BY Номенклатура, Характеристика, Склад, Серія
),
КінцевийЗалишок AS
(
    SELECT 
        Номенклатура,
        Характеристика,
        Склад,
        Серія,
        ВНаявності AS Залишок
    FROM ПочатковийЗалишок

    UNION ALL

    SELECT
        Номенклатура,
        Характеристика,
        Склад,
        Серія,
        ВНаявностіЗалишок AS Залишок
    FROM ЗалишкиТаОборотиЗаПеріод
)
SELECT 
    Номенклатура,
    Довідник_Номенклатура.{Номенклатура_Const.Назва} AS Номенклатура_Назва,
    Характеристика,
    Довідник_ХарактеристикиНоменклатури.{ХарактеристикиНоменклатури_Const.Назва} AS Характеристика_Назва,
    Склад,
    Довідник_Склади.{Склади_Const.Назва} AS Склад_Назва,
    Серія,
    Довідник_СеріїНоменклатури.{СеріїНоменклатури_Const.Номер} AS Серія_Номер,
    Довідник_ПакуванняОдиниціВиміру.uid AS ОдиницяВиміру,
    Довідник_ПакуванняОдиниціВиміру.{ПакуванняОдиниціВиміру_Const.Назва} AS ОдиницяВиміру_Назва,
    ROUND(SUM(ПочатковийЗалишок), 2) AS ПочатковийЗалишок,
    ROUND(SUM(Прихід), 2) AS Прихід,
    ROUND(SUM(Розхід), 2) AS Розхід,
    ROUND(SUM(КінцевийЗалишок), 2) AS КінцевийЗалишок
FROM 
(
    SELECT 
        Номенклатура,
        Характеристика,
        Склад,
        Серія,
        ВНаявності AS ПочатковийЗалишок,
        0 AS Прихід,
        0 AS Розхід,
        0 AS КінцевийЗалишок
    FROM ПочатковийЗалишок

    UNION ALL

    SELECT
        Номенклатура,
        Характеристика,
        Склад,
        Серія,
        0 AS ПочатковийЗалишок,
        ВНаявностіПрихід AS Прихід,
        ВНаявностіРозхід AS Розхід,
        0 AS КінцевийЗалишок
    FROM ЗалишкиТаОборотиЗаПеріод

    UNION ALL

    SELECT 
        Номенклатура,
        Характеристика,
        Склад,
        Серія,
        0 AS ПочатковийЗалишок,
        0 AS Прихід,
        0 AS Розхід,
        Залишок AS КінцевийЗалишок
    FROM КінцевийЗалишок
) AS ЗалишкиТаОбороти
    LEFT JOIN {Номенклатура_Const.TABLE} AS Довідник_Номенклатура ON 
        Довідник_Номенклатура.uid = Номенклатура

    LEFT JOIN {ХарактеристикиНоменклатури_Const.TABLE} AS Довідник_ХарактеристикиНоменклатури ON 
        Довідник_ХарактеристикиНоменклатури.uid = Характеристика

    LEFT JOIN {Склади_Const.TABLE} AS Довідник_Склади ON 
        Довідник_Склади.uid = Склад

    LEFT JOIN {СеріїНоменклатури_Const.TABLE} AS Довідник_СеріїНоменклатури ON 
        Довідник_СеріїНоменклатури.uid = Серія
        
    LEFT JOIN {ПакуванняОдиниціВиміру_Const.TABLE} AS Довідник_ПакуванняОдиниціВиміру ON 
        Довідник_ПакуванняОдиниціВиміру.uid = Довідник_Номенклатура.{Номенклатура_Const.ОдиницяВиміру}
";

        #region WHERE

        //Відбір по всіх вкладених папках вибраної папки Номенклатури
        if (!Номенклатура_Папка.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Номенклатура.{Номенклатура_Const.Папка} IN 
(
    WITH RECURSIVE r AS 
    (
        SELECT uid
        FROM {Номенклатура_Папки_Const.TABLE}
        WHERE {Номенклатура_Папки_Const.TABLE}.uid = '{Номенклатура_Папка.Pointer.UniqueID}'
        UNION ALL
        SELECT {Номенклатура_Папки_Const.TABLE}.uid
        FROM {Номенклатура_Папки_Const.TABLE}
            JOIN r ON {Номенклатура_Папки_Const.TABLE}.{Номенклатура_Папки_Const.Родич} = r.uid
    ) SELECT uid FROM r
)
";
        }

        //Відбір по вибраному елементу Номенклатура
        if (!Номенклатура.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Номенклатура = '{Номенклатура.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Характеристики Номенклатури
        if (!ХарактеристикиНоменклатури.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Характеристика = '{ХарактеристикиНоменклатури.Pointer.UniqueID}'
";
        }

        //Відбір по всіх вкладених папках вибраної папки Склади
        if (!Склад_Папка.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Довідник_Склади.{Склади_Const.Папка} IN 
(
    WITH RECURSIVE r AS 
    (
        SELECT uid
        FROM {Склади_Папки_Const.TABLE}
        WHERE {Склади_Папки_Const.TABLE}.uid = '{Склад_Папка.Pointer.UniqueID}'
        UNION ALL
        SELECT {Склади_Папки_Const.TABLE}.uid
        FROM {Склади_Папки_Const.TABLE}
            JOIN r ON {Склади_Папки_Const.TABLE}.{Склади_Папки_Const.Родич} = r.uid
    ) SELECT uid FROM r
)
";
        }

        //Відбір по вибраному елементу Склади
        if (!Склад.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Склад = '{Склад.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Серії Номенклатури
        if (!Серія.Pointer.IsEmpty())
        {
            query += isExistParent ? "AND" : "WHERE";
            isExistParent = true;

            query += $@"
Серія = '{Серія.Pointer.UniqueID}'
";
        }

        #endregion

        query += @"
GROUP BY 
    GROUPING SETS (
    (
        Номенклатура, Номенклатура_Назва, 
        Характеристика, Характеристика_Назва,
        Склад, Склад_Назва,
        Серія, Серія_Номер,
        ОдиницяВиміру, ОдиницяВиміру_Назва
    ), ())

HAVING 
    SUM(ПочатковийЗалишок) != 0 OR 
    SUM(Прихід) != 0 OR
    SUM(Розхід) != 0 OR
    SUM(КінцевийЗалишок) != 0 

ORDER BY 
    Номенклатура_Назва, 
    Характеристика_Назва, 
    Склад_Назва
";

        #endregion

        SelectRequest_Record res = await Config.Kernel.DataBase.SelectRequest(query, new() {
            { "ПочатокПеріоду",Період.DateStartControl.DayBeginning()},
            { "КінецьПеріоду", Період.DateStopControl.DayEnd() }
        });

        IEnumerable<Модель_Обороти> data = res.ListRow.Select(item =>
        {
            Модель_Обороти row = Модель_Обороти.New();
            row.Номенклатура = new(item["Номенклатура"], item["Номенклатура_Назва"]);
            row.Характеристика = new(item["Характеристика"], item["Характеристика_Назва"]);
            row.Склад = new(item["Склад"], item["Склад_Назва"]);
            row.Серія = new(item["Серія"], item["Серія_Номер"]);
            row.ОдиницяВиміру = new(item["ОдиницяВиміру"], item["ОдиницяВиміру_Назва"]);
            row.ПочатковийЗалишок = (decimal)item["ПочатковийЗалишок"];
            row.Прихід = (decimal)item["Прихід"];
            row.Розхід = (decimal)item["Розхід"];
            row.КінцевийЗалишок = (decimal)item["КінцевийЗалишок"];
            return row;
        });

        Columns<Модель_Обороти>[] columns = [
            new()
            {
                Title = "Номенклатура",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Номенклатура_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Номенклатура]
            },
            new()
            {
                Title = "Характеристика",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ХарактеристикиНоменклатури_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Обороти row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.Характеристика]
            },
            new()
            {
                Title = "Склад",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Склади_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Склад]
            },
            new()
            {
                Title = "Серія",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await СеріїНоменклатури_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Серія]
            },
            new()
            {
                Title = "Од.",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ПакуванняОдиниціВиміру_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Обороти row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.ОдиницяВиміру]
            },
            new()
            {
                Title = "Початковий\nзалишок",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.ПочатковийЗалишок]
            },
            new()
            {
                Title = "Прихід",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.Прихід]
            },
            new()
            {
                Title = "Розхід",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.Розхід]
            },
            new()
            {
                Title = "Кінцевий\nзалишок",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.КінцевийЗалишок]
            },
        ];

        ReportPage report = ReportPage.New();
        report.Create(columns, data);
        report.OnExcel = async () =>
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Залишки");

            int index = 0;

            //Header
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 11;
                font.FontName = "Arial";
                font.IsBold = true;

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                style.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;

                style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                IRow row = sheet.CreateRow(index);
                for (int i = 0; i < columns.Length; i++)
                {
                    ICell cell = row.SetCellValue(i, columns[i].Title);
                    cell.CellStyle = style;
                }

                sheet.CreateFreezePane(0, index + 1); //Закріпити заголовок
                sheet.AutoSizeRow(index);
            }

            index++;

            //Body
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 10;
                font.FontName = "Arial";

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                foreach (var item in data)
                {
                    IRow row = sheet.CreateRow(index);
                    row.RowStyle = style;
                    row.SetValues(
                        item.Номенклатура,
                        item.Характеристика,
                        item.Склад,
                        item.Серія,
                        item.ОдиницяВиміру,
                        item.ПочатковийЗалишок,
                        item.Прихід,
                        item.Розхід,
                        item.КінцевийЗалишок
                    );

                    sheet.AutoSizeRow(index);

                    index++;
                }
            }

            //Фільтр для колонок 
            if (data.Any())
                sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, data.Count() - 1, 0, columns.Length - 1));

            //Авторозмір для колонок
            for (int i = 0; i < columns.Length; i++)
                sheet.AutoSizeColumn(i);


            workbook.SaveTmpAndOpen("report_2.xlsx");
        };

        NotebookFuncReport.CreatePage("Залишки та обороти", report);
    }

    async Task Сформувати_Документи()
    {
        #region SELECT

        string query = $@"
WITH 
Вибірка AS
(
        SELECT 
        ТовариНаСкладах.period AS Період,
        ТовариНаСкладах.income AS Рух,
        ТовариНаСкладах.owner AS Документ,
        ТовариНаСкладах.ownertype AS Документ_Тип,
        {SpecialFunc.CompositePresentation}(ТовариНаСкладах.owner, ТовариНаСкладах.ownertype) AS Документ_Назва,
        ТовариНаСкладах.{ТовариНаСкладах.Номенклатура} AS Номенклатура,
        ТовариНаСкладах.{ТовариНаСкладах.ХарактеристикаНоменклатури} AS Характеристика,
        ТовариНаСкладах.{ТовариНаСкладах.Склад} AS Склад,
        ТовариНаСкладах.{ТовариНаСкладах.Серія} AS Серія,
        ТовариНаСкладах.{ТовариНаСкладах.ВНаявності} AS ВНаявності
    FROM
        {ТовариНаСкладах.TABLE} AS ТовариНаСкладах
    WHERE
        (ТовариНаСкладах.period >= @ПочатокПеріоду AND ТовариНаСкладах.period <= @КінецьПеріоду)
";

        #region WHERE

        //Відбір по вибраному елементу Номенклатура
        if (!Номенклатура.Pointer.IsEmpty())
        {
            query += $@"
AND ТовариНаСкладах.{ТовариНаСкладах.Номенклатура} = '{Номенклатура.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Характеристики Номенклатури
        if (!ХарактеристикиНоменклатури.Pointer.IsEmpty())
        {
            query += $@"
AND ТовариНаСкладах.{ТовариНаСкладах.ХарактеристикаНоменклатури} = '{ХарактеристикиНоменклатури.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Склади
        if (!Склад.Pointer.IsEmpty())
        {
            query += $@"
AND ТовариНаСкладах.{ТовариНаСкладах.Склад} = '{Склад.Pointer.UniqueID}'
";
        }

        //Відбір по вибраному елементу Серії Номенклатури
        if (!Серія.Pointer.IsEmpty())
        {
            query += $@"
AND ТовариНаСкладах.{ТовариНаСкладах.Серія} = '{Серія.Pointer.UniqueID}'
";
        }

        #endregion

        query += $@"
)
SELECT 
    (CASE WHEN Рух THEN '+' ELSE '-' END) AS Рух,
    Період,
    Документ,
    Документ_Тип,
    Документ_Назва,
    Номенклатура,
    Довідник_Номенклатура.{Номенклатура_Const.Назва} AS Номенклатура_Назва, 
    Характеристика,
    Довідник_ХарактеристикиНоменклатури.{ХарактеристикиНоменклатури_Const.Назва} AS Характеристика_Назва,
    Склад,
    Довідник_Склади.{Склади_Const.Назва} AS Склад_Назва,
    Серія,
    Довідник_СеріїНоменклатури.{СеріїНоменклатури_Const.Номер} AS Серія_Номер,
    Довідник_ПакуванняОдиниціВиміру.uid AS ОдиницяВиміру,
    Довідник_ПакуванняОдиниціВиміру.{ПакуванняОдиниціВиміру_Const.Назва} AS ОдиницяВиміру_Назва,
    ВНаявності
FROM 
    Вибірка
    LEFT JOIN {Номенклатура_Const.TABLE} AS Довідник_Номенклатура ON Довідник_Номенклатура.uid = 
        Вибірка.Номенклатура
    LEFT JOIN {ХарактеристикиНоменклатури_Const.TABLE} AS Довідник_ХарактеристикиНоменклатури ON Довідник_ХарактеристикиНоменклатури.uid = 
        Вибірка.Характеристика
    LEFT JOIN {Склади_Const.TABLE} AS Довідник_Склади ON Довідник_Склади.uid = 
        Вибірка.Склад
    LEFT JOIN {СеріїНоменклатури_Const.TABLE} AS Довідник_СеріїНоменклатури ON Довідник_СеріїНоменклатури.uid = 
        Вибірка.Серія
    LEFT JOIN {ПакуванняОдиниціВиміру_Const.TABLE} AS Довідник_ПакуванняОдиниціВиміру ON Довідник_ПакуванняОдиниціВиміру.uid = 
        Довідник_Номенклатура.{Номенклатура_Const.ОдиницяВиміру}
ORDER BY 
    Період ASC
";

        #endregion

        SelectRequest_Record res = await Config.Kernel.DataBase.SelectRequest(query, new() {
            { "ПочатокПеріоду",Період.DateStartControl.DayBeginning()},
            { "КінецьПеріоду", Період.DateStopControl.DayEnd() }
        });

        IEnumerable<Модель_Документи> data = res.ListRow.Select(item =>
        {
            Модель_Документи row = Модель_Документи.New();
            row.Рух = (string)item["Рух"];
            row.Період = (DateTime)item["Період"];
            row.Документ = (Guid)item["Документ"];
            row.ДокументТип = (NameAndText)item["Документ_Тип"];
            row.ДокументНазва = (string)item["Документ_Назва"];
            row.Номенклатура = new(item["Номенклатура"], item["Номенклатура_Назва"]);
            row.Характеристика = new(item["Характеристика"], item["Характеристика_Назва"]);
            row.Склад = new(item["Склад"], item["Склад_Назва"]);
            row.Серія = new(item["Серія"], item["Серія_Номер"]);
            row.ОдиницяВиміру = new(item["ОдиницяВиміру"], item["ОдиницяВиміру_Назва"]);
            row.ВНаявності = (decimal)item["ВНаявності"];
            return row;
        });

        Columns<Модель_Документи>[] columns = [
            new()
            {
                Title = "Рух",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.Center;
                    return w;
                },
                Value = x => [x.Рух]
            },
            new()
            {
                Title = "Період",
                Cell = LabelReportCell.New,
                Value = x => [x.Період]
            },
            new()
            {
                Title = "Документ",
                Cell = LabelReportCell.New,
                Value = x => [x.ДокументНазва]
            },
            new()
            {
                Title = "Номенклатура",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Номенклатура_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Номенклатура]
            },
            new()
            {
                Title = "Характеристика",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ХарактеристикиНоменклатури_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Документи row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.Характеристика]
            },
            new()
            {
                Title = "Склад",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await Склади_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Склад]
            },
            new()
            {
                Title = "Серія",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (_, x) => await СеріїНоменклатури_Функції.OpenPageList(x.UniqueID);
                    return w;
                },
                Value = x => [x.Серія]
            },
            new()
            {
                Title = "Од.",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async (r, x) => await ПакуванняОдиниціВиміру_Функції.OpenPageList(x.UniqueID,
                        Власник: (r is Модель_Документи row) ? row.Номенклатура: null);
                    return w;
                },
                Value = x => [x.ОдиницяВиміру]
            },
            new()
            {
                Title = "В наявності",
                Cell = () => {
                    var w = LabelReportCell.New();
                    w.Halign = Align.End;
                    return w;
                },
                Value = x => [x.ВНаявності]
            },
        ];

        ReportPage report = ReportPage.New();
        report.Create(columns, data);
        report.OnExcel = async () =>
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Залишки");

            int index = 0;

            //Header
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 11;
                font.FontName = "Arial";
                font.IsBold = true;

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                style.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
                style.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;

                style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                IRow row = sheet.CreateRow(index);
                for (int i = 0; i < columns.Length; i++)
                {
                    ICell cell = row.SetCellValue(i, columns[i].Title);
                    cell.CellStyle = style;
                }

                sheet.CreateFreezePane(0, index + 1); //Закріпити заголовок
                sheet.AutoSizeRow(index);
            }

            index++;

            //Body
            {
                XSSFFont font = (XSSFFont)workbook.CreateFont();
                font.FontHeightInPoints = 10;
                font.FontName = "Arial";

                XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
                style.SetFont(font);

                foreach (var item in data)
                {
                    IRow row = sheet.CreateRow(index);
                    row.RowStyle = style;
                    row.SetValues(
                        item.Рух,
                        item.Період,
                        item.ДокументНазва,
                        item.Номенклатура,
                        item.Характеристика,
                        item.Склад,
                        item.Серія,
                        item.ОдиницяВиміру,
                        item.ВНаявності
                    );

                    sheet.AutoSizeRow(index);

                    index++;
                }
            }

            //Фільтр для колонок 
            if (data.Any())
                sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, data.Count() - 1, 0, columns.Length - 1));

            //Авторозмір для колонок
            for (int i = 0; i < columns.Length; i++)
                sheet.AutoSizeColumn(i);

            workbook.SaveTmpAndOpen("report_3.xlsx");
        };

        NotebookFuncReport.CreatePage("Документи", report);
    }
}