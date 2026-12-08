
/*
        Категорії_Елемент.cs
        Елемент

        
//Приклад

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.Категорії_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_Категорії_Елемент>("Katehorii_Element")]
public partial class Категорії_Елемент : A_Категорії_Елемент
{
    partial void Initialize() { }

    public static Категорії_Елемент New()
    {
        Категорії_Елемент element = NewWithProperties([]);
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
                
            // МетодСписання
            CreateField(vBox, "Метод списання:", МетодСписання);
                
            // РахунокОбліку
            CreateField(vBox, null, РахунокОбліку);
                
            // РахунокДоходів
            CreateField(vBox, null, РахунокДоходів);
                
            // СтаттяДоходів
            CreateField(vBox, null, СтаттяДоходів);
                
            // РахунокВитрат
            CreateField(vBox, null, РахунокВитрат);
                
            // СтаттяВитрат
            CreateField(vBox, null, СтаттяВитрат);
                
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
using Функції = StorageAndTrade.Категорії_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("A_Katehorii_Element")]
public abstract partial class A_Категорії_Елемент : DirectoryFormElement
{
    public Категорії_Object Елемент { get; init; } = new();
    
    public Категорії_Pointer РодичДляНового { get; set; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected Категорії_PointerControl Родич = Категорії_PointerControl.New();
            protected DropDownControl МетодСписання = DropDownControl.New();
            protected ПланРахунків_PointerControl РахунокОбліку = ПланРахунків_PointerControl.New();
            protected ПланРахунків_PointerControl РахунокДоходів = ПланРахунків_PointerControl.New();
            protected Статті_PointerControl СтаттяДоходів = Статті_PointerControl.New();
            protected ПланРахунків_PointerControl РахунокВитрат = ПланРахунків_PointerControl.New();
            protected Статті_PointerControl СтаттяВитрат = Статті_PointerControl.New();
            
    #endregion

    #region TabularParts
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 300;
                        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // Родич:
            Родич.Caption = "Група";
                    Родич.WidthPresentation = 300;
                
            // МетодСписання:
            МетодСписання.Fill(ПсевдонімиПерелічення.МетодиСписання_Dict());
                
            // РахунокОбліку:
            РахунокОбліку.Caption = "Рахунок обліку";
                    РахунокОбліку.WidthPresentation = 300;
                
            // РахунокДоходів:
            РахунокДоходів.Caption = "Рахунок доходів";
                    РахунокДоходів.WidthPresentation = 300;
                
            // СтаттяДоходів:
            СтаттяДоходів.Caption = "Стаття доходів";
                    СтаттяДоходів.WidthPresentation = 300;
                
            // РахунокВитрат:
            РахунокВитрат.Caption = "Рахунок витрат";
                    РахунокВитрат.WidthPresentation = 300;
                
            // СтаттяВитрат:
            СтаттяВитрат.Caption = "Стаття витрат";
                    СтаттяВитрат.WidthPresentation = 300;
                
    }
    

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
                МетодСписання.Value = Елемент.МетодСписання.ToString();
                РахунокОбліку.Pointer = Елемент.РахунокОбліку;
                РахунокДоходів.Pointer = Елемент.РахунокДоходів;
                СтаттяДоходів.Pointer = Елемент.СтаттяДоходів;
                РахунокВитрат.Pointer = Елемент.РахунокВитрат;
                СтаттяВитрат.Pointer = Елемент.СтаттяВитрат;
                
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.Родич = Родич.Pointer;
                Елемент.МетодСписання = ПсевдонімиПерелічення.МетодиСписання_FindByName(МетодСписання.Value);
                Елемент.РахунокОбліку = РахунокОбліку.Pointer;
                Елемент.РахунокДоходів = РахунокДоходів.Pointer;
                Елемент.СтаттяДоходів = СтаттяДоходів.Pointer;
                Елемент.РахунокВитрат = РахунокВитрат.Pointer;
                Елемент.СтаттяВитрат = СтаттяВитрат.Pointer;
                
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
    