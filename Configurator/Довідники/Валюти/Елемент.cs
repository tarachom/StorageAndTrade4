
/*
        Валюти_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Валюти_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("Valiuty_Element")]
public  partial class Валюти_Елемент : DirectoryFormElement
{
    public Валюти_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry КороткаНазва = Entry.New();
                    protected Entry Код_R030 = Entry.New();
                    protected CheckButton ВиводитиКурсНаСтартову = CheckButton.NewWithLabel("Виводити курс на стартову");
            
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
                        
            // КороткаНазва:
            КороткаНазва.WidthRequest = 300;
                        
            // Код_R030:
            Код_R030.WidthRequest = 300;
                        
            // ВиводитиКурсНаСтартову:
            
    }
    
    public static Валюти_Елемент New()
    {
        Валюти_Елемент element = NewWithProperties([]);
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
                        
            // КороткаНазва
            CreateField(vBox, "Коротка назва:", КороткаНазва);
                        
            // Код_R030
            CreateField(vBox, "Код R030:", Код_R030);
                        
            // ВиводитиКурсНаСтартову
            CreateField(vBox, null, ВиводитиКурсНаСтартову);
                
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        КороткаНазва.SetText(Елемент.КороткаНазва);
                        Код_R030.SetText(Елемент.Код_R030);
                        ВиводитиКурсНаСтартову.Active = Елемент.ВиводитиКурсНаСтартову;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.КороткаНазва = КороткаНазва.GetText();
                        Елемент.Код_R030 = Код_R030.GetText();
                        Елемент.ВиводитиКурсНаСтартову = ВиводитиКурсНаСтартову.Active;
                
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
    