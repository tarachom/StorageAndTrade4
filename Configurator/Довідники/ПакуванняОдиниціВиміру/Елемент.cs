
/*
        ПакуванняОдиниціВиміру_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ПакуванняОдиниціВиміру_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("PakuvanniaOdynytsiVymiru_Element")]
public  partial class ПакуванняОдиниціВиміру_Елемент : DirectoryFormElement
{
    public ПакуванняОдиниціВиміру_Object Елемент { get; init; } = new();
    
    public Номенклатура_Pointer ВласникДляНового = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Entry НазваПовна = Entry.New();
                    protected КласифікаторОдиницьВиміру_PointerControl ОдиницяЗаКласифікатором = КласифікаторОдиницьВиміру_PointerControl.New();
            protected NumericControl Коєфіціент = NumericControl.New();
            protected NumericControl Вага = NumericControl.New();
            protected Номенклатура_PointerControl Номенклатура = Номенклатура_PointerControl.New();
            protected NumericControl Обєм = NumericControl.New();
            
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
                        
            // НазваПовна:
            НазваПовна.WidthRequest = 500;
                        
            // ОдиницяЗаКласифікатором:
            ОдиницяЗаКласифікатором.Caption = "За класифікатором";
                    ОдиницяЗаКласифікатором.WidthPresentation = 300;
                
            // Коєфіціент:
            
            // Вага:
            
            // Номенклатура:
            Номенклатура.Caption = "Номенклатура";
                    Номенклатура.WidthPresentation = 300;
                
            // Обєм:
            
    }
    
    public static ПакуванняОдиниціВиміру_Елемент New()
    {
        ПакуванняОдиниціВиміру_Елемент element = NewWithProperties([]);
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
                        
            // НазваПовна
            CreateField(vBox, "Опис:", НазваПовна);
                        
            // ОдиницяЗаКласифікатором
            CreateField(vBox, null, ОдиницяЗаКласифікатором);
                
            // Коєфіціент
            CreateField(vBox, "Коєфіціент:", Коєфіціент);
                        
            // Вага
            CreateField(vBox, "Вага:", Вага);
                        
            // Номенклатура
            CreateField(vBox, null, Номенклатура);
                
            // Обєм
            CreateField(vBox, "Обєм:", Обєм);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
        if (IsNew) 
            Елемент.Номенклатура = ВласникДляНового;
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        НазваПовна.SetText(Елемент.НазваПовна);
                        ОдиницяЗаКласифікатором.Pointer = Елемент.ОдиницяЗаКласифікатором;
                Коєфіціент.Value = Елемент.Коєфіціент;
                Вага.Value = Елемент.Вага;
                Номенклатура.Pointer = Елемент.Номенклатура;
                Обєм.Value = Елемент.Обєм;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.НазваПовна = НазваПовна.GetText();
                        Елемент.ОдиницяЗаКласифікатором = ОдиницяЗаКласифікатором.Pointer;
                Елемент.Коєфіціент = Коєфіціент.Value;
                Елемент.Вага = Вага.Value;
                Елемент.Номенклатура = Номенклатура.Pointer;
                Елемент.Обєм = Обєм.Value;
                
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
    