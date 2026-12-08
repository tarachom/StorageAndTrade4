

/*     
        РозміщенняНоменклатуриПоКоміркам_PointerControl.cs
        PointerControl
*/
using Gtk;
using InterfaceGtk4;
using GeneratedCode.Документи;

namespace StorageAndTrade;

[GObject.Subclass<PointerControl>("RozmishchenniaNomenklaturyPoKomirkam_PointerControl")]
public  partial class РозміщенняНоменклатуриПоКоміркам_PointerControl : PointerControl
{
    
    public static РозміщенняНоменклатуриПоКоміркам_PointerControl New() => NewWithProperties([]);
    
    event EventHandler<РозміщенняНоменклатуриПоКоміркам_Pointer>? PointerChanged;

    partial void Initialize()
    {
        WidthPresentation = 300;
        Caption = $"{РозміщенняНоменклатуриПоКоміркам_Const.FULLNAME}:";
        PointerChanged += async (_, pointer) => Presentation = !pointer.IsEmpty() ? await pointer.GetPresentation() : "";
    }

    РозміщенняНоменклатуриПоКоміркам_Pointer pointer = new();
    public РозміщенняНоменклатуриПоКоміркам_Pointer Pointer
    {
        get => pointer;
        set
        {
            pointer = value;
            PointerChanged?.Invoke(null, pointer);
        }
    }

    protected override async void OpenSelect(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.SetParent(button);
        popover.WidthRequest = 800;
        popover.HeightRequest = 400;
        BeforeClickOpenFunc?.Invoke();

        РозміщенняНоменклатуриПоКоміркам_ШвидкийВибір page = РозміщенняНоменклатуриПоКоміркам_ШвидкийВибір.New();
        page.PopoverParent = popover;
        page.DocumentPointerItem = Pointer.UniqueID;
        page.CallBack_OnSelectPointer = x =>
        {
            Pointer = new(x);
            AfterSelectFunc?.Invoke();
        };

        popover.SetChild(page);
        popover.Show();

        await page.SetValue();
    }

    protected override void OnClear(Button button, EventArgs args)
    {
        Pointer = new();
        AfterSelectFunc?.Invoke();
        AfterClearFunc?.Invoke();
    }
}
    