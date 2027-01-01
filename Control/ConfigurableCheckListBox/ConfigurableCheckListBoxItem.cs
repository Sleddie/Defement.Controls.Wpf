using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Defement.Controls.Wpf
{
    public class ConfigurableCheckListBoxItem<TSourceItem> : ListBoxItem
    {
        public ConfigurableCheckListBoxItem(TSourceItem sourceItem)
        {
            SourceItem = sourceItem;

            Item.Orientation = Orientation.Horizontal;

            CheckBox.VerticalContentAlignment = VerticalAlignment.Center;
            Item.Children.Add(CheckBox);

            Label.Padding = new Thickness(2, 0, 4, 0);
            Label.VerticalContentAlignment = VerticalAlignment.Center;
            Label.Content = SourceItem;
            Item.Children.Add(Label);

            Content = Item;
            MouseLeftButtonUp += Item_PreviewMouseLeftButtonUp;
        }

        public TSourceItem SourceItem { get; }

        public bool IsChecked
        {
            get
            {
                if (CheckBox.IsChecked is null)
                    CheckBox.IsChecked = true;

                return CheckBox.IsChecked.Value;
            }
            set => CheckBox.IsChecked = value;
        }

        internal StackPanel Item { get; } = new StackPanel();
        internal CheckBox CheckBox { get; } = new CheckBox();
        internal Label Label { get; } = new Label();

        private void Item_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (e.Handled)
                return;

            IsChecked = !IsChecked;
            e.Handled = true;
        }
    }

    public class ConfigurableCheckListBoxItem
        : ConfigurableCheckListBoxItem<object>
    {
        public ConfigurableCheckListBoxItem(object sourceItem)
            : base(sourceItem) { }
    }
}