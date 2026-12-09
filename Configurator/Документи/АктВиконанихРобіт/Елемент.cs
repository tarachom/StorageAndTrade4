
/*
        АктВиконанихРобіт_Елемент.cs
        Елемент

                
//Приклад

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode;
using GeneratedCode.Константи;
using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.АктВиконанихРобіт_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_АктВиконанихРобіт_Елемент>("AktVykonanykhRobit_Element")]
public partial class АктВиконанихРобіт_Елемент : A_АктВиконанихРобіт_Елемент
{
    partial void Initialize() 
    {
        
        CreateField(Interface.CommentBox, "Коментар:", Коментар);
        
            // Таблична частина "Послуги"
            Послуги.ЕлементВласник = Елемент;
            Послуги.HeightRequest = 300;
            Interface.Notebook.InsertPage(Послуги, Label.New("Послуги"), 0);
            
            // Таблична частина "Проводки"
            Проводки.ЕлементВласник = Елемент;
            Проводки.HeightRequest = 300;
            Interface.Notebook.InsertPage(Проводки, Label.New("Проводки"), 1);
            
            Interface.Notebook.SetCurrentPage(0);
        
    }

    public static АктВиконанихРобіт_Елемент New()
    {
        АктВиконанихРобіт_Елемент element = NewWithProperties([]);
        element.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return element;
    }
    
    #region Interface

    FunctionForInterfaces.DocumentElement Interface = FunctionForInterfaces.ForDocument();

    protected override void BuildInterface()
    {
        Append(Interface.MainBox);

        CreateTopStart(Interface.TopStartBox);
        CreateTopEnd(Interface.TopEndBox);
        CreateBottomStart(Interface.BottomStartBox);
        CreateBottomEnd(Interface.BottomEndBox);
    }

    void CreateTopStart(Box vBox) { }

    void CreateTopEnd(Box vBox) { }

    void CreateBottomStart(Box vBox)
    {
        
            // Валюта
            CreateField(vBox, null, Валюта);
                
            // ЗамовленняКлієнта
            CreateField(vBox, null, ЗамовленняКлієнта);
                
            // Каса
            CreateField(vBox, null, Каса);
                
            // Контрагент
            CreateField(vBox, null, Контрагент);
                
            // Організація
            CreateField(vBox, null, Організація);
                
            // Підрозділ
            CreateField(vBox, null, Підрозділ);
                
            // СумаДокументу
            CreateField(vBox, "Сума документу:", СумаДокументу);
                        
            // ФормаОплати
            CreateField(vBox, "Форма оплати:", ФормаОплати);
                
            // Договір
            CreateField(vBox, null, Договір);
                
            // ГосподарськаОперація
            CreateField(vBox, "Господарська операція:", ГосподарськаОперація);
                
            // Автор
            CreateField(vBox, null, Автор);
                
            // Менеджер
            CreateField(vBox, null, Менеджер);
                
            // ВідобразитиВБухгалтерськомуОбліку
            CreateField(vBox, null, ВідобразитиВБухгалтерськомуОбліку);
                
            // Підстава
            CreateField(vBox, null, Підстава);
                
    }

    void CreateBottomEnd(Box vBox){ }

    #endregion
    
}
        
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;

using GeneratedCode;
using GeneratedCode.Константи;
using GeneratedCode.Довідники;
using GeneratedCode.Документи;
using GeneratedCode.Перелічення;
using Функції = StorageAndTrade.АктВиконанихРобіт_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DocumentFormElement>("A_AktVykonanykhRobit_Element")]
public abstract partial class A_АктВиконанихРобіт_Елемент : DocumentFormElement
{
    public АктВиконанихРобіт_Object Елемент { get; init; } = new();

    #region Fields
    protected Entry НомерДок = Entry.New();
                    protected DateTimeControl ДатаДок = DateTimeControl.New();
            protected Валюти_PointerControl Валюта = Валюти_PointerControl.New();
            protected ЗамовленняКлієнта_PointerControl ЗамовленняКлієнта = ЗамовленняКлієнта_PointerControl.New();
            protected Каси_PointerControl Каса = Каси_PointerControl.New();
            protected Контрагенти_PointerControl Контрагент = Контрагенти_PointerControl.New();
            protected Організації_PointerControl Організація = Організації_PointerControl.New();
            protected СтруктураПідприємства_PointerControl Підрозділ = СтруктураПідприємства_PointerControl.New();
            protected NumericControl СумаДокументу = NumericControl.New();
            protected DropDownControl ФормаОплати = DropDownControl.New();
            protected ДоговориКонтрагентів_PointerControl Договір = ДоговориКонтрагентів_PointerControl.New();
            protected DropDownControl ГосподарськаОперація = DropDownControl.New();
            protected Entry Коментар = Entry.New();
                    protected Користувачі_PointerControl Автор = Користувачі_PointerControl.New();
            protected Користувачі_PointerControl Менеджер = Користувачі_PointerControl.New();
            protected CheckButton ВідобразитиВБухгалтерськомуОбліку = CheckButton.NewWithLabel("Відобразити в бух обліку");
            protected CompositePointerControl Підстава = CompositePointerControl.New();
            
    #endregion

    #region TabularParts
    
        // Таблична частина "Послуги" 
        protected АктВиконанихРобіт_ТабличнаЧастина_Послуги Послуги = АктВиконанихРобіт_ТабличнаЧастина_Послуги.New();
    
        // Таблична частина "Проводки" 
        protected АктВиконанихРобіт_ТабличнаЧастина_Проводки Проводки = АктВиконанихРобіт_ТабличнаЧастина_Проводки.New();
    
    #endregion

    partial void Initialize()
    {
        Element = Елемент;

        CreateDocName(АктВиконанихРобіт_Const.FULLNAME, НомерДок, ДатаДок);
        
            //НомерДок:
            НомерДок.WidthRequest = 100;
                        
            //ДатаДок:
            
            //Валюта:
            Валюта.Caption = "Валюта";
                    Валюта.WidthPresentation = 300;
                
            //ЗамовленняКлієнта:
            ЗамовленняКлієнта.Caption = "Замовлення клієнта";
                    ЗамовленняКлієнта.WidthPresentation = 300;
                
            //Каса:
            Каса.Caption = "Каса";
                    Каса.WidthPresentation = 300;
                
            //Контрагент:
            Контрагент.Caption = "Контрагент";
                    Контрагент.WidthPresentation = 300;
                
            //Організація:
            Організація.Caption = "Організація";
                    Організація.WidthPresentation = 300;
                
            //Підрозділ:
            Підрозділ.Caption = "Підрозділ";
                    Підрозділ.WidthPresentation = 300;
                
            //СумаДокументу:
            
            //ФормаОплати:
            ФормаОплати.Fill(ПсевдонімиПерелічення.ФормаОплати_Dict());
                
            //Договір:
            Договір.Caption = "Договір";
                    Договір.WidthPresentation = 300;
                
            //ГосподарськаОперація:
            ГосподарськаОперація.Fill(ПсевдонімиПерелічення.ГосподарськіОперації_Dict());
                
            //Коментар:
            Коментар.WidthRequest = 920;
                        
            //Автор:
            Автор.Caption = "Автор";
                    Автор.WidthPresentation = 300;
                
            //Менеджер:
            Менеджер.Caption = "Менеджер";
                    Менеджер.WidthPresentation = 300;
                
            //ВідобразитиВБухгалтерськомуОбліку:
            
            //Підстава:
            Підстава.BoundConfType = "Документи.АктВиконанихРобіт.Підстава";
                
    }
    

    #region Присвоєння / зчитування значень

    public override async Task AssignValue()
    {
        НомерДок.SetText(Елемент.НомерДок);
                        ДатаДок.Value = Елемент.ДатаДок;
                Валюта.Pointer = Елемент.Валюта;
                ЗамовленняКлієнта.Pointer = Елемент.ЗамовленняКлієнта;
                Каса.Pointer = Елемент.Каса;
                Контрагент.Pointer = Елемент.Контрагент;
                Організація.Pointer = Елемент.Організація;
                Підрозділ.Pointer = Елемент.Підрозділ;
                СумаДокументу.Value = Елемент.СумаДокументу;
                ФормаОплати.Value = Елемент.ФормаОплати.ToString();
                Договір.Pointer = Елемент.Договір;
                ГосподарськаОперація.Value = Елемент.ГосподарськаОперація.ToString();
                Коментар.SetText(Елемент.Коментар);
                        Автор.Pointer = Елемент.Автор;
                Менеджер.Pointer = Елемент.Менеджер;
                ВідобразитиВБухгалтерськомуОбліку.Active = Елемент.ВідобразитиВБухгалтерськомуОбліку;
                Підстава.Pointer = Елемент.Підстава;
                await Послуги.LoadRecords();  // Таблична частина "Послуги" 
        await Проводки.LoadRecords();  // Таблична частина "Проводки" 
        
    }

    protected override void GetValue()
    {
        Елемент.НомерДок = НомерДок.GetText();
                        Елемент.ДатаДок = ДатаДок.Value;
                Елемент.Валюта = Валюта.Pointer;
                Елемент.ЗамовленняКлієнта = ЗамовленняКлієнта.Pointer;
                Елемент.Каса = Каса.Pointer;
                Елемент.Контрагент = Контрагент.Pointer;
                Елемент.Організація = Організація.Pointer;
                Елемент.Підрозділ = Підрозділ.Pointer;
                Елемент.СумаДокументу = СумаДокументу.Value;
                Елемент.ФормаОплати = ПсевдонімиПерелічення.ФормаОплати_FindByName(ФормаОплати.Value);
                Елемент.Договір = Договір.Pointer;
                Елемент.ГосподарськаОперація = ПсевдонімиПерелічення.ГосподарськіОперації_FindByName(ГосподарськаОперація.Value);
                Елемент.Коментар = Коментар.GetText();
                        Елемент.Автор = Автор.Pointer;
                Елемент.Менеджер = Менеджер.Pointer;
                Елемент.ВідобразитиВБухгалтерськомуОбліку = ВідобразитиВБухгалтерськомуОбліку.Active;
                Елемент.Підстава = Підстава.Pointer;
                
    }

    
    /*string КлючовіСловаДляПошуку()
    {
        return $"\n {Валюта.Pointer.Назва} {ЗамовленняКлієнта.Pointer.Назва} {Каса.Pointer.Назва} {Контрагент.Pointer.Назва} {Організація.Pointer.Назва} {Підрозділ.Pointer.Назва} {Договір.Pointer.Назва} {Автор.Pointer.Назва} {Менеджер.Pointer.Назва}"
         + Послуги.КлючовіСловаДляПошуку() + Проводки.КлючовіСловаДляПошуку();
    }*/
    

    #endregion
    
    protected override async Task<bool> Save()
    {
        bool isSaved = false;
        try
        {
            if(await Елемент.Save())
            {
                await Послуги.SaveRecords(); // Таблична частина "Послуги"
                await Проводки.SaveRecords(); // Таблична частина "Проводки"
                
                isSaved = true;
            }
        }
        catch (Exception ex)
        {
            ФункціїДляПовідомлень.ДодатиПовідомлення(Елемент.GetBasis(), Caption, ex);
        }
        return isSaved;
    }

    protected override async Task<bool> SpendTheDocument(bool spendDoc)
    {
        if (spendDoc)
        {
            bool isSpend = await Елемент.SpendTheDocument(Елемент.ДатаДок);
            if (!isSpend) ФункціїДляПовідомлень.ПоказатиПовідомлення(Елемент.UniqueID);
            return isSpend;
        }
        else
        {
            await Елемент.ClearSpendTheDocument();
            return true;
        }
    }

    protected override void ReportSpendTheDocument(UniqueID uniqueID)
    {
        CommonForms_DocumentMovementThroughRegisters.Create(new АктВиконанихРобіт_Pointer(uniqueID));
    }

    protected override async Task InJournal(UniqueID uniqueID)
    {
        await Функції.OpenPageList(uniqueID);
    }
}
    