

/*     
        ВведенняЗалишків_PointerControl.cs
        PointerControl
*/
using Gtk;
using InterfaceGtk4;
using GeneratedCode.Документи;

namespace StorageAndTrade;

[GObject.Subclass<PointerControl>("VvedenniaZalyshkiv_PointerControl")]
public  partial class ВведенняЗалишків_PointerControl : PointerControl
{
    
    public static ВведенняЗалишків_PointerControl New() => NewWithProperties([]);
    
    event EventHandler<ВведенняЗалишків_Pointer>? PointerChanged;

    partial void Initialize()
    {
        WidthPresentation = 300;
        Caption = $"{ВведенняЗалишків_Const.FULLNAME}:";
        PointerChanged += async (_, pointer) => Presentation = !pointer.IsEmpty() ? await pointer.GetPresentation() : "";
    }

    ВведенняЗалишків_Pointer pointer = new();
    public ВведенняЗалишків_Pointer Pointer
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

        ВведенняЗалишків_ШвидкийВибір page = ВведенняЗалишків_ШвидкийВибір.New();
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
    