// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// STUDY-PROJECT NOTE: trimmed from the upstream dotnet/runtime source.
// The original also implements a switch-over to a randomized comparer once a
// hash-collision threshold is hit (an anti hash-flooding-attack mitigation
// that lives deep in System.Private.CoreLib). That machinery isn't needed to
// understand how OrderedDictionary itself works, so it's been dropped here;
// equality/hashing behavior for the supported comparers is unchanged.

using System.Diagnostics;

namespace System.Collections.Generic
{
    public class NonRandomizedStringEqualityComparer : IEqualityComparer<string?>
    {
        private static readonly NonRandomizedStringEqualityComparer WrappedAroundDefaultComparer = new(EqualityComparer<string?>.Default);
        private static readonly NonRandomizedStringEqualityComparer WrappedAroundStringComparerOrdinal = new(StringComparer.Ordinal);
        private static readonly NonRandomizedStringEqualityComparer WrappedAroundStringComparerOrdinalIgnoreCase = new(StringComparer.OrdinalIgnoreCase, StringComparison.OrdinalIgnoreCase);

        private readonly IEqualityComparer<string?> _underlyingComparer;
        private readonly StringComparison _comparison;

        private NonRandomizedStringEqualityComparer(IEqualityComparer<string?> underlyingComparer, StringComparison comparison = StringComparison.Ordinal)
        {
            Debug.Assert(underlyingComparer != null);
            _underlyingComparer = underlyingComparer;
            _comparison = comparison;
        }

        public virtual bool Equals(string? x, string? y) => string.Equals(x, y, _comparison);

        public virtual int GetHashCode(string? obj) => obj is null ? 0 : string.GetHashCode(obj, _comparison);

        public virtual IEqualityComparer<string?> GetUnderlyingEqualityComparer() => _underlyingComparer;

        public static IEqualityComparer<string>? GetStringComparer(object comparer)
        {
            // Special-case EqualityComparer<string>.Default, StringComparer.Ordinal, and StringComparer.OrdinalIgnoreCase.
            if (ReferenceEquals(comparer, EqualityComparer<string>.Default))
            {
                return WrappedAroundDefaultComparer;
            }

            if (ReferenceEquals(comparer, StringComparer.Ordinal))
            {
                return WrappedAroundStringComparerOrdinal;
            }

            if (ReferenceEquals(comparer, StringComparer.OrdinalIgnoreCase))
            {
                return WrappedAroundStringComparerOrdinalIgnoreCase;
            }

            return null;
        }
    }
}
