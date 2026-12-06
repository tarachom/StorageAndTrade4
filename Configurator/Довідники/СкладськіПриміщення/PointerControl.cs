
/*     
        СкладськіПриміщення_PointerControl.cs
        PointerControl
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

namespace StorageAndTrade;

[GObject.Subclass<PointerControl>("SkladskiPrymishchennia_PointerControl")]
public partial class СкладськіПриміщення_PointerControl : PointerControl
{
    public static СкладськіПриміщення_PointerControl New() => NewWithProperties([]);

    event EventHandler<СкладськіПриміщення_Pointer>? PointerChanged;

    partial void Initialize()
    {
        WidthPresentation = 300;
        Caption = $"{СкладськіПриміщення_Const.FULLNAME}:";
        PointerChanged += async (_, pointer) => Presentation = !pointer.IsEmpty() ? await pointer.GetPresentation() : "";
    }

    СкладськіПриміщення_Pointer pointer = new();
    public СкладськіПриміщення_Pointer Pointer
    {
        get => pointer;
        set
        {
            pointer = value;
            PointerChanged?.Invoke(null, pointer);
        }
    }

    
    public Склади_Pointer Власник { get; set; } = new Склади_Pointer();
    

    protected override async void OpenSelect(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.SetParent(button);
        popover.WidthRequest = 800;
        popover.HeightRequest = 400;
        BeforeClickOpenFunc?.Invoke();

        СкладськіПриміщення_ШвидкийВибір page = СкладськіПриміщення_ШвидкийВибір.New();
        page.PopoverParent = popover;
        page.DirectoryPointerItem = Pointer.UniqueID;
        page.CallBack_OnSelectPointer = x =>
        {
            Pointer = new(x);
            AfterSelectFunc?.Invoke();
        };
        
        page.Власник.Pointer = Власник;
        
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
    