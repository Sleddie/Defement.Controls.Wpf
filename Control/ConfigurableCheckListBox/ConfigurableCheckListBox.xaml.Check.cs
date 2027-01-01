#if NETCOREAPP3_0_OR_GREATER
#nullable enable
#endif

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Defement.Controls.Wpf
{
    public partial class ConfigurableCheckListBox
    {
        /// <summary>Gets or sets the checked state of all items in the list box.</summary>
        [Browsable(true)]
        [Category("Data")]
        public bool? IsCheckedAll
        {
            get => (bool?)GetValue(IsCheckedAllProperty);
            set => SetValue(IsCheckedAllProperty, value);
        }

        /// <summary>Gets the source item represented by the selected item in the list box.</summary>
        [Browsable(false)]
        [Category("Data")]
        public
#if NETCOREAPP3_0_OR_GREATER
            object?
#else
            object
#endif
            SelectedItem =>
            (_listBox.SelectedItem as ConfigurableCheckListBoxItem)?.SourceItem;
        
        /// <summary>Gets the source items represented by the checked items in the list box.</summary>
        [Browsable(false)]
        [Category("Data")]
        public
#if NETCOREAPP3_0_OR_GREATER
            IEnumerable<object>?
#else
            IEnumerable<object>
#endif
            SelectedItems
        {
            get
            {
                if (!UseCheckBoxes)
                {
                    return SelectedItem is null
                        ? null
                        : new object[] { SelectedItem };
                }

                return Items.Where(item => item.IsChecked)
                    .Select(item => item.SourceItem);
            }
        }

        private void CheckAllListBoxItems(bool? isChecked)
        {
            if (!IsHandlersEnabled
                || !UseCheckBoxes
                || isChecked is null)
            {
                return;
            }

            IsHandlersEnabled = false;

            foreach (ConfigurableCheckListBoxItem listBoxItem in Items)
            {
                listBoxItem.IsChecked = isChecked.Value;
            }

            IsHandlersEnabled = true;
        }

        private void SetCheckAllBoxState()
        {
            if (!IsHandlersEnabled
                || !UseCheckBoxes)
            {
                return;
            }

            IsHandlersEnabled = false;

            int itemCount = Items.Count();
            int checkedCount = Items.Count(i => i.IsChecked);
            IsCheckedAll = (checkedCount == 0)
                ? false
                : (checkedCount == itemCount)
                    ? true
                    : (bool?)null;

            IsHandlersEnabled = true;
        }

        /// <summary>Triggers when the selected item in the list box changes.</summary>
        [Description("Triggers when the selected item in the list box changes.")]
        public event SelectionChangedEventHandler SelectedItemChanged;

        /// <summary>Triggers when the checked state of any item in the list box changes.</summary>
        [Description("Triggers when the checked state of any item in the list box changes.")]
        public event RoutedEventHandler CheckedItemsChanged;

        /// <summary>Raises the <see cref="SelectedItemChanged"/> event.</summary>
        /// <param name="e">The event data.</param>
        protected virtual void OnSelectedItemChanged(SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SelectedItemChanged?.Invoke(this, e);
        }

        /// <summary>Raises the <see cref="SelectedItemChanged"/> event.</summary>
        /// <param name="e">The event data.</param>
        protected virtual void OnCheckedItemsChanged(RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            CheckedItemsChanged?.Invoke(this, e);
        }
    }
}