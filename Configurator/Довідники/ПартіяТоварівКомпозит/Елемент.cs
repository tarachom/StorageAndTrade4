
/*
        ПартіяТоварівКомпозит_Елемент.cs
        Елемент

        
//Приклад

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ПартіяТоварівКомпозит_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_ПартіяТоварівКомпозит_Елемент>("PartiiaTovarivKompozyt_Element")]
public partial class ПартіяТоварівКомпозит_Елемент : A_ПартіяТоварівКомпозит_Елемент
{
    partial void Initialize() { }

    public static ПартіяТоварівКомпозит_Елемент New()
    {
        ПартіяТоварівКомпозит_Елемент element = NewWithProperties([]);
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
                        
            // Дата
            CreateField(vBox, "Дата:", Дата);
                        
            // ТипДокументу
            CreateField(vBox, "Тип документу:", ТипДокументу);
                
            // ПоступленняТоварівТаПослуг
            CreateField(vBox, null, ПоступленняТоварівТаПослуг);
                
            // ВведенняЗалишків
            CreateField(vBox, null, ВведенняЗалишків);
                
            // ВиготовленняПродукції
            CreateField(vBox, null, ВиготовленняПродукції);
                
    }

    
    
    #endregion
    
}
        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ПартіяТоварівКомпозит_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_PartiiaTovarivKompozyt_Element")]
public abstract partial class A_ПартіяТоварівКомпозит_Елемент : DirectoryFormElement
{
    public ПартіяТоварівКомпозит_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Назва = Entry.New();
                    protected DateTimeControl Дата = DateTimeControl.New();
            protected DropDownControl ТипДокументу = DropDownControl.New();
            protected ПоступленняТоварівТаПослуг_PointerControl ПоступленняТоварівТаПослуг = ПоступленняТоварівТаПослуг_PointerControl.New();
            protected ВведенняЗалишків_PointerControl ВведенняЗалишків = ВведенняЗалишків_PointerControl.New();
            protected ВиготовленняПродукції_PointerControl ВиготовленняПродукції = ВиготовленняПродукції_PointerControl.New();
            
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // Дата:
            
            // ТипДокументу:
            ТипДокументу.Fill(ПсевдонімиПерелічення.ТипДокументуПартіяТоварівКомпозит_Dict());
                
            // ПоступленняТоварівТаПослуг:
            ПоступленняТоварівТаПослуг.Caption = "Поступлення товарів та послуг";
                    ПоступленняТоварівТаПослуг.WidthPresentation = 300;
                
            // ВведенняЗалишків:
            ВведенняЗалишків.Caption = "Введення залишків";
                    ВведенняЗалишків.WidthPresentation = 300;
                
            // ВиготовленняПродукції:
            ВиготовленняПродукції.Caption = "Виготовлення продукції";
                    ВиготовленняПродукції.WidthPresentation = 300;
                
    }
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Назва.SetText(Елемент.Назва);
                        Дата.Value = Елемент.Дата;
                ТипДокументу.Value = Елемент.ТипДокументу.ToString();
                ПоступленняТоварівТаПослуг.Pointer = Елемент.ПоступленняТоварівТаПослуг;
                ВведенняЗалишків.Pointer = Елемент.ВведенняЗалишків;
                ВиготовленняПродукції.Pointer = Елемент.ВиготовленняПродукції;
                
    }

    protected override void GetValue()
    {
        Елемент.Назва = Назва.GetText();
                        Елемент.Дата = Дата.Value;
                Елемент.ТипДокументу = ПсевдонімиПерелічення.ТипДокументуПартіяТоварівКомпозит_FindByName(ТипДокументу.Value);
                Елемент.ПоступленняТоварівТаПослуг = ПоступленняТоварівТаПослуг.Pointer;
                Елемент.ВведенняЗалишків = ВведенняЗалишків.Pointer;
                Елемент.ВиготовленняПродукції = ВиготовленняПродукції.Pointer;
                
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
    