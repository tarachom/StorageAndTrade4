

/*     
        Додаток2ДоПодатковоїНакладної_PointerTablePartCell.cs
        PointerTablePartCell
*/
using Gtk;
using InterfaceGtk4;
using GeneratedCode.Документи;
using AccountingSoftware;

namespace StorageAndTrade;

[GObject.Subclass<PointerTablePartCell>("Dodatok2DoPodatkovoiNakladnoi_PointerTablePartCell")]
public  partial class Додаток2ДоПодатковоїНакладної_PointerTablePartCell : PointerTablePartCell
{
    
    public static Додаток2ДоПодатковоїНакладної_PointerTablePartCell New() => NewWithProperties([]);
    Додаток2ДоПодатковоїНакладної_Pointer pointer = new();
    public Додаток2ДоПодатковоїНакладної_Pointer Pointer
    {
        get => pointer;
        set
        {
            pointer = value;
            Presentation = pointer.Name;
        }
    }

    public async Task GetPresentation() => Presentation = !pointer.IsEmpty() ? await pointer.GetPresentation() : "";

    protected async Task PointerChange(UniqueID? p)
    {
        Pointer = new Додаток2ДоПодатковоїНакладної_Pointer(p ?? new UniqueID());
        await GetPresentation();
        OnSelect?.Invoke();
    }

    protected override async void Select(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.SetParent(button);
        popover.WidthRequest = 800;
        popover.HeightRequest = 400;
        BeforeClickOpenFunc?.Invoke();

        Додаток2ДоПодатковоїНакладної_ШвидкийВибір page = Додаток2ДоПодатковоїНакладної_ШвидкийВибір.New();
        page.PopoverParent = popover;
        page.DocumentPointerItem = pointer.UniqueID;
        page.CallBack_OnSelectPointer = async x => 
        {
            await PointerChange(x);
            AfterSelectFunc?.Invoke();
        };

        popover.SetChild(page);
        popover.Show();

        await page.SetValue();
    }

    protected override async void Clear()
    {
        await PointerChange(null);
        AfterSelectFunc?.Invoke();
        AfterClearFunc?.Invoke();
    }
}
    