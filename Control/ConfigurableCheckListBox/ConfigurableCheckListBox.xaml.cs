using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Defement.Controls.Wpf
{
    /// <summary>Represents a configurable list box with optional checkboxes for selecting items.</summary>
    public partial class ConfigurableCheckListBox : UserControl
    {
        /// <summary>Initializes a new instance of the <see cref="ConfigurableCheckListBox"/> class.</summary>
        public ConfigurableCheckListBox()
        {
            IsHandlersEnabled = false;
            InitializeComponent();
            _items = new ObservableCollection<ConfigurableCheckListBoxItem>();
            _listBox.ItemsSource = _items;
            IsHandlersEnabled = true;
        }

        /// <summary>Gets or sets the label displayed for the check-all box.</summary>
        [Browsable(true)]
        [Category("Appearance")]
        public string CheckAllBoxLabel
        {
            get => (string)GetValue(CheckAllBoxLabelProperty);
            set => SetValue(CheckAllBoxLabelProperty, value);
        }

        /// <summary>Gets or sets the direction of the item list in the list box.</summary>
        [Browsable(true)]
        [Category("Appearance")]
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        /// <summary>Gets or sets whether items are displayed with checkboxes.</summary>
        [Browsable(true)]
        [Category("Appearance")]
        public bool UseCheckBoxes
        {
            get => (bool)GetValue(UseCheckBoxesProperty);
            set => SetValue(UseCheckBoxesProperty, value);
        }

        private bool IsHandlersEnabled { get; set; }

        private void SetUseCheckBoxes()
        {
            _checkAllBox.Visibility = UseCheckBoxes
                ? Visibility.Visible
                : Visibility.Collapsed;

            foreach (ConfigurableCheckListBoxItem listBoxItem in Items)
            {
                listBoxItem.CheckBox.Visibility = UseCheckBoxes
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnSelectedItemChanged(e);
        }

        private void CheckAllBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            CheckAllListBoxItems(IsCheckedAll);
            OnCheckedItemsChanged(e);
        }

        private void ListBoxItem_CheckedChanged(object sender, RoutedEventArgs e)
        {
            SetCheckAllBoxState();
            OnCheckedItemsChanged(e);
        }
    }
}