
/*
        ФізичніОсоби_Елемент.cs
        Елемент

        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.ФізичніОсоби_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormElement>("FizychniOsoby_Element")]
public  partial class ФізичніОсоби_Елемент : DirectoryFormElement
{
    public ФізичніОсоби_Object Елемент { get; init; } = new();
    
    #region Fields
    protected Entry Код = Entry.New();
                    protected Entry Назва = Entry.New();
                    protected DateTimeControl ДатаНародження = DateTimeControl.New();
            protected DropDownControl Стать = DropDownControl.New();
            protected Entry ІПН = Entry.New();
                    
    #endregion

    #region TabularParts
    
        // Таблична частина "Контакти"
        protected ФізичніОсоби_ТабличнаЧастина_Контакти Контакти = ФізичніОсоби_ТабличнаЧастина_Контакти.New();
    
    #endregion

    partial void Initialize()
    { 
        Element = Елемент;

        
            // Код:
            Код.WidthRequest = 100;
                        
            // Назва:
            Назва.WidthRequest = 500;
                        
            // ДатаНародження:
            ДатаНародження.OnlyDate = true;
                
            // Стать:
            Стать.Fill(ПсевдонімиПерелічення.СтатьФізичноїОсоби_Dict());
                
            // ІПН:
            ІПН.WidthRequest = 200;
                        
            // Таблична частина "Контакти"
            Контакти.ЕлементВласник = Елемент;
            Контакти.WidthRequest = 500;
            Контакти.HeightRequest = 300;
            Контакти.Vexpand = false;
        
    }
    
    public static ФізичніОсоби_Елемент New()
    {
        ФізичніОсоби_Елемент element = NewWithProperties([]);
        element.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return element;
    }
    
    #region Interface

    FunctionForInterfaces.DirectoryElement Interface = FunctionForInterfaces.ForDirectory();

    protected override void BuildInterface()
    {
        Append(Interface.MainBox);
        CreateStart(Interface.TopStartBox);
        CreateEnd(Interface.TopEndBox);
    }

    void CreateStart(Box vBox)
    {
        
            // Код
            CreateField(vBox, "Код:", Код);
                        
            // Назва
            CreateField(vBox, "Назва:", Назва);
                        
            // ДатаНародження
            CreateField(vBox, "Дата народження:", ДатаНародження);
                        
            // Стать
            CreateField(vBox, "Стать:", Стать);
                
            // ІПН
            CreateField(vBox, "ІПН:", ІПН);
                        
    }

    
    void CreateEnd(Box vBox)
    {
        
            // Таблична частина "Контакти"
            CreateTablePart(vBox, "Контакти", Контакти);
        
    }
    
    
    #endregion
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        Код.SetText(Елемент.Код);
                        Назва.SetText(Елемент.Назва);
                        ДатаНародження.Value = Елемент.ДатаНародження;
                Стать.Value = Елемент.Стать.ToString();
                ІПН.SetText(Елемент.ІПН);
                        
            await Контакти.LoadRecords(); // Таблична частина "Контакти"
        
    }

    protected override void GetValue()
    {
        Елемент.Код = Код.GetText();
                        Елемент.Назва = Назва.GetText();
                        Елемент.ДатаНародження = ДатаНародження.Value;
                Елемент.Стать = ПсевдонімиПерелічення.СтатьФізичноїОсоби_FindByName(Стать.Value);
                Елемент.ІПН = ІПН.GetText();
                        
    }

    #endregion

    protected override async Task<bool> Save()
    {
        bool isSaved = false;
        try
        {
            if (await Елемент.Save())
            {
                await Контакти.SaveRecords(); // Таблична частина "Контакти"
                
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
    