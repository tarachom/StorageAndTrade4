

/*     
        РозміщенняНоменклатуриПоКоміркам_PointerTablePartCell.cs
        PointerTablePartCell
*/
using Gtk;
using InterfaceGtk4;
using GeneratedCode.Документи;
using AccountingSoftware;

namespace StorageAndTrade;

[GObject.Subclass<PointerTablePartCell>("RozmishchenniaNomenklaturyPoKomirkam_PointerTablePartCell")]
public  partial class РозміщенняНоменклатуриПоКоміркам_PointerTablePartCell : PointerTablePartCell
{
    
    public static РозміщенняНоменклатуриПоКоміркам_PointerTablePartCell New() => NewWithProperties([]);
    РозміщенняНоменклатуриПоКоміркам_Pointer pointer = new();
    public РозміщенняНоменклатуриПоКоміркам_Pointer Pointer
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
        Pointer = new РозміщенняНоменклатуриПоКоміркам_Pointer(p ?? new UniqueID());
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

        РозміщенняНоменклатуриПоКоміркам_ШвидкийВибір page = РозміщенняНоменклатуриПоКоміркам_ШвидкийВибір.New();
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
    