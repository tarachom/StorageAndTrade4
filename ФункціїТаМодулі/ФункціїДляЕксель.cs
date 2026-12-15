
/*
    
*/

using Gtk;
using AccountingSoftware;
using InterfaceGtk4.Report;

using System.Diagnostics;

using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.Util;

namespace StorageAndTrade;

static class ФункціїДляЕксель
{
    /// <summary>
    /// Зчитує з ресурсів IWorkbook
    /// </summary>
    /// <param name="name">Назва файлу в ресурсах</param>
    /// <returns>IWorkbook</returns>
    public static IWorkbook GetFromResource(string name)
    {
        GLib.Bytes bytes = AssemblyResource.Load(name);
        using MemoryStream ms = new(bytes.GetRegionSpan<byte>(0, bytes.GetSize()).ToArray());
        IWorkbook workbook = new XSSFWorkbook(ms);

        return workbook;
    }

    /// <summary>
    /// Збереження в типчасовий каталог tmp і відкриття файлу Екселем
    /// </summary>
    /// <param name="workbook">IWorkbook</param>
    /// <param name="fileName">Назва файлу</param>
    public static void SaveTmpAndOpen(this IWorkbook workbook, string fileName)
    {
        string tmpDir = Path.Combine(AppContext.BaseDirectory, "tmp");
        if (!Directory.Exists(tmpDir))
            Directory.CreateDirectory(tmpDir);
        else
        {
            DirectoryInfo dir = new(tmpDir);
            DateTime old = DateTime.Now.AddDays(-7);

            // Очистка старих файлів
            foreach (FileInfo file in dir.EnumerateFiles("*.xlsx"))
                try
                {
                    if (file.LastWriteTime < old)
                        file.Delete();
                }
                catch { }
        }

        string filePath = Path.Combine(tmpDir, fileName);

        // Окремий блок using, щоб файл гарантовано закрився перед відкриттям
        using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            workbook.Write(fileStream);

        // Відкрити файл у програмі
        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
    }

    /// <summary>
    /// Створює пусті рядки для табличної чатстини на основі першого шаблонного рядка.
    /// Також зсуває всі рядки які йдуть після табличної частини
    /// </summary>
    /// <param name="sheet">Лист</param>
    /// <param name="start">Позиція першого шаблонного рядка</param>
    /// <param name="count">Кількість рядків</param>
    public static void CreateEmptyTablePart(this ISheet sheet, int start, int count)
    {
        //Якщо є рядки після табличної частини їх потрібно зсунути вниз на кількість позицій в таб частині
        if (count > 1 && sheet.LastRowNum > start)
            sheet.ShiftRows(start + 1, sheet.LastRowNum, count - 1);

        //Дублюємо порожній рядок
        for (int i = 1; i < count; i++)
            sheet.CopyRow(start, start + i);
    }

    static XSSFCellStyle HeaderStyle(IWorkbook workbook)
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
        style.VerticalAlignment = VerticalAlignment.Center;

