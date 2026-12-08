
/*
        ЗбереженіЗвіти_Елемент.cs
        Елемент

        
//Приклад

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
    partial void Initialize() { }

    public static ЗбереженіЗвіти_Елемент New()
    {
        ЗбереженіЗвіти_Елемент element = NewWithProperties([]);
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
        
            // Назва
            CreateField(vBox, "Назва:", Назва);
                        
            // Опис
            CreateFieldView(vBox, "Опис:", Опис, 1400, 100);
                        
    }

    
    void CreateEnd(Box vBox)
    {
        
            // Таблична частина "ЗвітСторінка"
            CreateTablePart(vBox, "Звіт", ЗвітСторінка);
        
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
using Функції = StorageAndTrade.ЗбереженіЗвіти_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_ZberezheniZvity_Element")]
public abstract partial class A_ЗбереженіЗвіти_Елемент : DirectoryFormElement
{
    public ЗбереженіЗвіти_Object Елемент { get; init; } = new();
    
    public Користувачі_Pointer ВласникДляНового = new();
    
    #region Fields
    protected Entry Назва = Entry.New();
                    protected TextView Опис = TextView.New();
                    
    #endregion

    #region TabularParts
    
        // Таблична частина "ЗвітСторінка"
        protected ЗбереженіЗвіти_ТабличнаЧастина_ЗвітСторінка ЗвітСторінка = ЗбереженіЗвіти_ТабличнаЧастина_ЗвітСторінка.New();
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Назва:
            Назва.WidthRequest = 200;
                        
            // Опис:
            Опис.WrapMode = WrapMode.Word;
                        
            // Таблична частина "ЗвітСторінка"
            ЗвітСторінка.ЕлементВласник = Елемент;
            ЗвітСторінка.WidthRequest = 500;
            ЗвітСторінка.HeightRequest = 300;
            ЗвітСторінка.Vexpand = false;
        
    }
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
        if (IsNew) 
            Елемент.Користувач = ВласникДляНового;
        Назва.SetText(Елемент.Назва);
                        Опис.Buffer?.Text = Елемент.Опис;
                        
            await ЗвітСторінка.LoadRecords(); // Таблична частина "ЗвітСторінка"
        
    }

    protected override void GetValue()
    {
        Елемент.Назва = Назва.GetText();
                        Елемент.Опис = Опис.Buffer?.Text ?? "";
                        
    }

    #endregion

    protected override async Task<bool> Save()
    {
        bool isSaved = false;
        try
        {
            if (await Елемент.Save())
            {
                await ЗвітСторінка.SaveRecords(); // Таблична частина "ЗвітСторінка"
                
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
    