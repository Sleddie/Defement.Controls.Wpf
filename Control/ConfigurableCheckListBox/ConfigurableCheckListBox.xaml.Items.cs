#if NETCOREAPP3_0_OR_GREATER
#nullable enable
#endif

using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Defement.Controls.Wpf
{
    public partial class ConfigurableCheckListBox
    {
        private IEnumerable _itemsSource;
        private readonly ObservableCollection<ConfigurableCheckListBoxItem> _items;

        /// <summary>Gets or sets a source collection of items.</summary>
        [Browsable(true)]
        [Category("Data")]
        public
#if NETCOREAPP3_0_OR_GREATER
            IEnumerable?
#else
            IEnumerable
#endif
            ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        /// <summary>Gets the <see cref="ConfigurableCheckListBoxItem"/> elements of the control.</summary>
        [Browsable(false)]
        [Category("Data")]
        public ReadOnlyCollection<ConfigurableCheckListBoxItem> Items =>
            new ReadOnlyCollection<ConfigurableCheckListBoxItem>(_items);

        /// <summary>Updates the items collection source.</summary>
        /// <param name="newSource">New source of the items.</param>
        /// <param name="defaultIsChecked">The default state of checkbox of the items.</param>
        /// <param name="clear">The flag indicating whether to clear current items before updating the source.</param>
        /// <param name="equals">The function to compare source items.</param>
        public void UpdateItemsSource(
#if NETCOREAPP3_0_OR_GREATER
            IEnumerable?
#else
            IEnumerable
#endif
            newSource,
            bool defaultIsChecked,
            bool clear,
#if NETCOREAPP3_0_OR_GREATER
            SourceItemEquals<object>?
#else
            SourceItemEquals<object>
#endif
            equals = null)
        {
            _itemsSource = newSource;

            if (newSource is null)
            {
                ClearItems();
                return;
            }

            IEnumerable<object> objectsSource = newSource.Cast<object>();
            bool isEmpty = !objectsSource.Any();

            if (clear || isEmpty)
                ClearItems();

            if (isEmpty)
                return;

            if (clear)
            {
                foreach (object itemNewSource in objectsSource)
                {
                    AddItemFromSource(
                        itemNewSource,
                        defaultIsChecked: defaultIsChecked);
                }
            }
            else
            {
                if (equals is null)
                    equals = (s, t) => s?.ToString() == t?.ToString();

                int insertIndex = 0;

                foreach (object itemNewSource in objectsSource)
                {
                    var foundItem = _items
                        .FirstOrDefault(t => equals(itemNewSource, t.SourceItem));

                    if (!(foundItem is null))
                    {
                        insertIndex = _items.IndexOf(foundItem) + 1;
                        continue;
                    }

                    foundItem = NewItemFromSource(
                        itemNewSource,
                        defaultIsChecked: defaultIsChecked);
                    _items.Insert(insertIndex, foundItem);
                    insertIndex++;
                }

                var itemsToRemove = GetItemsToRemove(objectsSource, equals);

                if (!(itemsToRemove is null) && itemsToRemove.Count != 0)
                {
                    foreach (var itemToRemove in itemsToRemove)
                    {
                        _items.Remove(itemToRemove);
                    }
                }
            }

            SetUseCheckBoxes();
            SetCheckAllBoxState();
        }

        /// <summary>Updates the items collection source preserving existing items.</summary>
        /// <param name="newSource">New source of the items.</param>
        /// <param name="defaultIsChecked">The default state of checkbox of the items.</param>
        public void UpdateItemsSource(
#if NETCOREAPP3_0_OR_GREATER
            IEnumerable?
#else
            IEnumerable
#endif
            newSource,
            bool defaultIsChecked = false) =>
            UpdateItemsSource(newSource, defaultIsChecked, false);

        /// <summary>Updates the items collection source clearing current items before.</summary>
        /// <param name="newSource">New source of the items.</param>
        /// <param name="defaultIsChecked">The default state of checkbox of the items.</param>
        public void SetNewItemsSource(
#if NETCOREAPP3_0_OR_GREATER
            IEnumerable?
#else
            IEnumerable
#endif
            newSource,
            bool defaultIsChecked = false) =>
            UpdateItemsSource(newSource, defaultIsChecked, true);

        private void ClearItems() => _items.Clear();

        private ConfigurableCheckListBoxItem NewItemFromSource(
            object sourceItem,
            bool defaultIsChecked = false)
        {
            var listBoxItem = new ConfigurableCheckListBoxItem(sourceItem);
            listBoxItem.CheckBox.Checked += ListBoxItem_CheckedChanged;
            listBoxItem.CheckBox.Unchecked += ListBoxItem_CheckedChanged;
            listBoxItem.IsChecked = defaultIsChecked;
            return listBoxItem;
        }

        private void AddItemFromSource(
            object sourceItem,
            bool defaultIsChecked = false) =>
            _items.Add(NewItemFromSource(
                sourceItem,
                defaultIsChecked: defaultIsChecked));

        private ICollection<ConfigurableCheckListBoxItem> GetItemsToRemove(
            IEnumerable<object> source,
            SourceItemEquals<object> equals)
        {
            var comparer = new CustomCheckListBoxItemComparer<object>(equals);
#if NET6_0_OR_GREATER
            return _items.ExceptBy(
                source,
                t => t.SourceItem,
                comparer)
                .ToList();
#else
            var set = new HashSet<object>(source, comparer);
            var itemsToRemove = new List<ConfigurableCheckListBoxItem>();

            foreach (ConfigurableCheckListBoxItem item in _items)
            {
                if (set.Add(item.SourceItem))
                {
                    itemsToRemove.Add(item);
                }
            }

            return itemsToRemove;
#endif
        }
    }
}