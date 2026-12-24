#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace Defement.Controls.Wpf.AdvancedControl
{
    public class AdvancedTabItem : TabItem
    {
        public AdvancedTabItem()
            : base()
        {
            IsHandlersEnabled = false;
            SetDefaultHandlers();
            ResetFlags();
            ParentControl = Parent as AdvancedTabControl;
            IsHandlersEnabled = true;
        }

        [Browsable(false)]
        public
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            AdvancedTabItemWindow?
#else
            AdvancedTabItemWindow
#endif
            ModuleWindow
        { get; private set; }

        [Browsable(false)]
        internal AdvancedTabControl ParentControl { get; set; }

        [Browsable(true)]
        [Category("Appearance")]
        public string HeaderText
        {
            get
            {
                if (Header is ContentControl headerContent)
                    return headerContent.Content.ToString() ?? "";
                else if (Header is TextBlock headerTextBlock)
                    return headerTextBlock.Text.ToString();
                else if (Header is TextBox headerTextBoxHeader)
                    return headerTextBoxHeader.Text.ToString();
                else
                    return Header.ToString() ?? "";
            }
            set
            {
                Header = new Label() { Content = value };
            }
        }

        private bool IsHandlersEnabled { get; set; }
        private bool ToOpenWindow { get; set; }

        private void SetDefaultHandlers()
        {
            PreviewMouseLeftButtonDown += TabItem_PreviewMouseLeftButtonDown;
            MouseLeftButtonUp += TabItem_MouseLeftButtonUp;
            MouseEnter += TabItem_MouseEnter;
            PreviewMouseDown += TabItemOpenWindow_PreviewMouseDown;
            MouseUp += TabItem_MouseUp;
        }

        private void ResetFlags()
        {
            ToOpenWindow = false;
        }

        public void SetToOpenWindow()
        {
            if (ParentControl is null)
                return;

            foreach (AdvancedTabItem tab in ParentControl.Items)
            {
                if (tab is null)
                    continue;

                tab.ToOpenWindow = tab == this;
            }
        }

        public void OpenWindow()
        {
            if (!ToOpenWindow)
                return;

            ToOpenWindow = false;

            if (ParentControl is null
                || !ParentControl.Items.Contains(this))
                return;

            IsHandlersEnabled = false;

            if (ModuleWindow is null)
                ModuleWindow = new AdvancedTabItemWindow(this);

            ModuleWindow.Show();
            IsHandlersEnabled = true;
        }

        private void MouseButtonAction(MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            switch (e.ChangedButton)
            {
                case MouseButton.Middle:
                    OpenWindow();
                    break;
            }
        }

        private void TabItemOpenWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled
                || !(e.ChangedButton is MouseButton.Middle))
                return;

            SetToOpenWindow();
        }

        private void TabItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (ParentControl is null)
                return;

            MouseButtonAction(e);
        }

        private void TabItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ParentControl is null)
                return;

            if (!IsHandlersEnabled)
            {
                ParentControl.HoldingTab = null;
                return;
            }

            if (!ParentControl.Items.Contains(this))
                return;

            ParentControl.HoldingTab = this;
            ParentControl.HoldingTab.Focus();
        }

        private void TabItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled
                || ParentControl is null
                || ParentControl.HoldingTab is null
                || !ParentControl.Items.Contains(this))
                return;

            ParentControl.HoldingTab = null;
        }

        private void TabItem_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsHandlersEnabled
                || ParentControl is null)
                return;

            if (e.LeftButton is MouseButtonState.Released)
            {
                ParentControl.HoldingTab = null;
            }

            if (ParentControl.HoldingTab is null
                || !ParentControl.Items.Contains(this))
                return;

            IsHandlersEnabled = false;
            TabItem holdingTab = ParentControl.HoldingTab;
            int newIndex = ParentControl.Items.IndexOf(this);
            ParentControl.Items.Remove(holdingTab);
            int tabCount = ParentControl.Items.Count;

            if (!ParentControl.Items.Contains(holdingTab))
            {
                if (newIndex >= 0
                    && newIndex < tabCount)
                {
                    ParentControl.Items.Insert(newIndex, holdingTab);
                }
                else if (newIndex >= tabCount)
                {
                    ParentControl.Items.Add(holdingTab);
                }
                else
                {
                    ParentControl.Items.Insert(0, holdingTab);
                }
            }

            holdingTab.Focus();
            ParentControl.Focus();
            IsHandlersEnabled = true;
        }
    }
}