        return style;
    }

    static XSSFCellStyle BodyStyle(IWorkbook workbook)
    {
        XSSFFont font = (XSSFFont)workbook.CreateFont();
        font.FontHeightInPoints = 10;
        font.FontName = "Arial";

        XSSFCellStyle style = (XSSFCellStyle)workbook.CreateCellStyle();
        style.SetFont(font);

        //Стиль для форматування дати і часу
        {
            XSSFCellStyle styleDt = (XSSFCellStyle)workbook.CreateCellStyle();
            styleDt.DataFormat = workbook.CreateDataFormat().GetFormat("dd.MM.yyyy HH:mm:ss");
            styleDt.SetFont(font);
            CellDateTimeStyleDef = styleDt;
        }

        //Стиль для форматування тільки дати
        {
            XSSFCellStyle styleDt = (XSSFCellStyle)workbook.CreateCellStyle();
            styleDt.DataFormat = workbook.CreateDataFormat().GetFormat("dd.MM.yyyy");
            styleDt.SetFont(font);
            CellDateOnlyStyleDef = styleDt;
        }

        //Стиль для форматування часу
        {
            XSSFCellStyle styleTimeOnly = (XSSFCellStyle)workbook.CreateCellStyle();
            styleTimeOnly.DataFormat = workbook.CreateDataFormat().GetFormat("HH:mm:ss");
            styleTimeOnly.SetFont(font);

            CellTimeOnlyStyleDef = styleTimeOnly;
        }

        return style;
    }

    /*
    report.OnExcel = () =>
    {
        ФункціїДляЕксель.ExportAndOpen("Документи", [.. columns.Select(x => x.Title)],
            data.Select(x => new object?[] {
                x.Рух,
                x.Період
            }), "report_3.xlsx");

        return Task.CompletedTask;
    };
    */
    /// <summary>
    /// Вигрузка даних в Ексель
    /// </summary>
    /// <param name="caption">Назва звіту</param>
    /// <param name="columns">Колонки</param>
    /// <param name="data">Дані</param>
    /// <param name="fileName">Назва файлу</param>
    public static void ExportAndOpen(string caption, string[] columns, IEnumerable<object?[]> data, string? fileName = null)
    {
        IWorkbook workbook = new XSSFWorkbook();
        ISheet sheet = workbook.CreateSheet(caption);

        int index = 0;

        //Header
        {
            XSSFCellStyle style = HeaderStyle(workbook);

            IRow row = sheet.CreateRow(index);
            row.RowStyle = style;
            row.SetValues(0, new ReadOnlySpan<object?>(columns));

            sheet.CreateFreezePane(0, index + 1); //Закріпити заголовок
            sheet.AutoSizeRow(index);
        }

        index++;

        //Body
        {
            XSSFCellStyle style = BodyStyle(workbook);

            foreach (var values in data)
            {
                IRow row = sheet.CreateRow(index);
                row.RowStyle = style;
                row.SetValues(0, values.AsSpan());

                sheet.AutoSizeRow(index);
                index++;
            }
        }

        //Фільтр для колонок 
        if (index > 1 && columns.Length > 0)
            sheet.SetAutoFilter(new CellRangeAddress(0, index - 1, 0, columns.Length - 1));

        //Авторозмір для колонок
        for (int i = 0; i < columns.Length; i++)
            sheet.AutoSizeColumn(i);

        workbook.SaveTmpAndOpen(fileName ?? $"{Configuration.GetShortGuid()}.xlsx");
    }

    /// <summary>
    /// Вигрузка даних в Ексель
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="caption"></param>
    /// <param name="columns"></param>
    /// <param name="data"></param>
    /// <param name="fileName"></param>
    public static void ExportAndOpen<T>(string caption, Columns<T>[] columns, IEnumerable<T> data, string? fileName = null) where T : GObject.Object
    {
        IWorkbook workbook = new XSSFWorkbook();
        ISheet sheet = workbook.CreateSheet(caption);

        int index = 0;

        // Header
        {
            XSSFCellStyle style = HeaderStyle(workbook);

            IRow row = sheet.CreateRow(index);
            row.RowStyle = style;
            row.SetValues(0, new ReadOnlySpan<object?>([.. columns.Select(c => c.Title)]));

            sheet.CreateFreezePane(0, index + 1); // Закріпити заголовок
            sheet.AutoSizeRow(index);
        }

        index++;

        // Body
        {
            XSSFCellStyle style = BodyStyle(workbook);

            object?[] buffer = new object?[columns.Length]; //Буфер для значень цілого рядка
            foreach (var item in data)
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    var values = columns[i].Value.Invoke(item);
                    buffer[i] = values switch
                    {
                        null or [] => null,                                      //Значення відсутнє
                        [var single] => single,                                  //Одне значення
                        _ => string.Join("\n", values.Where(v => v is not null)) //Декілька значень
                    };
                }

                IRow row = sheet.CreateRow(index);
                row.RowStyle = style;
                row.SetValues(0, buffer.AsSpan());

                sheet.AutoSizeRow(index);
                index++;
            }
        }

        // Фільтр для колонок
        if (index > 1 && columns.Length > 0)
            sheet.SetAutoFilter(new CellRangeAddress(0, index - 1, 0, columns.Length - 1));

        // Авторозмір для колонок
        for (int i = 0; i < columns.Length; i++)
            sheet.AutoSizeColumn(i);

        workbook.SaveTmpAndOpen(fileName ?? $"{Configuration.GetShortGuid()}.xlsx");
    }

    public static XSSFCellStyle? CellDateTimeStyleDef { get; set; } = null;
    public static XSSFCellStyle? CellDateOnlyStyleDef { get; set; } = null;
    public static XSSFCellStyle? CellTimeOnlyStyleDef { get; set; } = null;

    /// <summary>
    /// Записує значення в рядок
    /// </summary>
    /// <param name="row">Рядок</param>
    /// <param name="start">З якого стовпчика починати заповнення</param>
    /// <param name="values">Значення</param>
    public static void SetValues(this IRow row, int start, params ReadOnlySpan<object?> values)
    {
        ArgumentNullException.ThrowIfNull(row);

        for (int i = 0; i < values.Length; i++)
        {
            ICell cell = row.GetCell(i + start) ?? row.CreateCell(i + start);
            switch (values[i])
            {
                case null: cell.SetBlank(); break;
                case string s: cell.SetCellValue(s); break;
                case decimal d: cell.SetCellValue((double)d); break;
                case int n: cell.SetCellValue(n); break;
                case long l: cell.SetCellValue(l); break;
                case double d: cell.SetCellValue(d); break;
                case float f: cell.SetCellValue(f); break;
                case DateTime d:
                    {
                        if (CellDateTimeStyleDef != null) cell.CellStyle = CellDateTimeStyleDef;
                        cell.SetCellValue(d);
                        break;
                    }
                case DateOnly d:
                    {
                        if (CellDateOnlyStyleDef != null) cell.CellStyle = CellDateOnlyStyleDef;
                        cell.SetCellValue(d);
                        break;
                    }
                case TimeSpan t:
                    {
                        if (CellTimeOnlyStyleDef != null) cell.CellStyle = CellTimeOnlyStyleDef;
                        cell.SetCellValue(t.TotalDays);
                        break;
                    }
                case bool b: cell.SetCellValue(b); break;
                case Pointer p: cell.SetCellValue(p.Name); break;
                case UuidAndText p: cell.SetCellValue(p.Name); break;
                default:
                    {
                        if (values[i] != null)
                            cell.SetCellValue(values[i]?.ToString());
                        else
                            cell.SetBlank();
                        break;
                    }
            }
        }
    }

    public static ICell GetCell(this ISheet sheet, string address)
    {
        ArgumentNullException.ThrowIfNull(sheet);

        var cellRef = new CellReference(address);
        IRow row = sheet.GetRow(cellRef.Row) ?? sheet.CreateRow(cellRef.Row);
        return row.GetCell(cellRef.Col) ?? row.CreateCell(cellRef.Col);
    }

    public static ICell SetCellValue(this IRow row, int colIndex, string? value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value ?? string.Empty);
        return cell;
    }

    public static ICell SetCellValue(this IRow row, int colIndex, decimal value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue((double)value);
        return cell;
    }

    public static ICell SetCellValue(this IRow row, int colIndex, DateTime value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
        return cell;
    }

    /// <summary>
    /// Обчислення максимального значення рядка в якому є значення без розриву і пропусків
    /// </summary>
    /// <param name="sheet">Лист</param>
    /// <param name="startDataRow">Початок даних</param>
    /// <param name="column">Номер колонки по якій відбувається аналіз</param>
    /// <returns>Кількість рядків в листі</returns>
    public static int ОбчислитиКількістьРядків(ISheet sheet, int startDataRow, int column)
    {
        const int maxCounter = 1_000_000; //Максимальна кількість можливих рядків
        int maxRow = startDataRow;

        while (maxRow < maxCounter)
        {
            IRow row = sheet.GetRow(maxRow);
            if (row is null) break;

            ICell cell = row.GetCell(column);
            if (cell is null || string.IsNullOrEmpty(cell.ToString())) break;

            maxRow++;
        }

        return maxRow;
    }


}