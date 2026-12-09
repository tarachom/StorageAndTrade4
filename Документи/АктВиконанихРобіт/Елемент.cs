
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
        CreateField(HBoxTop, null, ВідобразитиВБухгалтерськомуОбліку);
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

        //ГосподарськаОперація (перезаповнення)
        {
            ГосподарськаОперація.AllowEmpty = false;
            ГосподарськаОперація.Fill(ПсевдонімиПерелічення.ГосподарськіОперації_List()
                .Where(x => x.Value == ГосподарськіОперації.РеалізаціяКлієнту)
                .ToDictionary(x => x.Value.ToString(), x => x.Name));
        }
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

    void CreateTopStart(Box vBox)
    {
        //Організація
        CreateField(vBox, null, Організація);

        //Контрагент
        CreateField(vBox, null, Контрагент);
        Контрагент.AfterSelectFunc = async () => await Контрагент.ПривязкаДоДоговору(Договір);

        //Договір
        CreateField(vBox, null, Договір);
        Договір.BeforeClickOpenFunc = () => Договір.Власник = Контрагент.Pointer;
    }

    void CreateTopEnd(Box vBox)
    {
        //Каса
        CreateField(vBox, null, Каса);

        //Валюта
        CreateField(vBox, null, Валюта);
    }

    void CreateBottomStart(Box vBox)
    {
        //ГосподарськаОперація
        CreateField(vBox, "Господарська операція:", ГосподарськаОперація);

        //Підрозділ
        CreateField(vBox, null, Підрозділ);

        //Автор
        CreateField(vBox, null, Автор);
    }

    void CreateBottomEnd(Box vBox)
    {
        //ФормаОплати
        CreateField(vBox, "Форма оплати:", ФормаОплати);

        //Підстава
        CreateField(vBox, null, Підстава);

        //Менеджер
        CreateField(vBox, null, Менеджер);
    }

    #endregion

    public override async Task AssignValueStart()
    {
        if (IsNew)
        {
            Елемент.Організація = await ЗначенняТипові.ОсновнаОрганізація();
            Елемент.Валюта = await ЗначенняТипові.ОсновнаВалюта();
            Елемент.Каса = await ЗначенняТипові.ОсновнаКаса();
            Елемент.Контрагент = await ЗначенняТипові.ОсновнийПостачальник();
            Елемент.Підрозділ = await ЗначенняТипові.ОсновнийПідрозділ();
        }
    }

    public override async Task AssignValueEnd()
    {
        if (IsNew)
        {
            //Основний договір
            Контрагент.AfterSelectFunc?.Invoke();
        }
    }

    public override void GetValueEnd()
    {
        Елемент.СумаДокументу = Послуги.СумаДокументу();
    }
}