using System.Windows.Input;

namespace Defement.Shortcuts
{
    /// <summary>Provides extension methods to convert System.Windows.Input types values
    /// to Defement.Shortcuts types values.</summary>
    public static class WinKeyToInputKeyConverter
    {
        /// <summary>Converts WPF key (System.Windows.Input.<see cref="Key"/>)
        /// to Defement.Shortcuts.<see cref="InputKey"/> value.</summary>
        /// <param name="windowsKey">The System.Windows.Input.<see cref="Key"/> value.</param>
        /// <returns>The Defement.Shortcuts.<see cref="InputKey"/> value.</returns>
        public static InputKey ToInputKey(this Key windowsKey) =>
            (InputKey)(int)windowsKey;

        /// <summary>Converts WPF modifier keys combination (System.Windows.Input.<see cref="ModifierKeys"/>)
        /// to Defement.Shortcuts.<see cref="InputModifierKey"/> value.</summary>
        /// <param name="windowsModifierKeys">The System.Windows.Input.<see cref="ModifierKeys"/> value.</param>
        /// <returns>The Defement.Shortcuts.<see cref="InputModifierKey"/> value.</returns>
        public static InputModifierKey ToInputModifierKey(this ModifierKeys windowsModifierKeys)
        {
            InputModifierKey modifierKeys = InputModifierKey.None;

            if (windowsModifierKeys.HasFlag(ModifierKeys.Control))
            {
                modifierKeys |= InputModifierKey.Control;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Shift))
            {
                modifierKeys |= InputModifierKey.Shift;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Alt))
            {
                modifierKeys |= InputModifierKey.Alt;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Windows))
            {
                modifierKeys |= InputModifierKey.OsKey;
            }

            return modifierKeys;
        }
    }
}