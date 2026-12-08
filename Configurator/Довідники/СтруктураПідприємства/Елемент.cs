
/*
        СтруктураПідприємства_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.СтруктураПідприємства_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("StrukturaPidpryiemstva_Element")]
public  partial class СтруктураПідприємства_Елемент : DirectoryFormElement
{
    public СтруктураПідприємства_Object Елемент { get; init; } = new();
    
    public СтруктураПідприємства_Pointer РодичДляНового { get; set; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected СтруктураПідприємства_PointerControl Родич = СтруктураПідприємства_PointerControl.New();
            protected ФізичніОсоби_PointerControl Керівник = ФізичніОсоби_PointerControl.New();
            protected Склади_PointerControl Склад = Склади_PointerControl.New();
            protected Категорії_PointerControl Категорія = Категорії_PointerControl.New();
            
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
                
            // Керівник:
            Керівник.Caption = "Керівник";
                    Керівник.WidthPresentation = 300;
                
            // Склад:
            Склад.Caption = "Склад";
                    Склад.WidthPresentation = 300;
                
            // Категорія:
            Категорія.Caption = "Категорія";
                    Категорія.WidthPresentation = 300;
                
    }
    
    public static СтруктураПідприємства_Елемент New()
    {
        СтруктураПідприємства_Елемент element = NewWithProperties([]);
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
                
            // Керівник
            CreateField(vBox, null, Керівник);
                
            // Склад
            CreateField(vBox, null, Склад);
                
            // Категорія
            CreateField(vBox, null, Категорія);
                
    }

    
    
    #endregion
    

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
                Керівник.Pointer = Елемент.Керівник;
                Склад.Pointer = Елемент.Склад;
                Категорія.Pointer = Елемент.Категорія;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Родич = Родич.Pointer;
                Елемент.Керівник = Керівник.Pointer;
                Елемент.Склад = Склад.Pointer;
                Елемент.Категорія = Категорія.Pointer;
                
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
    