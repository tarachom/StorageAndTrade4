
/*
        СкладськіКомірки_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.СкладськіКомірки_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("SkladskiKomirky_Element")]
public  partial class СкладськіКомірки_Елемент : DirectoryFormElement
{
    public СкладськіКомірки_Object Елемент { get; init; } = new();
    
    public СкладськіПриміщення_Pointer ВласникДляНового = new();
    
    #region Fields
    protected Entry Назва = Entry.New();
                    protected СкладськіКомірки_Папки_PointerControl Папка = СкладськіКомірки_Папки_PointerControl.New();
            protected СкладськіПриміщення_PointerControl Приміщення = СкладськіПриміщення_PointerControl.New();
            protected Entry Лінія = Entry.New();
                    protected Entry Позиція = Entry.New();
                    protected Entry Стелаж = Entry.New();
                    protected Entry Ярус = Entry.New();
                    protected DropDownControl ТипСкладськоїКомірки = DropDownControl.New();
            protected ТипорозміриКомірок_PointerControl Типорозмір = ТипорозміриКомірок_PointerControl.New();
            
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // Папка:
            Папка.Caption = "Папка";
                    Папка.WidthPresentation = 300;
                
            // Приміщення:
            Приміщення.Caption = "Приміщення";
                    Приміщення.WidthPresentation = 300;
                
            // Лінія:
            Лінія.WidthRequest = 300;
                        
            // Позиція:
            Позиція.WidthRequest = 300;
                        
            // Стелаж:
            Стелаж.WidthRequest = 300;
                        
            // Ярус:
            Ярус.WidthRequest = 300;
                        
            // ТипСкладськоїКомірки:
            ТипСкладськоїКомірки.Fill(ПсевдонімиПерелічення.ТипиСкладськихКомірок_Dict());
                
            // Типорозмір:
            Типорозмір.Caption = "Типорозмір";
                    Типорозмір.WidthPresentation = 300;
                
    }
    
    public static СкладськіКомірки_Елемент New()
    {
        СкладськіКомірки_Елемент element = NewWithProperties([]);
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
                        
            // Папка
            CreateField(vBox, null, Папка);
                
            // Приміщення
            CreateField(vBox, null, Приміщення);
                
            // Лінія
            CreateField(vBox, "Лінія:", Лінія);
                        
            // Позиція
            CreateField(vBox, "Позиція:", Позиція);
                        
            // Стелаж
            CreateField(vBox, "Стелаж:", Стелаж);
                        
            // Ярус
            CreateField(vBox, "Ярус:", Ярус);
                        
            // ТипСкладськоїКомірки
            CreateField(vBox, "Тип:", ТипСкладськоїКомірки);
                
            // Типорозмір
            CreateField(vBox, null, Типорозмір);
                
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
        if (IsNew) 
            Елемент.Приміщення = ВласникДляНового;
        Назва.SetText(Елемент.Назва);
                        Папка.Pointer = Елемент.Папка;
                Приміщення.Pointer = Елемент.Приміщення;
                Лінія.SetText(Елемент.Лінія);
                        Позиція.SetText(Елемент.Позиція);
                        Стелаж.SetText(Елемент.Стелаж);
                        Ярус.SetText(Елемент.Ярус);
                        ТипСкладськоїКомірки.Value = Елемент.ТипСкладськоїКомірки.ToString();
                Типорозмір.Pointer = Елемент.Типорозмір;
                
    }

    protected override void GetValue()
    {
        Елемент.Назва = Назва.GetText();
                        Елемент.Папка = Папка.Pointer;
                Елемент.Приміщення = Приміщення.Pointer;
                Елемент.Лінія = Лінія.GetText();
                        Елемент.Позиція = Позиція.GetText();
                        Елемент.Стелаж = Стелаж.GetText();
                        Елемент.Ярус = Ярус.GetText();
                        Елемент.ТипСкладськоїКомірки = ПсевдонімиПерелічення.ТипиСкладськихКомірок_FindByName(ТипСкладськоїКомірки.Value);
                Елемент.Типорозмір = Типорозмір.Pointer;
                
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
    