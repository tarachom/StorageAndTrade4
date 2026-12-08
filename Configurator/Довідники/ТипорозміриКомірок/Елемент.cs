
/*
        ТипорозміриКомірок_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ТипорозміриКомірок_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("TyporozmiryKomirok_Element")]
public  partial class ТипорозміриКомірок_Елемент : DirectoryFormElement
{
    public ТипорозміриКомірок_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Назва = Entry.New();
                    protected Entry Висота = Entry.New();
                    protected Entry Ширина = Entry.New();
                    protected Entry Глибина = Entry.New();
                    protected Entry Обєм = Entry.New();
                    protected Entry Вантажопідйомність = Entry.New();
                    
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Назва:
            Назва.WidthRequest = 250;
                        
            // Висота:
            Висота.WidthRequest = 100;
                        
            // Ширина:
            Ширина.WidthRequest = 100;
                        
            // Глибина:
            Глибина.WidthRequest = 100;
                        
            // Обєм:
            Обєм.WidthRequest = 100;
                        
            // Вантажопідйомність:
            Вантажопідйомність.WidthRequest = 100;
                        
    }
    
    public static ТипорозміриКомірок_Елемент New()
    {
        ТипорозміриКомірок_Елемент element = NewWithProperties([]);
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
        
            // Назва
            CreateField(vBox, "Назва:", Назва);
                        
            // Висота
            CreateField(vBox, "Висота:", Висота);
                        
            // Ширина
            CreateField(vBox, "Ширина:", Ширина);
                        
            // Глибина
            CreateField(vBox, "Глибина:", Глибина);
                        
            // Обєм
            CreateField(vBox, "Обєм:", Обєм);
                        
            // Вантажопідйомність
            CreateField(vBox, "Вантажопідйомність:", Вантажопідйомність);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Назва.SetText(Елемент.Назва);
                        Висота.SetText(Елемент.Висота);
                        Ширина.SetText(Елемент.Ширина);
                        Глибина.SetText(Елемент.Глибина);
                        Обєм.SetText(Елемент.Обєм);
                        Вантажопідйомність.SetText(Елемент.Вантажопідйомність);
                        
    }

    protected override void GetValue()
    {
        Елемент.Назва = Назва.GetText();
                        Елемент.Висота = Висота.GetText();
                        Елемент.Ширина = Ширина.GetText();
                        Елемент.Глибина = Глибина.GetText();
                        Елемент.Обєм = Обєм.GetText();
                        Елемент.Вантажопідйомність = Вантажопідйомність.GetText();
                        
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
    