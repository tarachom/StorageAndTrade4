
/*
        СеріїНоменклатури_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.СеріїНоменклатури_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("SeriiNomenklatury_Element")]
public  partial class СеріїНоменклатури_Елемент : DirectoryFormElement
{
    public СеріїНоменклатури_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Номер = Entry.New();
                    protected Entry Коментар = Entry.New();
                    protected DateTimeControl ДатаСтворення = DateTimeControl.New();
            
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Номер:
            Номер.WidthRequest = 500;
                        
            // Коментар:
            Коментар.WidthRequest = 500;
                        
            // ДатаСтворення:
            
    }
    
    public static СеріїНоменклатури_Елемент New()
    {
        СеріїНоменклатури_Елемент element = NewWithProperties([]);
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
        
            // Номер
            CreateField(vBox, "Номер:", Номер);
                        
            // Коментар
            CreateField(vBox, "Коментар:", Коментар);
                        
            // ДатаСтворення
            CreateField(vBox, "Дата створення:", ДатаСтворення);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Номер.SetText(Елемент.Номер);
                        Коментар.SetText(Елемент.Коментар);
                        ДатаСтворення.Value = Елемент.ДатаСтворення;
                
    }

    protected override void GetValue()
    {
        Елемент.Номер = Номер.GetText();
                        Елемент.Коментар = Коментар.GetText();
                        Елемент.ДатаСтворення = ДатаСтворення.Value;
                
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
    