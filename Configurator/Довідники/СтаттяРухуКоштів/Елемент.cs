
/*
        СтаттяРухуКоштів_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.СтаттяРухуКоштів_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("StattiaRukhuKoshtiv_Element")]
public  partial class СтаттяРухуКоштів_Елемент : DirectoryFormElement
{
    public СтаттяРухуКоштів_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry КореспондуючийРахунок = Entry.New();
                    protected DropDownControl ВидРухуКоштів = DropDownControl.New();
            protected Entry Опис = Entry.New();
                    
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
                        
            // КореспондуючийРахунок:
            КореспондуючийРахунок.WidthRequest = 300;
                        
            // ВидРухуКоштів:
            ВидРухуКоштів.Fill(ПсевдонімиПерелічення.ВидиРухуКоштів_Dict());
                
            // Опис:
            Опис.WidthRequest = 500;
                        
    }
    
    public static СтаттяРухуКоштів_Елемент New()
    {
        СтаттяРухуКоштів_Елемент element = NewWithProperties([]);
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
                        
            // КореспондуючийРахунок
            CreateField(vBox, "Кореспондуючий рахунок:", КореспондуючийРахунок);
                        
            // ВидРухуКоштів
            CreateField(vBox, "Вид руху коштів:", ВидРухуКоштів);
                
            // Опис
            CreateField(vBox, "Опис:", Опис);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        КореспондуючийРахунок.SetText(Елемент.КореспондуючийРахунок);
                        ВидРухуКоштів.Value = Елемент.ВидРухуКоштів.ToString();
                Опис.SetText(Елемент.Опис);
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.КореспондуючийРахунок = КореспондуючийРахунок.GetText();
                        Елемент.ВидРухуКоштів = ПсевдонімиПерелічення.ВидиРухуКоштів_FindByName(ВидРухуКоштів.Value);
                Елемент.Опис = Опис.GetText();
                        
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
    