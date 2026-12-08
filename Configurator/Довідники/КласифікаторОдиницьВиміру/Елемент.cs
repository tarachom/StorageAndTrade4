
/*
        КласифікаторОдиницьВиміру_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.КласифікаторОдиницьВиміру_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("KlasyfikatorOdynytsVymiru_Element")]
public  partial class КласифікаторОдиницьВиміру_Елемент : DirectoryFormElement
{
    public КласифікаторОдиницьВиміру_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry ПовнаНазва = Entry.New();
                    protected Entry МіжнароднеСкорочення = Entry.New();
                    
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
                        
            // ПовнаНазва:
            ПовнаНазва.WidthRequest = 500;
                        
            // МіжнароднеСкорочення:
            МіжнароднеСкорочення.WidthRequest = 200;
                        
    }
    
    public static КласифікаторОдиницьВиміру_Елемент New()
    {
        КласифікаторОдиницьВиміру_Елемент element = NewWithProperties([]);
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
                        
            // ПовнаНазва
            CreateField(vBox, "Повна назва:", ПовнаНазва);
                        
            // МіжнароднеСкорочення
            CreateField(vBox, "Міжнародне cкорочення:", МіжнароднеСкорочення);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        ПовнаНазва.SetText(Елемент.ПовнаНазва);
                        МіжнароднеСкорочення.SetText(Елемент.МіжнароднеСкорочення);
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.ПовнаНазва = ПовнаНазва.GetText();
                        Елемент.МіжнароднеСкорочення = МіжнароднеСкорочення.GetText();
                        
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
    