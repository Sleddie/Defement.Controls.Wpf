using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace Defement.Controls.Wpf
{
    public partial class ConfigurableCheckListBox
    {
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(ConfigurableCheckListBox),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public static readonly DependencyProperty CheckAllBoxLabelProperty =
            DependencyProperty.Register(
                nameof(CheckAllBoxLabel),
                typeof(string),
                typeof(ConfigurableCheckListBox),
                new PropertyMetadata("Check all"));

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(ConfigurableCheckListBox),
                new PropertyMetadata(Orientation.Vertical));

        public static readonly DependencyProperty UseCheckBoxesProperty =
            DependencyProperty.Register(
                nameof(UseCheckBoxes),
                typeof(bool),
                typeof(ConfigurableCheckListBox),
                new PropertyMetadata(false, OnUseCheckBoxesChanged));

        public static readonly DependencyProperty IsCheckedAllProperty =
            DependencyProperty.Register(
                nameof(IsCheckedAll),
                typeof(bool?),
                typeof(ConfigurableCheckListBox),
                new PropertyMetadata(false));

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
            (d as ConfigurableCheckListBox)?.UpdateItemsSource(e.NewValue as IEnumerable, false, false);

        private static void OnUseCheckBoxesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
            (d as ConfigurableCheckListBox)?.SetUseCheckBoxes();
    }
}