using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Контрагенти_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Контрагенти_Елемент>("Kontrahenty_Element")]
public partial class Контрагенти_Елемент : A_Контрагенти_Елемент
{
    partial void Initialize() { }

    public static Контрагенти_Елемент New()
    {
        Контрагенти_Елемент element = NewWithProperties([]);
        element.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return element;
    }

    #region Interface

    FunctionForInterfaces.DirectoryElement Interface = FunctionForInterfaces.ForDirectory();

    protected override void BuildInterface()
    {
        Append(Interface.MainBox);
        CreateStart(Interface.TopStartBox);
        CreateEnd(Interface.TopEndBox);
    }

    void CreateStart(Box vBox)
    {
        // Код
        CreateField(vBox, "Код:", Код);

        // Назва
        CreateField(vBox, "Назва:", Назва);

        // НазваПовна
        CreateField(vBox, "Повна назва:", НазваПовна);

        // Папка
        CreateField(vBox, null, Папка);

        // РеєстраційнийНомер
        CreateField(vBox, "Реєстраційний номер:", РеєстраційнийНомер);

        {
            // Постачальник
            Box hBox = CreateField(vBox, null, Постачальник);

            // Покупець
            CreateField(hBox, null, Покупець);
        }

        // Опис
        CreateFieldView(vBox, "Опис:", Опис, 500, 200);

        // Категорія
        CreateField(vBox, null, Категорія);
    }

    void CreateEnd(Box vBox)
    {
        // Таблична частина "Контакти"
        CreateTablePart(vBox, "Контакти", Контакти);

        // Таблична частина "Файли"
        CreateTablePart(vBox, "Файли", Файли);
    }

    #endregion
}