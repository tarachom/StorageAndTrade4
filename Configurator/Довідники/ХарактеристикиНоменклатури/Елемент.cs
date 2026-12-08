
/*
        ХарактеристикиНоменклатури_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ХарактеристикиНоменклатури_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("KharakterystykyNomenklatury_Element")]
public  partial class ХарактеристикиНоменклатури_Елемент : DirectoryFormElement
{
    public ХарактеристикиНоменклатури_Object Елемент { get; init; } = new();
    
    public Номенклатура_Pointer ВласникДляНового = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Номенклатура_PointerControl Номенклатура = Номенклатура_PointerControl.New();
            protected TextView НазваПовна = TextView.New();
                    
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
                        
            // Номенклатура:
            Номенклатура.Caption = "Номенклатура";
                    Номенклатура.WidthPresentation = 300;
                
            // НазваПовна:
            НазваПовна.WrapMode = WrapMode.Word;
                        
    }
    
    public static ХарактеристикиНоменклатури_Елемент New()
    {
        ХарактеристикиНоменклатури_Елемент element = NewWithProperties([]);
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
                        
            // Номенклатура
            CreateField(vBox, null, Номенклатура);
                
            // НазваПовна
            CreateFieldView(vBox, "Повна назва:", НазваПовна, 500, 200);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
        if (IsNew) 
            Елемент.Номенклатура = ВласникДляНового;
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        Номенклатура.Pointer = Елемент.Номенклатура;
                НазваПовна.Buffer?.Text = Елемент.НазваПовна;
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Номенклатура = Номенклатура.Pointer;
                Елемент.НазваПовна = НазваПовна.Buffer?.Text ?? "";
                        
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
    