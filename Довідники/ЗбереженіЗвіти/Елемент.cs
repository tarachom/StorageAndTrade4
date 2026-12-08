
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ЗбереженіЗвіти_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ЗбереженіЗвіти_Елемент>("ZberezheniZvity_Element")]
public partial class ЗбереженіЗвіти_Елемент : A_ЗбереженіЗвіти_Елемент
{
    Label Інформація = Label.New(null);

    partial void Initialize()
    {
        // Інформація
        Інформація.UseMarkup = true;
        Інформація.UseUnderline = false;
        Інформація.Wrap = true;

        // Таблична частина "ЗвітСторінка"
        ЗвітСторінка.Vexpand = true;
    }

    public static ЗбереженіЗвіти_Елемент New()
    {
        ЗбереженіЗвіти_Елемент element = NewWithProperties([]);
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

        // Опис
        CreateFieldView(vBox, "Опис:", Опис, 1400, 60);

        // Інформація
        CreateField(vBox, null, Інформація);

        // Таблична частина "ЗвітСторінка" 
        CreateTablePart(vBox, null, ЗвітСторінка);

    }

    public override async Task AssignValueStart()
    {
        Інформація.SetText(Елемент.Інформація);
        Інформація.Visible = !string.IsNullOrEmpty(Елемент.Інформація);
    }

    #endregion

}
