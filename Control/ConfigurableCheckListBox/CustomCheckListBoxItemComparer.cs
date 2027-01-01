using System.Collections.Generic;

namespace Defement.Controls.Wpf
{
    public delegate bool SourceItemEquals<TSourceItem>(TSourceItem first, TSourceItem second);

    public class CustomCheckListBoxItemComparer<TSourceItem> : IEqualityComparer<TSourceItem>
    {
        private SourceItemEquals<TSourceItem> _equals;

        public CustomCheckListBoxItemComparer(SourceItemEquals<TSourceItem> equals)
        {
            _equals = equals;
        }

        public bool Equals(TSourceItem x, TSourceItem y) =>
            x != null && y != null
            ? _equals(x, y)
            : x == null && y == null;

        public int GetHashCode(
#if NETCOREAPP3_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
# endif
            TSourceItem obj) => obj.GetHashCode();
    }
}