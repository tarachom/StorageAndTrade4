/*

Стартова сторінка

*/

using Gtk;
using InterfaceGtk4;
using GeneratedCode;
using AccountingSoftware;

namespace StorageAndTrade;

/// <summary>
/// Стартова сторінка
/// </summary>
[GObject.Subclass<Form>]
partial class PageHome : Form
{
    partial void Initialize()
    {
        {
            ActiveUsersView view = ActiveUsersView.New(Config.Kernel, 800, 300);

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(view);
            Append(hBox);
        }

        {
            LockObjectsView view = LockObjectsView.New(800, 300);

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(view);
            Append(hBox);
        }

        /*
        {
            var floatingPanel = Box.New(Orientation.Vertical, 8);
            floatingPanel.MarginTop = 8;
            floatingPanel.MarginBottom = 8;
            floatingPanel.MarginStart = 8;
            floatingPanel.MarginEnd = 8;
            floatingPanel.Append(Label.New("Плаваючий блок"));
            floatingPanel.Append(Button.NewWithLabel("Кнопка 1"));
            floatingPanel.Append(Номенклатура_PointerControl.New());

            var popover = Popover.New();
            popover.HasArrow = false;               // без стрілки, виглядає як панель/DropDown
            //popover.Position = PositionType.Bottom; // завжди відкривається під кнопкою
            popover.Autohide = false;            // розкоментуйте, якщо НЕ треба закривати при кліку повз
            popover.Child = floatingPanel;

            var btnClose = Button.NewWithLabel("Закрити");
            btnClose.OnClicked += (_, _) => popover.Popdown();
            floatingPanel.Append(btnClose);

            var menuButton = MenuButton.New();
            menuButton.Label = "Панель";
            menuButton.Popover = popover;

            Box hBox = New(Orientation.Horizontal, 0);
            hBox.MarginBottom = 10;
            hBox.Append(menuButton);
            Append(hBox);
        }
        */
    }

    /// <summary>
    /// Новий об'єкт
    /// </summary>
    /// <returns>PageHome</returns>
    public static PageHome New()
    {
        PageHome page = NewWithProperties([]);
        page.NotebookFunc = Program.BasicForm?.NotebookFunc;

        return page;
    }

    public async Task SetValue()
    {
        
    }
}