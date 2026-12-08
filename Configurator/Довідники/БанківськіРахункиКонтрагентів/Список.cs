
/*      
        БанківськіРахункиКонтрагентів.cs
        Список

        
*/

using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;

using ТабличнийСписок = GeneratedCode.Довідники.ТабличніСписки.БанківськіРахункиКонтрагентів_Записи;
using Функції = StorageAndTrade.БанківськіРахункиКонтрагентів_Функції;

namespace StorageAndTrade;

[GObject.Subclass<DirectoryFormJournalFull>("BankivskiRakhunkyKontrahentiv_List")]
public  partial class БанківськіРахункиКонтрагентів_Список : DirectoryFormJournalFull
{
    
    
    partial void Initialize()
    {
        TypeName = БанківськіРахункиКонтрагентів_Const.POINTER;
        ТабличнийСписок.AddColumn(this);
        SetPagesSettings(50);

        
    }
    
    public static БанківськіРахункиКонтрагентів_Список New()
    {
        БанківськіРахункиКонтрагентів_Список list = NewWithProperties([]);
        list.NotebookFunc = Program.BasicForm?.NotebookFunc;
        return list;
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
    