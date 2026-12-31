using Defement.Shortcuts;
using System;

namespace Defement.Controls.Wpf.AdvancedControl
{
    public partial class AdvancedTabControl : IShortcutsOwner
    {
        private ShortcutsOwner _shortcutsOwner;

        private ShortcutsOwner ShortcutsOwnerInstance
        {
            get
            {
                if (_shortcutsOwner is null)
                    _shortcutsOwner = new ShortcutsOwner(CreateShortcuts());

                return _shortcutsOwner;
            }
        }

        /// <inheritdoc/>
        public ShortcutDictionary GetShortcuts() =>
            ShortcutsOwnerInstance.GetShortcuts();

        /// <inheritdoc/>
        public bool CheckKeyShortcut(InputKey key, InputModifierKey modifiers) =>
            ShortcutsOwnerInstance.CheckKeyShortcut(key, modifiers);

        /// <inheritdoc/>
        public bool CheckKeyShortcut(InputKeyShortcut keyShortcut) =>
            ShortcutsOwnerInstance.CheckKeyShortcut(keyShortcut);

        /// <inheritdoc/>
        public void InvokeCurrentKeyShortcut() =>
            ShortcutsOwnerInstance.InvokeCurrentKeyShortcut();

        /// <inheritdoc/>
        public bool InvokeKeyShortcut(InputKey key, InputModifierKey modifiers) =>
            ShortcutsOwnerInstance.InvokeKeyShortcut(key, modifiers);

        /// <inheritdoc/>
        public bool InvokeKeyShortcut(InputKeyShortcut keyShortcut)=>
            ShortcutsOwnerInstance.InvokeKeyShortcut(keyShortcut);

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts = new ShortcutDictionary();

            foreach (ShortcutInfo shortcutInfo in GetTabSwitchShortcuts())
            {
                shortcuts.Add(shortcutInfo);
            }

            foreach (ShortcutInfo shortcutInfo in GetTabSwitchByIndexShortcuts())
            {
                shortcuts.Add(shortcutInfo);
            }

            foreach (ShortcutInfo shortcutInfo in GetTabOpenWindowByIndexShortcuts())
            {
                shortcuts.Add(shortcutInfo);
            }

            return shortcuts;
        }

        private ShortcutDictionary GetTabSwitchShortcuts()
        {
            ShortcutInfo nextTabSwitchShortcut = new ShortcutInfo(
                "NextTabSwitch",
                "Переключение на следующую вкладку",
                new InputKeyShortcut(InputKey.Tab, InputModifierKey.Control));
            nextTabSwitchShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(true, s, e);

            ShortcutInfo previousTabSwitchShortcut = new ShortcutInfo(
                "PreviousTabSwitch",
                "Переключение на предыдущую вкладку",
                new InputKeyShortcut(InputKey.Tab, InputModifierKey.Control | InputModifierKey.Shift));
            previousTabSwitchShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(false, s, e);

            ShortcutDictionary tabSwitchShortcuts = new ShortcutDictionary
            {
                nextTabSwitchShortcut,
                previousTabSwitchShortcut
            };
            return tabSwitchShortcuts;
        }

        private ShortcutDictionary GetTabSwitchByIndexShortcuts()
        {
            ShortcutDictionary tabSwitchByIndexShortcuts = new ShortcutDictionary();

            for (int keyIndex = 1; keyIndex <= 10; keyIndex++)
            {
                int tabIndex = keyIndex - 1;
                InputKey key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabSwitchbyIndexShortcut = new ShortcutInfo(
                    $"Tab{keyIndex}Switch",
                    $"Переключение на вкладку №{keyIndex}",
                    new InputKeyShortcut(key, InputModifierKey.Control));
                tabSwitchbyIndexShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(tabIndex, s, e);
                tabSwitchByIndexShortcuts.Add(tabSwitchbyIndexShortcut);
            }

            return tabSwitchByIndexShortcuts;
        }

        private ShortcutDictionary GetTabOpenWindowByIndexShortcuts()
        {
            ShortcutDictionary tabOpenWindowByIndexShortcuts = new ShortcutDictionary();

            for (int keyIndex = 1; keyIndex <= 10; keyIndex++)
            {
                int tabIndex = keyIndex - 1;
                InputKey key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabOpenWindowByIndexShortcut = new ShortcutInfo(
                    $"Tab{keyIndex}OpenWindow",
                    $"Открытие вкладки №{keyIndex} в окне",
                    new InputKeyShortcut(key, InputModifierKey.Control | InputModifierKey.Alt));
                tabOpenWindowByIndexShortcut.Invoked += (s, e) => TabOpenWindowShortcut_Invoked(tabIndex, s, e);
                tabOpenWindowByIndexShortcuts.Add(tabOpenWindowByIndexShortcut);
            }

            return tabOpenWindowByIndexShortcuts;
        }

        private int DigitKeyToIndex(InputKey digitKey)
        {
            if (digitKey < InputKey.D0 || digitKey > InputKey.D9)
                throw new NotSupportedException();

            int digitMod = digitKey - InputKey.D0;
            int index = digitMod > 0 ? digitMod : digitMod + 10;
            return index;
        }

        private InputKey IndexToDigitKey(int index)
        {
            if (index < 0 || index > 10)
                throw new NotSupportedException();

            if (index == 10)
                index = 0;

            InputKey digitKey = InputKey.D0 + index;
            return digitKey;
        }

        private void TabSwitchShortcut_Invoked(bool toNext, object sender, ShortcutInvokedEventArgs e)
        {
            SwitchTab(toNext);
        }

        private void TabSwitchShortcut_Invoked(int tabIndex, object sender, ShortcutInvokedEventArgs e)
        {
            SwitchTab(tabIndex);
        }

        private void TabOpenWindowShortcut_Invoked(int tabIndex, object sender, ShortcutInvokedEventArgs e)
        {
            OpenTabInWindow(tabIndex);
        }
    }
}