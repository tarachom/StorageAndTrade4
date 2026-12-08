
/*
        ВидиНоменклатури_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ВидиНоменклатури_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("VydyNomenklatury_Element")]
public  partial class ВидиНоменклатури_Елемент : DirectoryFormElement
{
    public ВидиНоменклатури_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected TextView Опис = TextView.New();
                    protected ПакуванняОдиниціВиміру_PointerControl ОдиницяВиміру = ПакуванняОдиниціВиміру_PointerControl.New();
            protected DropDownControl ТипНоменклатури = DropDownControl.New();
            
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
                        
            // Опис:
            Опис.WrapMode = WrapMode.Word;
                        
            // ОдиницяВиміру:
            ОдиницяВиміру.Caption = "Пакування:";
                    ОдиницяВиміру.WidthPresentation = 300;
                
            // ТипНоменклатури:
            ТипНоменклатури.Fill(ПсевдонімиПерелічення.ТипиНоменклатури_Dict());
                
    }
    
    public static ВидиНоменклатури_Елемент New()
    {
        ВидиНоменклатури_Елемент element = NewWithProperties([]);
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
                        
            // Опис
            CreateFieldView(vBox, "Опис:", Опис, 500, 200);
                        
            // ОдиницяВиміру
            CreateField(vBox, null, ОдиницяВиміру);
                
            // ТипНоменклатури
            CreateField(vBox, "Тип:", ТипНоменклатури);
                
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        Опис.Buffer?.Text = Елемент.Опис;
                        ОдиницяВиміру.Pointer = Елемент.ОдиницяВиміру;
                ТипНоменклатури.Value = Елемент.ТипНоменклатури.ToString();
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Опис = Опис.Buffer?.Text ?? "";
                        Елемент.ОдиницяВиміру = ОдиницяВиміру.Pointer;
                Елемент.ТипНоменклатури = ПсевдонімиПерелічення.ТипиНоменклатури_FindByName(ТипНоменклатури.Value);
                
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
    