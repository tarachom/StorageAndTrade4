
/*
        Блокнот_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Блокнот_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("Bloknot_Element")]
public  partial class Блокнот_Елемент : DirectoryFormElement
{
    public Блокнот_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected DateTimeControl ДатаЗапису = DateTimeControl.New();
            protected TextView Опис = TextView.New();
                    protected Entry Лінк = Entry.New();
                    
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 100;
                        
            // Назва:
            Назва.WidthRequest = 1200;
                        
            // ДатаЗапису:
            
            // Опис:
            Опис.WrapMode = WrapMode.Word;
                        
            // Лінк:
            Лінк.WidthRequest = 1200;
                        
    }
    
    public static Блокнот_Елемент New()
    {
        Блокнот_Елемент element = NewWithProperties([]);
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
        
            // Код
            CreateField(vBox, "Код:", Код);
                        
            // Назва
            CreateField(vBox, "Назва:", Назва);
                        
            // ДатаЗапису
            CreateField(vBox, "Дата запису:", ДатаЗапису);
                        
            // Опис
            CreateFieldView(vBox, "Опис:", Опис, 1200, 500);
                        
            // Лінк
            CreateField(vBox, "Лінк:", Лінк);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        ДатаЗапису.Value = Елемент.ДатаЗапису;
                Опис.Buffer?.Text = Елемент.Опис;
                        Лінк.SetText(Елемент.Лінк);
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.ДатаЗапису = ДатаЗапису.Value;
                Елемент.Опис = Опис.Buffer?.Text ?? "";
                        Елемент.Лінк = Лінк.GetText();
                        
    }

    #endregion

    protected override async Task<bool> Save()
    {
        bool isSaved = false;
        try
        {
            if (await Елемент.Save())
            {
                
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
    