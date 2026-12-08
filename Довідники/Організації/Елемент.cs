
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Організації_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Організації_Елемент>("Orhanizatsii_Element")]
public partial class Організації_Елемент : A_Організації_Елемент
{
    partial void Initialize() { }

    public static Організації_Елемент New()
    {
        Організації_Елемент element = NewWithProperties([]);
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
        CreateField(vBox, "Назва повна:", НазваПовна);

        // НазваСкорочена
        CreateField(vBox, "Назва скорочена:", НазваСкорочена);

        // ДатаРеєстрації
        CreateField(vBox, "Дата реєстрації:", ДатаРеєстрації);

        // КраїнаРеєстрації
        CreateField(vBox, "Країна реєстрації:", КраїнаРеєстрації);

        // СвідоцтвоСеріяНомер
        CreateField(vBox, "Свідоцтво серія номер:", СвідоцтвоСеріяНомер);

        // СвідоцтвоДатаВидачі
        CreateField(vBox, "Свідоцтво дата видачі:", СвідоцтвоДатаВидачі);

        // Холдинг
        CreateField(vBox, null, Холдинг);
    }

    void CreateEnd(Box vBox)
    {
        CreateTablePart(vBox, "Контакти", Контакти);
    }

    #endregion
}