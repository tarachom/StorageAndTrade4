
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ПартіяТоварівКомпозит_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ПартіяТоварівКомпозит_Елемент>("PartiiaTovarivKompozyt_Element")]
public partial class ПартіяТоварівКомпозит_Елемент : A_ПартіяТоварівКомпозит_Елемент
{
    partial void Initialize() { }

    public static ПартіяТоварівКомпозит_Елемент New()
    {
        ПартіяТоварівКомпозит_Елемент element = NewWithProperties([]);
        element.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return element;
    }

    #region Interface

    FunctionForInterfaces.DirectoryElementSmall Interface = FunctionForInterfaces.ForDirectorySmall();

    protected override void BuildInterface()
    {
        Append(Interface.MainBox);
        CreateStart(Interface.TopStartBox);

    }

    void CreateStart(Box vBox)
    {
        // Назва
        CreateField(vBox, "Назва:", Назва);

        // Дата
        CreateField(vBox, "Дата:", Дата);

        // ТипДокументу
        CreateField(vBox, "Тип документу:", ТипДокументу);

        // ПоступленняТоварівТаПослуг
        CreateField(vBox, null, ПоступленняТоварівТаПослуг);

        // ВведенняЗалишків
        CreateField(vBox, null, ВведенняЗалишків);

        // ВиготовленняПродукції
        CreateField(vBox, null, ВиготовленняПродукції);
    }

    #endregion

    protected override async Task<bool> Save() => true; //Заборона зберігання
}