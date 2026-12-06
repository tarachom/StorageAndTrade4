
/*     
        Склади_Папки_PointerControl.cs
        PointerControl
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

namespace StorageAndTrade;

[GObject.Subclass<PointerControl>("Sklady_Papky_PointerControl")]
public partial class Склади_Папки_PointerControl : PointerControl
{
    public static Склади_Папки_PointerControl New() => NewWithProperties([]);

    event EventHandler<Склади_Папки_Pointer>? PointerChanged;

    partial void Initialize()
    {
        WidthPresentation = 300;
        Caption = $"{Склади_Папки_Const.FULLNAME}:";
        PointerChanged += async (_, pointer) => Presentation = !pointer.IsEmpty() ? await pointer.GetPresentation() : "";
    }

    Склади_Папки_Pointer pointer = new();
    public Склади_Папки_Pointer Pointer
    {
        get => pointer;
        set
        {
            pointer = value;
            PointerChanged?.Invoke(null, pointer);
        }
    }

    
    /// <summary>
    /// Відкрита папка. Використовується при загрузці дерева щоб приховати вітку
    /// </summary>
    public UniqueID? OpenFolder { get; set; } = null;

    /// <summary>
    /// Дозволений тип вмісту для ієрархічних довідників
    /// </summary>
    public ConfigurationDirectories.HierarchicalContentType? AllowedContentSelection { get; set; } = null;
    

    protected override async void OpenSelect(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.SetParent(button);
        popover.WidthRequest = 800;
        popover.HeightRequest = 400;
        BeforeClickOpenFunc?.Invoke();

        Склади_Папки_ШвидкийВибір page = Склади_Папки_ШвидкийВибір.New();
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

    protected override void OnClear(Button button, EventArgs args)
    {
        Pointer = new();
        AfterSelectFunc?.Invoke();
        AfterClearFunc?.Invoke();
    }
}
    