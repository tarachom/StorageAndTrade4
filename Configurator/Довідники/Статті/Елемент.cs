
/*
        Статті_Елемент.cs
        Елемент

        
//Приклад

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
    partial void Initialize() { }

    public static Статті_Елемент New()
    {
        Статті_Елемент element = NewWithProperties([]);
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
                        
            // Родич
            CreateField(vBox, null, Родич);
                
            // ЦеПапка
            CreateField(vBox, null, ЦеПапка);
                
            // КодЗПодатковоїДекларації
            CreateField(vBox, "Код з податкової декларації:", КодЗПодатковоїДекларації);
                        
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
using Функції = StorageAndTrade.Статті_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_Statti_Element")]
public abstract partial class A_Статті_Елемент : DirectoryFormElement
{
    public Статті_Object Елемент { get; init; } = new();
    
    public Статті_Pointer РодичДляНового { get; set; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Статті_PointerControl Родич = Статті_PointerControl.New();
            protected CheckButton ЦеПапка = CheckButton.NewWithLabel("Це папка");
            protected Entry КодЗПодатковоїДекларації = Entry.New();
                    
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 100;
                        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // Родич:
            Родич.Caption = "Папка";
                    Родич.WidthPresentation = 300;
                
            // ЦеПапка:
            
            // КодЗПодатковоїДекларації:
            КодЗПодатковоїДекларації.WidthRequest = 300;
                        
    }
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
                if (IsNew)
                    Елемент.Родич = РодичДляНового;
                else
                    Родич.OpenFolder = Елемент.UniqueID;
            Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        Родич.Pointer = Елемент.Родич;
                ЦеПапка.Active = Елемент.ЦеПапка;
                КодЗПодатковоїДекларації.SetText(Елемент.КодЗПодатковоїДекларації);
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Родич = Родич.Pointer;
                Елемент.ЦеПапка = ЦеПапка.Active;
                Елемент.КодЗПодатковоїДекларації = КодЗПодатковоїДекларації.GetText();
                        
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
    