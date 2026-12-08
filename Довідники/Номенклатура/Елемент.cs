
using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Номенклатура_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Номенклатура_Елемент>("Nomenklatura_Element")]
public partial class Номенклатура_Елемент : A_Номенклатура_Елемент
{
    #region Списки

    //Відображення одиниць виміру
    ПакуванняОдиниціВиміру_ШвидкийВибір ОдиниціВиміруСписок = ПакуванняОдиниціВиміру_ШвидкийВибір.New();

    #endregion

    partial void Initialize()
    {
        // ОдиниціяВиміруСписок
        ОдиниціВиміруСписок.WidthRequest = 500;
        ОдиниціВиміруСписок.HeightRequest = 300;
        ОдиниціВиміруСписок.Vexpand = false;
        ОдиниціВиміруСписок.ПриховатиЕлементиФорми();

        //Після збереження елементу
        Елемент.OnSaved += async (_, _) =>
        {
            //Перевантаження списку одиниць виміру
            await ОдиниціВиміруСписок.LoadRecords();

            //В тригерах встановлюються ці значення, оновлюю їх також на формі
            БазоваОдиницяВиміру.Pointer = Елемент.БазоваОдиницяВиміру;
            ОдиницяВиміру.Pointer = Елемент.ОдиницяВиміру;
            ОдиницяДляЗвітів.Pointer = Елемент.ОдиницяДляЗвітів;
        };
    }

    public static Номенклатура_Елемент New()
    {
        Номенклатура_Елемент element = NewWithProperties([]);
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

        // Папка
        CreateField(vBox, null, Папка);

        // Артикул
        CreateField(vBox, "Артикул:", Артикул);

        {
            // ТипНоменклатури
            Box hBox = CreateField(vBox, "Тип:", ТипНоменклатури);

            // ВидНоменклатури
            CreateField(hBox, null, ВидНоменклатури);
        }

        // БазоваОдиницяВиміру
        CreateField(vBox, null, БазоваОдиницяВиміру);

        // ОдиницяВиміру
        CreateField(vBox, null, ОдиницяВиміру);

        // ОдиницяДляЗвітів
        CreateField(vBox, null, ОдиницяДляЗвітів);

        // Виробник
        CreateField(vBox, null, Виробник);

        // Опис
        CreateFieldView(vBox, "Опис:", Опис, 500, 200);

        //ОсновнаКартинкаФайл
        CreateField(vBox, null, ОсновнаКартинкаФайл);

        CreateCaptionLink(vBox, "Для бухгалтерії");

        // Категорія
        CreateField(vBox, null, Категорія);
    }

    void CreateEnd(Box vBox)
    {
        //Одиниці виміру
        CreateTablePart(vBox, "Одиниці виміру", ОдиниціВиміруСписок);

        //Файли
        CreateTablePart(vBox, "Файли", Файли);
    }

    #endregion

    public override async Task AssignValueEnd()
    {
        ОдиницяВиміру.Власник = Елемент.GetDirectoryPointer();
        ОдиницяДляЗвітів.Власник = Елемент.GetDirectoryPointer();
        ОдиниціВиміруСписок.Власник.Pointer = Елемент.GetDirectoryPointer();

        //Завантаження списку
        await ОдиниціВиміруСписок.SetValue();
    }
}
