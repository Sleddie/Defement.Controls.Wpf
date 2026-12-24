#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace Defement.Controls.Wpf.AdvancedControl
{
    public partial class AdvancedTabItemWindow : Window
    {
        public AdvancedTabItemWindow()
        {
            IsHandlersEnabled = false;
            InitializeComponent();
            IsHandlersEnabled = true;
        }

        [Browsable(false)]
        public
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            AdvancedTabItem?
#else
            AdvancedTabItem
#endif
            TabItem { get; private set; }

        [Browsable(false)]
        internal object InnerContent
        {
            get => Content;
            private set => Content = value;
        }

        private bool IsHandlersEnabled { get; set; }

        public AdvancedTabItemWindow(AdvancedTabItem tabItem)
            : this()
        {
            SetAdvancedTabItem(tabItem);
        }

        public void SetAdvancedTabItem(AdvancedTabItem tabItem)
        {
            IsHandlersEnabled = false;
            TabItem = tabItem;
            Window mainWindow = GetWindow(TabItem.ParentControl);
            Owner = mainWindow;
            Title = TabItem.HeaderText;
            Tag = TabItem.Tag;
            IsHandlersEnabled = true;
        }

        private void UpdateContent()
        {
            if (TabItem is null)
                return;

            IsHandlersEnabled = false;

            if (IsVisible)
            {
                TabItem.ParentControl?.Items.Remove(TabItem);

                if (!(TabItem.Content is null) && InnerContent is null)
                {
                    var content = TabItem.Content;
                    TabItem.Content = null;
                    InnerContent = content;
                }
            }
            else
            {
                if (!(TabItem.ParentControl is null)
                    && !TabItem.ParentControl.Items.Contains(TabItem))
                    TabItem.ParentControl.Items.Add(TabItem);

                if (!(InnerContent is null) && TabItem.Content is null)
                {
                    var content = InnerContent;
                    InnerContent = null;
                    TabItem.Content = content;
                }

                TabItem.Focus();
                TabItem.ParentControl?.Focus();
            }

            IsHandlersEnabled = true;
        }

        private void ModuleWindow_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateContent();
        }

        private void ModuleWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // todo: add ShortcutDictionaryLibrary (doesn't exists) package reference

            if (!IsHandlersEnabled
                || !(sender is Window moduleWindow))
                //    || !(moduleWindow.Owner is IShortcutsOwner))
                return;

            //do
            //{
            //    moduleWindow = moduleWindow.Owner;
            //} while (moduleWindow.Owner is IShortcutsOwner);

            //if (!(moduleWindow is IShortcutsOwner shortcutsOwnerWindow))
            //    return;

            //e.Handled = shortcutsOwnerWindow.CheckShortcut(e.Key, Keyboard.Modifiers);
        }

        private void ModuleWindow_KeyUp(object sender, KeyEventArgs e)
        {
            // todo: add ShortcutDictionaryLibrary (doesn't exists) package reference

            if (!IsHandlersEnabled
                || !(sender is Window moduleWindow))
                //    || !(moduleWindow.Owner is IShortcutsOwner))
                return;

            //do
            //{
            //    moduleWindow = moduleWindow.Owner;
            //} while (moduleWindow.Owner is IShortcutsOwner);

            //if (!(moduleWindow is IShortcutsOwner shortcutsOwnerWindow))
            //    return;

            //shortcutsOwnerWindow.InvokeCurrentShortcut();
        }

        private void ModuleWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!IsHandlersEnabled
                || TabItem is null
                || TabItem.ParentControl is null
                || !(sender is Window moduleWindow))
                return;

            e.Cancel = true;
            Hide();
        }
    }
}