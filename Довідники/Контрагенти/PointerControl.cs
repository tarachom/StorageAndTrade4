
/*     
        Контрагенти_PointerControl.cs
        PointerControl
*/

using Gtk;
using InterfaceGtk4;
using AccountingSoftware;
using GeneratedCode.Довідники;
using GeneratedCode.Перелічення;

namespace StorageAndTrade;

[GObject.Subclass<A_Контрагенти_PointerControl>("Kontrahenty_PointerControl")]
public partial class Контрагенти_PointerControl : A_Контрагенти_PointerControl
{
    public static Контрагенти_PointerControl New() => NewWithProperties([]);

    public async Task ПривязкаДоДоговору(ДоговориКонтрагентів_PointerControl Договір)
    {
        if (Договір.Pointer.IsEmpty())
        {
            ДоговориКонтрагентів_Pointer? договірКонтрагента = await ФункціїДляДокументів.ОсновнийДоговірДляКонтрагента(Pointer, ТипДоговорів.ЗПостачальниками);
            if (договірКонтрагента != null) Договір.Pointer = договірКонтрагента;
        }
        else
        {
            if (Pointer.IsEmpty())
                Договір.Pointer = new ДоговориКонтрагентів_Pointer();
            else
            {
                //Перевірити чи змінився контрагент
                ДоговориКонтрагентів_Object? обєкт = await Договір.Pointer.GetDirectoryObject();
                if (обєкт != null)
                    if (обєкт.Контрагент != Pointer)
                    {
                        Договір.Pointer = new ДоговориКонтрагентів_Pointer();
                        AfterSelectFunc?.Invoke();
                    }
            }
        }
    }
}
    