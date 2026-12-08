
/*
        ПланРахунків_Елемент.cs
        Елемент

        
//Приклад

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
    partial void Initialize() { }

    public static ПланРахунків_Елемент New()
    {
        ПланРахунків_Елемент element = NewWithProperties([]);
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
                
            // ЦеГрупа
            CreateField(vBox, null, ЦеГрупа);
                
            // Сумовий
            CreateField(vBox, null, Сумовий);
                
            // Кількісний
            CreateField(vBox, null, Кількісний);
                
            // Валютний
            CreateField(vBox, null, Валютний);
                
            // Забалансовий
            CreateField(vBox, null, Забалансовий);
                
            // Субконто1
            CreateField(vBox, "Субконто1:", Субконто1);
                        
            // Субконто2
            CreateField(vBox, "Субконто2:", Субконто2);
                        
            // Субконто3
            CreateField(vBox, "Субконто3:", Субконто3);
                        
            // Клас
            CreateField(vBox, "Клас:", Клас);
                        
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
using Функції = StorageAndTrade.ПланРахунків_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_PlanRakhunkiv_Element")]
public abstract partial class A_ПланРахунків_Елемент : DirectoryFormElement
{
    public ПланРахунків_Object Елемент { get; init; } = new();
    
    public ПланРахунків_Pointer РодичДляНового { get; set; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected ПланРахунків_PointerControl Родич = ПланРахунків_PointerControl.New();
            protected CheckButton ЦеГрупа = CheckButton.NewWithLabel("ЦеГрупа");
            protected CheckButton Сумовий = CheckButton.NewWithLabel("Сумовий");
            protected CheckButton Кількісний = CheckButton.NewWithLabel("Кількісний");
            protected CheckButton Валютний = CheckButton.NewWithLabel("Валютний");
            protected CheckButton Забалансовий = CheckButton.NewWithLabel("Забалансовий");
            protected Entry Субконто1 = Entry.New();
                    protected Entry Субконто2 = Entry.New();
                    protected Entry Субконто3 = Entry.New();
                    protected IntegerControl Клас = IntegerControl.New();
            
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
            Родич.Caption = "Група";
                    Родич.WidthPresentation = 300;
                
            // ЦеГрупа:
            
            // Сумовий:
            
            // Кількісний:
            
            // Валютний:
            
            // Забалансовий:
            
            // Субконто1:
            Субконто1.WidthRequest = 500;
                        
            // Субконто2:
            Субконто2.WidthRequest = 500;
                        
            // Субконто3:
            Субконто3.WidthRequest = 500;
                        
            // Клас:
            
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
                ЦеГрупа.Active = Елемент.ЦеГрупа;
                Сумовий.Active = Елемент.Сумовий;
                Кількісний.Active = Елемент.Кількісний;
                Валютний.Active = Елемент.Валютний;
                Забалансовий.Active = Елемент.Забалансовий;
                Субконто1.SetText(Елемент.Субконто1);
                        Субконто2.SetText(Елемент.Субконто2);
                        Субконто3.SetText(Елемент.Субконто3);
                        Клас.Value = Елемент.Клас;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Родич = Родич.Pointer;
                Елемент.ЦеГрупа = ЦеГрупа.Active;
                Елемент.Сумовий = Сумовий.Active;
                Елемент.Кількісний = Кількісний.Active;
                Елемент.Валютний = Валютний.Active;
                Елемент.Забалансовий = Забалансовий.Active;
                Елемент.Субконто1 = Субконто1.GetText();
                        Елемент.Субконто2 = Субконто2.GetText();
                        Елемент.Субконто3 = Субконто3.GetText();
                        Елемент.Клас = Клас.Value;
                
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
    