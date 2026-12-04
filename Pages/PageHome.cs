/*

Стартова сторінка

*/

using Gtk;
using InterfaceGtk4;

using GeneratedCode;
using GeneratedCode.Документи;
using GeneratedCode.Довідники;
using AccountingSoftware;
using GeneratedCode.Перелічення;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace StorageAndTrade;

/// <summary>
/// Стартова сторінка
/// </summary>
[GObject.Subclass<Form>]
partial class PageHome : Form
{
    partial void Initialize()
    {
        {
            ActiveUsersView view = ActiveUsersView.New(Config.Kernel, 800, 300);

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(view);
            Append(hBox);
        }

        {
            LockObjectsView view = LockObjectsView.New(800, 300);

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(view);
            Append(hBox);
        }

        /*
        {
            var floatingPanel = Box.New(Orientation.Vertical, 8);
            floatingPanel.MarginTop = 8;
            floatingPanel.MarginBottom = 8;
            floatingPanel.MarginStart = 8;
            floatingPanel.MarginEnd = 8;
            floatingPanel.Append(Label.New("Плаваючий блок"));
            floatingPanel.Append(Button.NewWithLabel("Кнопка 1"));
            floatingPanel.Append(Номенклатура_PointerControl.New());

            var popover = Popover.New();
            popover.HasArrow = false;               // без стрілки, виглядає як панель/DropDown
            //popover.Position = PositionType.Bottom; // завжди відкривається під кнопкою
            popover.Autohide = false;            // розкоментуйте, якщо НЕ треба закривати при кліку повз
            popover.Child = floatingPanel;

            var btnClose = Button.NewWithLabel("Закрити");
            btnClose.OnClicked += (_, _) => popover.Popdown();
            floatingPanel.Append(btnClose);

            var menuButton = MenuButton.New();
            menuButton.Label = "Панель";
            menuButton.Popover = popover;

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(menuButton);
            Append(hBox);
        }
        */
    }

    /// <summary>
    /// Новий об'єкт
    /// </summary>
    /// <returns>PageHome</returns>
    public static PageHome New()
    {
        PageHome page = NewWithProperties([]);
        page.NotebookFunc = Program.BasicForm?.NotebookFunc;

        return page;
    }

    public async Task SetValue()
    {
        //E();
        //F();
    }

    void E()
    {
        IWorkbook workbook = new XSSFWorkbook(Path.Combine(AppContext.BaseDirectory, "1.xlsx"));
        ISheet sheet = workbook.GetSheetAt(0);

        // 2. Індекс шаблонного рядка табличної частини (5-й рядок в Excel = індекс 4)
        int templateRowIndex = 3;

        if (sheet.LastRowNum > templateRowIndex)
        {
            sheet.ShiftRows(
                startRow: templateRowIndex + 1,
                endRow: sheet.LastRowNum,
                n: 5 - 1,
                copyRowHeight: true,
                resetOriginalRowHeight: false
            );
        }

        // 3. Дублюємо порожній відформатований рядок потрібну кількість разів
        for (int i = 1; i < 5; i++)
        {
            sheet.CopyRow(templateRowIndex, templateRowIndex + i);
        }

        // 4. Заповнюємо рядки даними
        for (int i = 0; i < 5; i++)
        {
            IRow row = sheet.GetRow(templateRowIndex + i);

            SetCellValue(row, 0, i + 1);
            SetCellValue(row, 1, "dfsdfsd");
            SetCellValue(row, 2, "od");
            SetCellValue(row, 3, i + 1);
            SetCellValue(row, 4, i + 1);
        }

        // Якщо в шаблоні (наприклад, у підвалі) є формули типу =SUM(D5:D5),
        // вмикаємо примусовий перерахунок формул при відкритті в Excel
        sheet.ForceFormulaRecalculation = true;

        // 5. Зберігаємо готовий файл на диск
        using var fileStream = new FileStream(Path.Combine(AppContext.BaseDirectory, "2.xlsx"), FileMode.Create, FileAccess.Write);
        workbook.Write(fileStream);
    }

    // Допоміжні методи для зручного запису значень без втрати стилів клітинки
    private static void SetCellValue(IRow row, int colIndex, string value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value ?? string.Empty);
    }

    private static void SetCellValue(IRow row, int colIndex, double value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
    }

    private static void SetCellValue(IRow row, int colIndex, DateTime value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
    }
}