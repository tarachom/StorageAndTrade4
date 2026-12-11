
using Gtk;
using InterfaceGtk4;
using InterfaceGtk4.Report;

using AccountingSoftware;
using GeneratedCode;
using GeneratedCode.Довідники;
using GeneratedCode.Перелічення;
using GeneratedCode.РегістриНакопичення;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace StorageAndTrade;

[GObject.Subclass<FormReport>("Report_WarehouseStock")]
public partial class Звіт_ТовариНаСкладах : FormReport
{
    #region Модель

    [GObject.Subclass<GObject.Object>("Report_WarehouseStock_Item")]
    public partial class ItemRow
    {
        public static ItemRow New() => NewWithProperties([]);
        public Номенклатура_Pointer Номенклатура { get; set; } = new();
        public ХарактеристикиНоменклатури_Pointer Характеристика { get; set; } = new();
        public Склади_Pointer Склад { get; set; } = new();
        public СеріїНоменклатури_Pointer Серія { get; set; } = new();
        public ПакуванняОдиниціВиміру_Pointer ОдиницяВиміру { get; set; } = new();
        public decimal ВНаявності { get; set; } = 0;
    }

    #endregion

    #region Filter

    Номенклатура_PointerControl Номенклатура = Номенклатура_PointerControl.New();
    Номенклатура_Папки_PointerControl Номенклатура_Папка = Номенклатура_Папки_PointerControl.New();
    ХарактеристикиНоменклатури_PointerControl ХарактеристикиНоменклатури = ХарактеристикиНоменклатури_PointerControl.New();
    Склади_PointerControl Склад = Склади_PointerControl.New();
    Склади_Папки_PointerControl Склад_Папка = Склади_Папки_PointerControl.New();
    СеріїНоменклатури_PointerControl Серія = СеріїНоменклатури_PointerControl.New();

    #endregion

    partial void Initialize()
    {
        Button bOstatok = Button.NewWithLabel("Залишки");
        bOstatok.MarginEnd = 10;
        bOstatok.OnClicked += async (_, _) => await Залишки();
        HBoxTop.Append(bOstatok);

        Button bOborot = Button.NewWithLabel("Залишки та обороти");
        bOborot.MarginEnd = 10;
        //bOborot.OnClicked += async (_, _) => await Load();
        HBoxTop.Append(bOborot);

        Button bDocuments = Button.NewWithLabel("Документи");
        bDocuments.MarginEnd = 10;
        //bDocuments.OnClicked += async (_, _) => await Load();
        HBoxTop.Append(bDocuments);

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

    protected override void BuildInterface(Box hBoxBody)
    {
        FunctionForInterfaces.ReportTwoBoxes Interface = FunctionForInterfaces.ForReportTwoBoxes();
        hBoxBody.Append(Interface.MainBox);

        CreateStart(Interface.TopStartBox);
        CreateEnd(Interface.TopEndBox);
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

    async Task Залишки()
    {
        #region SELECT

        bool isExistParent = false;

        string query = $@"
SELECT 
    ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Номенклатура} AS Номенклатура, 
    Довідник_Номенклатура.{Номенклатура_Const.Назва} AS Номенклатура_Назва, 
    ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.ХарактеристикаНоменклатури} AS Характеристика,
    Довідник_ХарактеристикиНоменклатури.{ХарактеристикиНоменклатури_Const.Назва} AS Характеристика_Назва,
    ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Склад} AS Склад,
    Довідник_Склади.{Склади_Const.Назва} AS Склад_Назва,
    ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Серія} AS Серія,
    Довідник_СеріїНоменклатури.{СеріїНоменклатури_Const.Номер} AS Серія_Номер,
    Довідник_ПакуванняОдиниціВиміру.uid AS ОдиницяВиміру,
    Довідник_ПакуванняОдиниціВиміру.{ПакуванняОдиниціВиміру_Const.Назва} AS ОдиницяВиміру_Назва,
    ROUND(SUM(ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.ВНаявності}), 2) AS ВНаявності    
FROM 
    {ТовариНаСкладах_Залишки_TablePart.TABLE} AS ТовариНаСкладах
    LEFT JOIN {Номенклатура_Const.TABLE} AS Довідник_Номенклатура ON Довідник_Номенклатура.uid = 
        ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Номенклатура}
    LEFT JOIN {ХарактеристикиНоменклатури_Const.TABLE} AS Довідник_ХарактеристикиНоменклатури ON Довідник_ХарактеристикиНоменклатури.uid = 
        ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.ХарактеристикаНоменклатури}
    LEFT JOIN {Склади_Const.TABLE} AS Довідник_Склади ON Довідник_Склади.uid = 
        ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Склад}
    LEFT JOIN {СеріїНоменклатури_Const.TABLE} AS Довідник_СеріїНоменклатури ON Довідник_СеріїНоменклатури.uid = 
        ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.Серія}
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
    SUM(ТовариНаСкладах.{ТовариНаСкладах_Залишки_TablePart.ВНаявності}) != 0  
ORDER BY 
    Номенклатура_Назва
";
        #endregion

        SelectRequest_Record res = await Config.Kernel.DataBase.SelectRequest(query);
        var data = res.ListRow.Select(item =>
        {
            ItemRow row = ItemRow.New();
            row.Номенклатура = new(item["Номенклатура"], item["Номенклатура_Назва"]);
            row.Характеристика = new(item["Характеристика"], item["Характеристика_Назва"]);
            row.Склад = new(item["Склад"], item["Склад_Назва"]);
            row.Серія = new(item["Серія"], item["Серія_Номер"]);
            row.ОдиницяВиміру = new(item["ОдиницяВиміру"], item["ОдиницяВиміру_Назва"]);
            row.ВНаявності = (decimal)item["ВНаявності"];
            return row;
        });

        Columns<ItemRow>[] columns = [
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
                        Власник: (r is ItemRow row) ? row.Номенклатура: null);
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
                        Власник: (r is ItemRow row) ? row.Номенклатура: null);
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

                foreach (ItemRow item in data)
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
}