using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ПланРахунків_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ПланРахунків_Елемент>("PlanRakhunkiv_Element")]
public partial class ПланРахунків_Елемент : A_ПланРахунків_Елемент
{
    Label ЦеГрупа_Назва = Label.New("");
    new Switch ЦеГрупа = Switch.New(); //Переписується вже існючий реквізит новим - CheckButton ЦеГрупа = CheckButton.NewWithLabel("ЦеГрупа");

    partial void Initialize()
    {
        // ЦеГрупа
        CreateField(CreateField(HBoxTop, null, ЦеГрупа_Назва), null, ЦеГрупа, Align.Start, true);

        //Вибирати тільки папки
        Родич.AllowedContentSelection = ConfigurationDirectories.HierarchicalContentType.Folders;

        // ЦеГрупа
        ЦеГрупа.Sensitive = false;
        ЦеГрупа.OnStateSet += (_, _) =>
        {
            ВстановитиДоступністьПолів();
            return false;
        };
    }

    public static ПланРахунків_Елемент New()
    {
        ПланРахунків_Елемент element = NewWithProperties([]);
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

        {
            // Код
            Box hBox = CreateField(vBox, "Код:", Код);

            // Клас
            CreateField(hBox, "Клас:", Клас);
        }

        // Назва
        CreateField(vBox, "Назва:", Назва);

        // Родич
        CreateField(vBox, null, Родич);
    }

    void CreateEnd(Box vBox)
    {
        CreateCaptionLink(vBox, "Реквізити для елементів");

        {
            // Сумовий
            Box hBox = CreateField(vBox, null, Сумовий);

            // Кількісний
            CreateField(hBox, null, Кількісний);

            // Валютний
            CreateField(hBox, null, Валютний);

            // Забалансовий
            CreateField(hBox, null, Забалансовий);
        }

        // Субконто1
        CreateField(vBox, "Субконто 1:", Субконто1);

        // Субконто2
        CreateField(vBox, "Субконто 2:", Субконто2);

        // Субконто3
        CreateField(vBox, "Субконто 3:", Субконто3);
    }

    #endregion

    void ВстановитиДоступністьПолів()
    {
        bool visible = ЦеГрупа.Active;
        ЦеГрупа_Назва.SetText("Це " + (visible ? "група" : "елемент"));

        Сумовий.Sensitive = !visible;
        Кількісний.Sensitive = !visible;
        Валютний.Sensitive = !visible;
        Забалансовий.Sensitive = !visible;
        Субконто1.Sensitive = !visible;
        Субконто2.Sensitive = !visible;
        Субконто3.Sensitive = !visible;
    }

    public override async Task AssignValueEnd()
    {
        ЦеГрупа.Sensitive = IsNew;
        ЦеГрупа.Active = Елемент.ЦеГрупа;
        ВстановитиДоступністьПолів();
    }

    public override async void GetValueEnd()
    {
        Елемент.ЦеГрупа = ЦеГрупа.Active;
    }
}