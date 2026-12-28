using Defement.Shortcuts;
using System.Windows;

namespace Defement.Controls.Wpf.DialogWindow
{
    public partial class ShortcutDictionaryWindow : Window
    {
        public ShortcutDictionaryWindow(ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryControl.Dictionary = shortcuts;
        }
    }
}
