
using Gtk;
using InterfaceGtk4;
using InterfaceGtk4.Report;

using AccountingSoftware;
using GeneratedCode;
using GeneratedCode.Довідники;
using GeneratedCode.Перелічення;

using Залишки = GeneratedCode.РегістриНакопичення.БухгалтерськіОперації_Залишки_TablePart;
using GeneratedCode.Довідники.ТабличніСписки;

namespace StorageAndTrade;

[GObject.Subclass<FormReport>("Report_9fAhQS5xLkGxSrQ4MEw85")]
public partial class ReportTest2 : FormReport
{
    #region Модель

    [GObject.Subclass<GObject.Object>()]
    public partial class ItemRow
    {
        public static ItemRow New() => NewWithProperties([]);
        public DateOnly Період { get; set; }
        public Організації_Pointer Організація { get; set; } = new();
        public ПланРахунків_Pointer Рахунок { get; set; } = new();
        public Валюти_Pointer Валюта { get; set; } = new();
        public decimal Дебет { get; set; }
        public decimal Кредит { get; set; }
    }

    #endregion

    Button bRun = Button.NewWithLabel("Сформувати");

    partial void Initialize()
    {
        bRun.MarginEnd = 10;
        bRun.OnClicked += async (_, _) => await Load();
        HBoxTop.Append(bRun);
    }

    public static ReportTest2 New()
    {
        ReportTest2 page = NewWithProperties([]);
        page.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return page;
    }

