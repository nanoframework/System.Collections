// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable

namespace System.Collections.Generic
{
    /// <summary>
    /// Provides a base class for implementations of the <see cref="IComparer{T}"/> interface.
    /// </summary>
    /// <typeparam name="T">The type of objects to compare.</typeparam>
    public abstract class Comparer<T> : IComparer<T>
    {
        private static Comparer<T>? s_default;

        /// <summary>
        /// Gets the default comparer for the type specified by the generic argument.
        /// It uses <see cref="IComparable{T}"/> when the type implements it, otherwise <see cref="IComparable"/>.
        /// </summary>
        public static Comparer<T> Default => s_default ??= CreateDefault();

        private static Comparer<T> CreateDefault()
        {
            // primitive types don't implement IComparable in nanoFramework: use dedicated comparers to avoid boxing on every comparison
            object probe = default(T)!;

            if (probe is int)
            {
                return (Comparer<T>)(object)new Int32Comparer();
            }

            if (probe is uint)
            {
                return (Comparer<T>)(object)new UInt32Comparer();
            }

            if (probe is long)
            {
                return (Comparer<T>)(object)new Int64Comparer();
            }

            if (probe is ulong)
            {
                return (Comparer<T>)(object)new UInt64Comparer();
            }

            if (probe is short)
            {
                return (Comparer<T>)(object)new Int16Comparer();
            }

            if (probe is ushort)
            {
                return (Comparer<T>)(object)new UInt16Comparer();
            }

            if (probe is byte)
            {
                return (Comparer<T>)(object)new ByteComparer();
            }

            if (probe is sbyte)
            {
                return (Comparer<T>)(object)new SByteComparer();
            }

            if (probe is char)
            {
                return (Comparer<T>)(object)new CharComparer();
            }

            if (probe is double)
            {
                return (Comparer<T>)(object)new DoubleComparer();
            }

            if (probe is float)
            {
                return (Comparer<T>)(object)new SingleComparer();
            }

            return new DefaultComparer<T>();
        }

        /// <summary>
        /// Creates a comparer by using the specified comparison.
        /// </summary>
        /// <param name="comparison">The comparison to use.</param>
        /// <returns>The new comparer.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="comparison"/> is <see langword="null"/>.</exception>
        public static Comparer<T> Create(Comparison<T> comparison)
        {
            if (comparison == null)
            {
                throw new ArgumentNullException();
            }

            return new ComparisonComparer<T>(comparison);
        }

        /// <summary>
        /// When overridden in a derived class, performs a comparison of two objects of the same type and returns a value indicating whether one object is less than, equal to, or greater than the other.
        /// </summary>
        /// <param name="x">The first object to compare.</param>
        /// <param name="y">The second object to compare.</param>
        /// <returns>A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>.</returns>
        public abstract int Compare(T x, T y);
    }

    internal sealed class DefaultComparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y)
        {
            if (x == null)
            {
                return y == null ? 0 : -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x is IComparable<T> genericComparable)
            {
                return genericComparable.CompareTo(y);
            }

            if (x is IComparable comparable)
            {
                return comparable.CompareTo(y);
            }

            throw new ArgumentException();
        }
    }

    internal sealed class Int32Comparer : Comparer<int>
    {
        public override int Compare(int x, int y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class UInt32Comparer : Comparer<uint>
    {
        public override int Compare(uint x, uint y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class Int64Comparer : Comparer<long>
    {
        public override int Compare(long x, long y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class UInt64Comparer : Comparer<ulong>
    {
        public override int Compare(ulong x, ulong y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class Int16Comparer : Comparer<short>
    {
        public override int Compare(short x, short y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class UInt16Comparer : Comparer<ushort>
    {
        public override int Compare(ushort x, ushort y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class ByteComparer : Comparer<byte>
    {
        public override int Compare(byte x, byte y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class SByteComparer : Comparer<sbyte>
    {
        public override int Compare(sbyte x, sbyte y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class CharComparer : Comparer<char>
    {
        public override int Compare(char x, char y) => x < y ? -1 : (x > y ? 1 : 0);
    }

    internal sealed class DoubleComparer : Comparer<double>
    {
#pragma warning disable CS1718 // x != x is the NaN check; the CLR evaluates "NaN > value" as true, so only < and == are relied upon
        public override int Compare(double x, double y)
        {
            if (x < y)
            {
                return -1;
            }

            if (x == y)
            {
                return 0;
            }

            // x is greater than y or at least one of them is NaN, which sorts first and is equal to itself
            if (x != x)
            {
                return y != y ? 0 : -1;
            }

            return 1;
        }
#pragma warning restore CS1718
    }

    internal sealed class SingleComparer : Comparer<float>
    {
#pragma warning disable CS1718 // x != x is the NaN check; the CLR evaluates "NaN > value" as true, so only < and == are relied upon
        public override int Compare(float x, float y)
        {
            if (x < y)
            {
                return -1;
            }

            if (x == y)
            {
                return 0;
            }

            // x is greater than y or at least one of them is NaN, which sorts first and is equal to itself
            if (x != x)
            {
                return y != y ? 0 : -1;
            }

            return 1;
        }
#pragma warning restore CS1718
    }

    internal sealed class ComparisonComparer<T> : Comparer<T>
    {
        private readonly Comparison<T> _comparison;

        public ComparisonComparer(Comparison<T> comparison)
        {
            _comparison = comparison;
        }

        public override int Compare(T x, T y) => _comparison(x, y);
    }
}
