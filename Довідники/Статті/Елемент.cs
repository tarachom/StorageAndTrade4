
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Статті_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Статті_Елемент>("Statti_Element")]
public partial class Статті_Елемент : A_Статті_Елемент
{
    Label ЦеПапка_Назва = Label.New("");
    new Switch ЦеПапка = Switch.New(); //Переписується вже існючий реквізит новим - CheckButton ЦеПапка = CheckButton.NewWithLabel("Це папка");

    partial void Initialize()
    {
        // ЦеПапка
        CreateField(CreateField(HBoxTop, null, ЦеПапка_Назва), null, ЦеПапка, Align.Start, true);

        //Вибирати тільки папки
        Родич.AllowedContentSelection = ConfigurationDirectories.HierarchicalContentType.Folders;

        // ЦеГрупа
        ЦеПапка.Sensitive = false;
        ЦеПапка.OnStateSet += (_, _) =>
        {
            ВстановитиДоступністьПолів();
            return false;
        };
    }

    public static Статті_Елемент New()
    {
        Статті_Елемент element = NewWithProperties([]);
        element.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return element;
    }

    #region Interface

    FunctionForInterfaces.DirectoryElementTwoBoxes Interface = FunctionForInterfaces.ForDirectoryTwoBoxes();

    protected override void BuildInterface()
    {
        Append(Interface.MainBox);
        CreateStart(Interface.TopStartBox);
        CreateEnd(Interface.TopEndBox);
    }

    void CreateStart(Box vBox)
    {
        CreateCaptionLink(vBox, "Спільні реквізити для груп та елементів");

        // Код
        CreateField(vBox, "Код:", Код);

        // Назва
        CreateField(vBox, "Назва:", Назва);

        // Родич
        CreateField(vBox, null, Родич);
    }

    void CreateEnd(Box vBox)
    {
        CreateCaptionLink(vBox, "Реквізити для елементів");

        // КодЗПодатковоїДекларації
        CreateField(vBox, "Код з податкової декларації:", КодЗПодатковоїДекларації);
    }

    #endregion

    void ВстановитиДоступністьПолів()
    {
        bool visible = ЦеПапка.Active;
        ЦеПапка_Назва.SetText("Це " + (visible ? "група" : "елемент"));

        КодЗПодатковоїДекларації.Sensitive = !visible;
    }

    public override async Task AssignValueEnd()
    {
        ЦеПапка.Sensitive = IsNew;
        ЦеПапка.Active = Елемент.ЦеПапка;
        ВстановитиДоступністьПолів();
    }

    public override async void GetValueEnd()
    {
        Елемент.ЦеПапка = ЦеПапка.Active;
    }
}
