
/*     
        ПланРахунків_PointerControl.cs
        PointerControl
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

namespace StorageAndTrade;

[GObject.Subclass<A_ПланРахунків_PointerControl>("PlanRakhunkiv_PointerControl")]
public partial class ПланРахунків_PointerControl : A_ПланРахунків_PointerControl
{
    public static ПланРахунків_PointerControl New() => NewWithProperties([]);

    //Відбір
    public List<Where>? WhereList { get; set; }

    protected override async void OpenSelect(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.SetParent(button);
        popover.WidthRequest = 800;
        popover.HeightRequest = 400;
        BeforeClickOpenFunc?.Invoke();

        ПланРахунків_ШвидкийВибір page = ПланРахунків_ШвидкийВибір.New();
        page.WhereList = WhereList; //Відбір
        page.PopoverParent = popover;
        page.DirectoryPointerItem = Pointer.UniqueID;
        page.CallBack_OnSelectPointer = x =>
        {
            Pointer = new(x);
            AfterSelectFunc?.Invoke();
        };

        page.OpenFolder = OpenFolder;
        page.AllowedContentSelection = AllowedContentSelection;

        popover.SetChild(page);
        popover.Show();

        await page.SetValue();
    }
}
