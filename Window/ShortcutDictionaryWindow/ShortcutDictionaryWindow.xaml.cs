using Defement.Shortcuts;
using System.Windows;

namespace Defement.Controls.Wpf
{
    /// <summary>Represents a windowed container for <see cref="ShortcutDictionaryControl"/>.</summary>
    public partial class ShortcutDictionaryWindow : Window
    {
        public ShortcutDictionaryWindow(ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryControl.Dictionary = shortcuts;
        }
    }
}