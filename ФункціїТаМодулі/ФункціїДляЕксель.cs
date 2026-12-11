
/*
    
*/

using Gtk;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace StorageAndTrade;

static class ФункціїДляЕксель
{
    public static IWorkbook GetFromResource(string name)
    {
        GLib.Bytes bytes = AssemblyResource.Load(name);
        using MemoryStream ms = new(bytes.GetRegionSpan<byte>(0, bytes.GetSize()).ToArray());
        IWorkbook workbook = new XSSFWorkbook(ms);

        return workbook;
    }

    #region T

    public static void SetCellValue(IRow row, int colIndex, string? value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value ?? string.Empty);
    }

    public static void SetCellValue(IRow row, int colIndex, decimal value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue((double)value);
    }

    public static void SetCellValue(IRow row, int colIndex, DateTime value)
    {
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
    }

    #endregion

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