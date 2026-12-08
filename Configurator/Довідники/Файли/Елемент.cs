
/*
        Файли_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Файли_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("Faily_Element")]
public  partial class Файли_Елемент : DirectoryFormElement
{
    public Файли_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry НазваФайлу = Entry.New();
                    protected Entry Розмір = Entry.New();
                    protected DateTimeControl ДатаСтворення = DateTimeControl.New();
            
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
                        
            // НазваФайлу:
            НазваФайлу.WidthRequest = 500;
                        
            // Розмір:
            Розмір.WidthRequest = 300;
                        
            // ДатаСтворення:
            
    }
    
    public static Файли_Елемент New()
    {
        Файли_Елемент element = NewWithProperties([]);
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
                        
            // НазваФайлу
            CreateField(vBox, "Назва файлу:", НазваФайлу);
                        
            // Розмір
            CreateField(vBox, "Розмір:", Розмір);
                        
            // ДатаСтворення
            CreateField(vBox, "Дата створення:", ДатаСтворення);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        НазваФайлу.SetText(Елемент.НазваФайлу);
                        Розмір.SetText(Елемент.Розмір);
                        ДатаСтворення.Value = Елемент.ДатаСтворення;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.НазваФайлу = НазваФайлу.GetText();
                        Елемент.Розмір = Розмір.GetText();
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
    