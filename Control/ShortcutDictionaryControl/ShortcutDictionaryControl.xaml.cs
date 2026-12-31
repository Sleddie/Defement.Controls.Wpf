#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

using Defement.Shortcuts;
using System.Windows.Controls;

namespace Defement.Controls.Wpf
{
    /// <summary>Represents a control that expose shortcuts of the app.</summary>
    public partial class ShortcutDictionaryControl : UserControl
    {
        private ShortcutDictionary _dictionary;

        /// <summary>Initializes the control.</summary>
        public ShortcutDictionaryControl()
        {
            InitializeComponent();
        }

        /// <summary>Gets and sets the key shortcuts as dictionary.</summary>
        public
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            ShortcutDictionary?
#else
            ShortcutDictionary
#endif
            Dictionary
        {
            get => _dictionary;
            set
            {
                _dictionary = value;
                _shortcutDictionaryListView.ItemsSource = _dictionary?.Values;
            }
        }
    }
}