    async Task Load()
    {
        /*
        string query = $@"
SELECT
    Залишки.{Залишки.Період} AS Період,

    Залишки.{Залишки.Організація} AS Організація,
    Довідник_Організації.{Організації_Const.Назва} AS Організація_Назва,

    Залишки.{Залишки.Рахунок} AS Рахунок,
    Довідник_ПланРахунків.{ПланРахунків_Const.Назва} AS Рахунок_Назва,
    {ПланРахунків_Const.ЦеГрупа}

    Залишки.{Залишки.Валюта} AS Валюта,
    Довідник_Валюти.{Валюти_Const.Назва} AS Валюта_Назва,

    Залишки.{Залишки.Дебет} AS Дебет,
    Залишки.{Залишки.Кредит} AS Кредит
FROM
    {Залишки.TABLE} AS Залишки

    LEFT JOIN {Організації_Const.TABLE} AS Довідник_Організації ON 
        Довідник_Організації.uid = Залишки.{Залишки.Організація}

    LEFT JOIN {ПланРахунків_Const.TABLE} AS Довідник_ПланРахунків ON 
        Довідник_ПланРахунків.uid = Залишки.{Залишки.Рахунок}

    LEFT JOIN {Валюти_Const.TABLE} AS Довідник_Валюти ON 
        Довідник_Валюти.uid = Залишки.{Залишки.Валюта}

ORDER BY 
    Період
";*/

        string query = $@"
WITH RECURSIVE
-- 1. Будуємо дерево плану рахунків зверху вниз (сортування за Кодом)
ДеревоРахунків AS (
    -- Кореневі папки та рахунки (без батька)
    SELECT
        p.uid,
        0 AS Рівень,
        ARRAY[p.uid] AS Шлях_UID,
        ARRAY[COALESCE(p.{ПланРахунків_Const.Код}, '')] AS Шлях_Сортування
    FROM {ПланРахунків_Const.TABLE} p
    LEFT JOIN {ПланРахунків_Const.TABLE} parent ON parent.uid = p.{ПланРахунків_Const.Родич}
    WHERE parent.uid IS NULL 
       OR p.{ПланРахунків_Const.Родич} = p.uid

    UNION ALL                                                                                                                                                                                                                                                                                                                               

    -- Дочірні папки та рахунки
    SELECT
        p.uid,
        d.Рівень + 1 AS Рівень,
        d.Шлях_UID || p.uid AS Шлях_UID,
        d.Шлях_Сортування || COALESCE(p.{ПланРахунків_Const.Код}, '') AS Шлях_Сортування
    FROM {ПланРахунків_Const.TABLE} p
    JOIN ДеревоРахунків d ON d.uid = p.{ПланРахунків_Const.Родич}
    WHERE NOT (p.uid = ANY(d.Шлях_UID)) -- захист від зациклення
),

-- 2. Групуємо залишки по базових рахунках
ЗгрупованіЗалишки AS (
    SELECT
        {Залишки.Період} AS Період,
        {Залишки.Організація} AS Організація,
        {Залишки.Рахунок} AS Рахунок,
        {Залишки.Валюта} AS Валюта,
        SUM({Залишки.Дебет}) AS Дебет,
        SUM({Залишки.Кредит}) AS Кредит
    FROM {Залишки.TABLE}
    GROUP BY
        {Залишки.Період},
        {Залишки.Організація},
        {Залишки.Рахунок},
        {Залишки.Валюта}
),

-- 3. Розкидаємо суму кожного рахунку на нього самого і на всі його папки
ІєрархіяЗалишків AS (
    SELECT
        z.Період,
        z.Організація,
        u.Рахунок_UID AS Рахунок,
        z.Валюта,
        z.Дебет,
        z.Кредит
    FROM ЗгрупованіЗалишки z
    LEFT JOIN ДеревоРахунків d ON d.uid = z.Рахунок
    CROSS JOIN LATERAL UNNEST(COALESCE(d.Шлях_UID, ARRAY[z.Рахунок])) AS u(Рахунок_UID)
),

-- 4. Підсумовуємо суми по папках і рахунках
Підсумки AS (
    SELECT
        Період,
        Організація,
        Рахунок,
        Валюта,
        SUM(Дебет) AS Дебет,
        SUM(Кредит) AS Кредит
    FROM ІєрархіяЗалишків
    GROUP BY
        Період,
        Організація,
        Рахунок,
        Валюта
)

-- 5. Фінальний вивід у вигляді дерева
SELECT
    Підсумки.Період AS Період,

    Підсумки.Організація AS Організація,
    Довідник_Організації.{Організації_Const.Назва} AS Організація_Назва,

    Підсумки.Рахунок AS Рахунок,
    Довідник_ПланРахунків.{ПланРахунків_Const.Код} AS Рахунок_Код,
    Довідник_ПланРахунків.{ПланРахунків_Const.Назва} AS Рахунок_Назва,
    REPEAT('   ', COALESCE(Дерево.Рівень, 0)) || COALESCE(Довідник_ПланРахунків.{ПланРахунків_Const.Код}, '') AS Рахунок_Дерево,
    COALESCE(Дерево.Рівень, 0) AS Рівень,
    Довідник_ПланРахунків.{ПланРахунків_Const.Родич} AS Рахунок_Родич,
    Довідник_ПланРахунків.{ПланРахунків_Const.ЦеГрупа} AS Рахунок_ЦеГрупа,

    Підсумки.Валюта AS Валюта,
    Довідник_Валюти.{Валюти_Const.Назва} AS Валюта_Назва,

    Підсумки.Дебет AS Дебет,
    Підсумки.Кредит AS Кредит
FROM
    Підсумки

    LEFT JOIN ДеревоРахунків AS Дерево ON 
        Дерево.uid = Підсумки.Рахунок

    LEFT JOIN {Організації_Const.TABLE} AS Довідник_Організації ON 
        Довідник_Організації.uid = Підсумки.Організація

    LEFT JOIN {ПланРахунків_Const.TABLE} AS Довідник_ПланРахунків ON 
        Довідник_ПланРахунків.uid = Підсумки.Рахунок

    LEFT JOIN {Валюти_Const.TABLE} AS Довідник_Валюти ON 
        Довідник_Валюти.uid = Підсумки.Валюта

ORDER BY 
    Підсумки.Період,
    Довідник_Організації.{Організації_Const.Назва},
    Довідник_Валюти.{Валюти_Const.Назва},
    Дерево.Шлях_Сортування
";

        SelectRequest_Record res = await Config.Kernel.DataBase.SelectRequest(query);
        var data = res.ListRow.Select(item =>
        {
            ItemRow row = ItemRow.New();
            row.Період = (DateOnly)item["Період"];
            row.Організація = new(item["Організація"], item["Організація_Назва"]);
            row.Рахунок = new(item["Рахунок"], item["Рахунок_Дерево"]);
            row.Валюта = new(item["Валюта"], item["Валюта_Назва"]);
            row.Дебет = (decimal)item["Дебет"];
            row.Кредит = (decimal)item["Кредит"];
            return row;
        });

        static TwoLabelReportCell Cell()
        {
            var w = TwoLabelReportCell.New();
            w.Cell1.Halign = w.Cell2.Halign = Align.End;

            return w;
        }

        Columns<ItemRow>[] columns = [
            new()
            {
                Title = "Рахунок",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async x => await ПланРахунків_Функції.OpenPageElement(false, x.UniqueID);
                    return w;
                },
                Value = x => [x.Рахунок]
            },
            new()
            {
                Title = "Сальдо на початок періоду\nДебет / Кредит",
                Cell = Cell,
                Value = x => [1, 1]
            },
            new()
            {
                Title = "Обороти за період\nДебет / Кредит",
                Cell = Cell,
                Value = x => [1, 1]
            },
            new()
            {
                Title = "Сальдо на кінець періоду\nДебет / Кредит",
                Cell = Cell,
                Value = x => [1, 1]
            },
            new()
            {
                Title = "Період",
                Cell = LabelReportCell.New,
                Value = x => [x.Період]
            },
            new()
            {
                Title = "Організація",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async x => await Організації_Функції.OpenPageElement(false, x.UniqueID);
                    return w;
                },
                Value = x => [x.Організація]
            },
            new()
            {
                Title = "Валюта",
                Cell = () => {
                    var w = PointerReportCell.New();
                    w.OnActivate = async x => await Валюти_Функції.OpenPageElement(false, x.UniqueID);
                    return w;
                },
                Value = x => [x.Валюта]
            },
            new()
            {
                Title = "Дебет",
                Cell = LabelReportCell.New,
                Value = x => [x.Дебет]
            },
            new()
            {
                Title = "Кредит",
                Cell = LabelReportCell.New,
                Value = x => [x.Кредит]
            },
        ];

        ReportPage report = ReportPage.New();
        report.Create(columns, data);

        NotebookFuncReport.CreatePage("Звіт Залишки", report);
    }
}