
/*      
        НоменклатураВнутрішня.cs
        Список

      
//Приклад

using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.НоменклатураВнутрішня_Записи;
using Функції = StorageAndTrade.НоменклатураВнутрішня_Функції;

namespace StorageAndTrade;

[GObject.Subclass<A_НоменклатураВнутрішня_Список>("NomenklaturaVnutrishnia_List")]
public partial class НоменклатураВнутрішня_Список : A_НоменклатураВнутрішня_Список
{
    partial void Initialize() { }

    public static НоменклатураВнутрішня_Список New()
    {
        НоменклатураВнутрішня_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
    }
}
        
*/

using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.НоменклатураВнутрішня_Записи;
using Функції = StorageAndTrade.НоменклатураВнутрішня_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormJournalFull>("A_NomenklaturaVnutrishnia_List")]
public abstract partial class A_НоменклатураВнутрішня_Список : DirectoryFormJournalFull
{
    
    
    partial void Initialize()
    {
        TypeName = НоменклатураВнутрішня_Const.POINTER;
        ТабличнийСписок.AddColumn(this);
        SetPagesSettings(50);

        
    }
    
    public override async Task LoadRecords()
    {
        await ТабличнийСписок.LoadRecords(this);
    }
    
    public override async Task UpdateRecords()
    {
        await ТабличнийСписок.UpdateRecords(this);
    }

    protected override async void SetSearch(string searchText)
    {
        WhereList = Функції.Відбори(searchText);
    }

    protected override void FillFilter(FilterControl filterControl)
    {
        ТабличнийСписок.CreateFilter(this);
    }

    protected override async Task OpenPageElement(bool IsNew, UniqueID? uniqueID = null)
    {
        await Функції.OpenPageElement(IsNew, uniqueID, CallBack_LoadRecords, CallBack_OnSelectPointer);
    }

    protected override async Task SetDeletionLabel(UniqueID uniqueID)
    {
        await Функції.SetDeletionLabel(uniqueID);
    }

    protected override async Task<UniqueID?> Copy(UniqueID uniqueID)
    {
        return await Функції.Copy(uniqueID);
    }
}
    