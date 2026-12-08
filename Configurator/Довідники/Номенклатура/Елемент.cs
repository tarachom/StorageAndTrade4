
/*
        Номенклатура_Елемент.cs
        Елемент

        
//Приклад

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
    partial void Initialize() { }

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
                        
            // Опис
            CreateFieldView(vBox, "Опис:", Опис, 500, 200);
                        
            // Артикул
            CreateField(vBox, "Артикул:", Артикул);
                        
            // ТипНоменклатури
            CreateField(vBox, "Тип:", ТипНоменклатури);
                
            // Виробник
            CreateField(vBox, null, Виробник);
                
            // ВидНоменклатури
            CreateField(vBox, null, ВидНоменклатури);
                
            // ОдиницяВиміру
            CreateField(vBox, null, ОдиницяВиміру);
                
            // Папка
            CreateField(vBox, null, Папка);
                
            // ОсновнаКартинкаФайл
            CreateField(vBox, null, ОсновнаКартинкаФайл);
                
            // Категорія
            CreateField(vBox, null, Категорія);
                
            // БазоваОдиницяВиміру
            CreateField(vBox, null, БазоваОдиницяВиміру);
                
            // ОдиницяДляЗвітів
            CreateField(vBox, null, ОдиницяДляЗвітів);
                
    }

    
    void CreateEnd(Box vBox)
    {
        
            // Таблична частина "Файли"
            CreateTablePart(vBox, "Файли", Файли);
        
    }
    
    
    #endregion
    
}
        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Номенклатура_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_Nomenklatura_Element")]
public abstract partial class A_Номенклатура_Елемент : DirectoryFormElement
{
    public Номенклатура_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry НазваПовна = Entry.New();
                    protected TextView Опис = TextView.New();
                    protected Entry Артикул = Entry.New();
                    protected DropDownControl ТипНоменклатури = DropDownControl.New();
            protected Виробники_PointerControl Виробник = Виробники_PointerControl.New();
            protected ВидиНоменклатури_PointerControl ВидНоменклатури = ВидиНоменклатури_PointerControl.New();
            protected ПакуванняОдиниціВиміру_PointerControl ОдиницяВиміру = ПакуванняОдиниціВиміру_PointerControl.New();
            protected Номенклатура_Папки_PointerControl Папка = Номенклатура_Папки_PointerControl.New();
            protected Файли_PointerControl ОсновнаКартинкаФайл = Файли_PointerControl.New();
            protected Категорії_PointerControl Категорія = Категорії_PointerControl.New();
            protected КласифікаторОдиницьВиміру_PointerControl БазоваОдиницяВиміру = КласифікаторОдиницьВиміру_PointerControl.New();
            protected ПакуванняОдиниціВиміру_PointerControl ОдиницяДляЗвітів = ПакуванняОдиниціВиміру_PointerControl.New();
            
    #endregion

    #region TabularParts
    
        // Таблична частина "Файли"
        protected Номенклатура_ТабличнаЧастина_Файли Файли = Номенклатура_ТабличнаЧастина_Файли.New();
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 100;
                        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // НазваПовна:
            НазваПовна.WidthRequest = 500;
                        
            // Опис:
            Опис.WrapMode = WrapMode.Word;
                        
            // Артикул:
            Артикул.WidthRequest = 500;
                        
            // ТипНоменклатури:
            ТипНоменклатури.Fill(ПсевдонімиПерелічення.ТипиНоменклатури_Dict());
                
            // Виробник:
            Виробник.Caption = "Виробник";
                    Виробник.WidthPresentation = 300;
                
            // ВидНоменклатури:
            ВидНоменклатури.Caption = "Вид";
                    ВидНоменклатури.WidthPresentation = 250;
                
            // ОдиницяВиміру:
            ОдиницяВиміру.Caption = "Одиниця виміру";
                    ОдиницяВиміру.WidthPresentation = 300;
                
            // Папка:
            Папка.Caption = "Папка";
                    Папка.WidthPresentation = 300;
                
            // ОсновнаКартинкаФайл:
            ОсновнаКартинкаФайл.Caption = "Основна картинка";
                    ОсновнаКартинкаФайл.WidthPresentation = 300;
                
            // Категорія:
            Категорія.Caption = "Категорія";
                    Категорія.WidthPresentation = 400;
                
            // БазоваОдиницяВиміру:
            БазоваОдиницяВиміру.Caption = "Базова од.";
                    БазоваОдиницяВиміру.WidthPresentation = 300;
                
            // ОдиницяДляЗвітів:
            ОдиницяДляЗвітів.Caption = "Од. для звітів";
                    ОдиницяДляЗвітів.WidthPresentation = 300;
                
            // Таблична частина "Файли"
            Файли.ЕлементВласник = Елемент;
            Файли.WidthRequest = 500;
            Файли.HeightRequest = 300;
            Файли.Vexpand = false;
        
    }
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        НазваПовна.SetText(Елемент.НазваПовна);
                        Опис.Buffer?.Text = Елемент.Опис;
                        Артикул.SetText(Елемент.Артикул);
                        ТипНоменклатури.Value = Елемент.ТипНоменклатури.ToString();
                Виробник.Pointer = Елемент.Виробник;
                ВидНоменклатури.Pointer = Елемент.ВидНоменклатури;
                ОдиницяВиміру.Pointer = Елемент.ОдиницяВиміру;
                Папка.Pointer = Елемент.Папка;
                ОсновнаКартинкаФайл.Pointer = Елемент.ОсновнаКартинкаФайл;
                Категорія.Pointer = Елемент.Категорія;
                БазоваОдиницяВиміру.Pointer = Елемент.БазоваОдиницяВиміру;
                ОдиницяДляЗвітів.Pointer = Елемент.ОдиницяДляЗвітів;
                
            await Файли.LoadRecords(); // Таблична частина "Файли"
        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.НазваПовна = НазваПовна.GetText();
                        Елемент.Опис = Опис.Buffer?.Text ?? "";
                        Елемент.Артикул = Артикул.GetText();
                        Елемент.ТипНоменклатури = ПсевдонімиПерелічення.ТипиНоменклатури_FindByName(ТипНоменклатури.Value);
                Елемент.Виробник = Виробник.Pointer;
                Елемент.ВидНоменклатури = ВидНоменклатури.Pointer;
                Елемент.ОдиницяВиміру = ОдиницяВиміру.Pointer;
                Елемент.Папка = Папка.Pointer;
                Елемент.ОсновнаКартинкаФайл = ОсновнаКартинкаФайл.Pointer;
                Елемент.Категорія = Категорія.Pointer;
                Елемент.БазоваОдиницяВиміру = БазоваОдиницяВиміру.Pointer;
                Елемент.ОдиницяДляЗвітів = ОдиницяДляЗвітів.Pointer;
                
    }

    #endregion

    protected override async Task<bool> Save()
    {
        bool isSaved = false;
        try
        {
            if (await Елемент.Save())
            {
                await Файли.SaveRecords(); // Таблична частина "Файли"
                
                isSaved = true;
            }
        }
        catch (Exception ex)
        {
            ФункціїДляПовідомлень.ДодатиПовідомлення(Елемент.GetBasis(), Caption, ex);
        }
        return isSaved;
    }

    protected override async Task InJournal(UniqueID uniqueID)
    {
        await Функції.OpenPageList(uniqueID);
    }
}
    