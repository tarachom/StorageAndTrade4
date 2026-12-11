
/*
    
*/

using Gtk;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Diagnostics;

using AccountingSoftware;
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
        if (!Directory.Exists(tmpDir)) Directory.CreateDirectory(tmpDir);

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
                case null: cell.SetCellValue(string.Empty); break;
                case string s: cell.SetCellValue(s); break;
                case decimal dec: cell.SetCellValue((double)dec); break;
                case int n: cell.SetCellValue(n); break;
                case long l: cell.SetCellValue(l); break;
                case double d: cell.SetCellValue(d); break;
                case float f: cell.SetCellValue(f); break;
                case DateTime dt: cell.SetCellValue(dt); break;
                case bool b: cell.SetCellValue(b); break;
                case Pointer p: cell.SetCellValue(p.Name); break;
                default: cell.SetCellValue(values[i]?.ToString() ?? string.Empty); break;
            }
        }
    }

    public static void SetValues(this IRow row, params ReadOnlySpan<object?> values) => SetValues(row, 0, values);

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