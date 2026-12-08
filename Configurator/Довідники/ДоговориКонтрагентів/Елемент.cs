
/*
        ДоговориКонтрагентів_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ДоговориКонтрагентів_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("DohovoryKontrahentiv_Element")]
public  partial class ДоговориКонтрагентів_Елемент : DirectoryFormElement
{
    public ДоговориКонтрагентів_Object Елемент { get; init; } = new();
    
    public Контрагенти_Pointer ВласникДляНового = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected БанківськіРахункиОрганізацій_PointerControl БанківськийРахунок = БанківськіРахункиОрганізацій_PointerControl.New();
            protected БанківськіРахункиКонтрагентів_PointerControl БанківськийРахунокКонтрагента = БанківськіРахункиКонтрагентів_PointerControl.New();
            protected Валюти_PointerControl ВалютаВзаєморозрахунків = Валюти_PointerControl.New();
            protected DateTimeControl ДатаПочаткуДії = DateTimeControl.New();
            protected DateTimeControl ДатаЗакінченняДії = DateTimeControl.New();
            protected Організації_PointerControl Організація = Організації_PointerControl.New();
            protected Контрагенти_PointerControl Контрагент = Контрагенти_PointerControl.New();
            protected DateTimeControl Дата = DateTimeControl.New();
            protected Entry Номер = Entry.New();
                    protected СтруктураПідприємства_PointerControl Підрозділ = СтруктураПідприємства_PointerControl.New();
            protected CheckButton Узгоджений = CheckButton.NewWithLabel("Узгоджений");
            protected DropDownControl Статус = DropDownControl.New();
            protected DropDownControl ГосподарськаОперація = DropDownControl.New();
            protected DropDownControl ТипДоговору = DropDownControl.New();
            protected NumericControl ДопустимаСумаЗаборгованості = NumericControl.New();
            protected NumericControl Сума = NumericControl.New();
            protected Entry Коментар = Entry.New();
                    
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 100;
                        
            // Назва:
            Назва.WidthRequest = 300;
                        
            // БанківськийРахунок:
            БанківськийРахунок.Caption = "Банківський рахунок";
                    БанківськийРахунок.WidthPresentation = 300;
                
            // БанківськийРахунокКонтрагента:
            БанківськийРахунокКонтрагента.Caption = "Банківський рахунок контрагента";
                    БанківськийРахунокКонтрагента.WidthPresentation = 300;
                
            // ВалютаВзаєморозрахунків:
            ВалютаВзаєморозрахунків.Caption = "Валюта";
                    ВалютаВзаєморозрахунків.WidthPresentation = 300;
                
            // ДатаПочаткуДії:
            ДатаПочаткуДії.OnlyDate = true;
                
            // ДатаЗакінченняДії:
            ДатаЗакінченняДії.OnlyDate = true;
                
            // Організація:
            Організація.Caption = "Організація";
                    Організація.WidthPresentation = 300;
                
            // Контрагент:
            Контрагент.Caption = "Контрагент";
                    Контрагент.WidthPresentation = 300;
                
            // Дата:
            Дата.OnlyDate = true;
                
            // Номер:
            Номер.WidthRequest = 300;
                        
            // Підрозділ:
            Підрозділ.Caption = "Підрозділ";
                    Підрозділ.WidthPresentation = 300;
                
            // Узгоджений:
            
            // Статус:
            Статус.Fill(ПсевдонімиПерелічення.СтатусиДоговорівКонтрагентів_Dict());
                
            // ГосподарськаОперація:
            ГосподарськаОперація.Fill(ПсевдонімиПерелічення.ГосподарськіОперації_Dict());
                
            // ТипДоговору:
            ТипДоговору.Fill(ПсевдонімиПерелічення.ТипДоговорів_Dict());
                
            // ДопустимаСумаЗаборгованості:
            
            // Сума:
            
            // Коментар:
            Коментар.WidthRequest = 300;
                        
    }
    
    public static ДоговориКонтрагентів_Елемент New()
    {
        ДоговориКонтрагентів_Елемент element = NewWithProperties([]);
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
                        
            // БанківськийРахунок
            CreateField(vBox, null, БанківськийРахунок);
                
            // БанківськийРахунокКонтрагента
            CreateField(vBox, null, БанківськийРахунокКонтрагента);
                
            // ВалютаВзаєморозрахунків
            CreateField(vBox, null, ВалютаВзаєморозрахунків);
                
            // ДатаПочаткуДії
            CreateField(vBox, "Дата початку:", ДатаПочаткуДії);
                        
            // ДатаЗакінченняДії
            CreateField(vBox, "Дата закінчення:", ДатаЗакінченняДії);
                        
            // Організація
            CreateField(vBox, null, Організація);
                
            // Контрагент
            CreateField(vBox, null, Контрагент);
                
            // Дата
            CreateField(vBox, "Дата:", Дата);
                        
            // Номер
            CreateField(vBox, "Номер:", Номер);
                        
            // Підрозділ
            CreateField(vBox, null, Підрозділ);
                
            // Узгоджений
            CreateField(vBox, null, Узгоджений);
                
            // Статус
            CreateField(vBox, "Статус:", Статус);
                
            // ГосподарськаОперація
            CreateField(vBox, "ГосподарськаОперація:", ГосподарськаОперація);
                
            // ТипДоговору
            CreateField(vBox, "ТипДоговору:", ТипДоговору);
                
            // ДопустимаСумаЗаборгованості
            CreateField(vBox, "Допустима сума заборгованості:", ДопустимаСумаЗаборгованості);
                        
            // Сума
            CreateField(vBox, "Сума:", Сума);
                        
            // Коментар
            CreateField(vBox, "Коментар:", Коментар);
                        
    }

    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        
        if (IsNew) 
            Елемент.Контрагент = ВласникДляНового;
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        БанківськийРахунок.Pointer = Елемент.БанківськийРахунок;
                БанківськийРахунокКонтрагента.Pointer = Елемент.БанківськийРахунокКонтрагента;
                ВалютаВзаєморозрахунків.Pointer = Елемент.ВалютаВзаєморозрахунків;
                ДатаПочаткуДії.Value = Елемент.ДатаПочаткуДії;
                ДатаЗакінченняДії.Value = Елемент.ДатаЗакінченняДії;
                Організація.Pointer = Елемент.Організація;
                Контрагент.Pointer = Елемент.Контрагент;
                Дата.Value = Елемент.Дата;
                Номер.SetText(Елемент.Номер);
                        Підрозділ.Pointer = Елемент.Підрозділ;
                Узгоджений.Active = Елемент.Узгоджений;
                Статус.Value = Елемент.Статус.ToString();
                ГосподарськаОперація.Value = Елемент.ГосподарськаОперація.ToString();
                ТипДоговору.Value = Елемент.ТипДоговору.ToString();
                ДопустимаСумаЗаборгованості.Value = Елемент.ДопустимаСумаЗаборгованості;
                Сума.Value = Елемент.Сума;
                Коментар.SetText(Елемент.Коментар);
                        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.БанківськийРахунок = БанківськийРахунок.Pointer;
                Елемент.БанківськийРахунокКонтрагента = БанківськийРахунокКонтрагента.Pointer;
                Елемент.ВалютаВзаєморозрахунків = ВалютаВзаєморозрахунків.Pointer;
                Елемент.ДатаПочаткуДії = ДатаПочаткуДії.Value;
                Елемент.ДатаЗакінченняДії = ДатаЗакінченняДії.Value;
                Елемент.Організація = Організація.Pointer;
                Елемент.Контрагент = Контрагент.Pointer;
                Елемент.Дата = Дата.Value;
                Елемент.Номер = Номер.GetText();
                        Елемент.Підрозділ = Підрозділ.Pointer;
                Елемент.Узгоджений = Узгоджений.Active;
                Елемент.Статус = ПсевдонімиПерелічення.СтатусиДоговорівКонтрагентів_FindByName(Статус.Value);
                Елемент.ГосподарськаОперація = ПсевдонімиПерелічення.ГосподарськіОперації_FindByName(ГосподарськаОперація.Value);
                Елемент.ТипДоговору = ПсевдонімиПерелічення.ТипДоговорів_FindByName(ТипДоговору.Value);
                Елемент.ДопустимаСумаЗаборгованості = ДопустимаСумаЗаборгованості.Value;
                Елемент.Сума = Сума.Value;
                Елемент.Коментар = Коментар.GetText();
                        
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
    