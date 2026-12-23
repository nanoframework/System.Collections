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
        /// Primitive types, <see cref="bool"/> and enums, which don't implement these interfaces in nanoFramework, are compared by value.
        /// For <see cref="Nullable{T}"/>, null is less than any value and values are compared with the default comparer of the underlying type.
        /// </summary>
        public static Comparer<T> Default => s_default ??= CreateDefault();

        private static Comparer<T> CreateEnumComparer(int kind)
        {
            switch (kind)
            {
                case ComparisonHelper.KindInt32:
                    return new EnumInt32Comparer<T>();

                case ComparisonHelper.KindUInt32:
                    return new EnumUInt32Comparer<T>();

                case ComparisonHelper.KindInt64:
                    return new EnumInt64Comparer<T>();

                case ComparisonHelper.KindUInt64:
                    return new EnumUInt64Comparer<T>();

                case ComparisonHelper.KindInt16:
                    return new EnumInt16Comparer<T>();

                case ComparisonHelper.KindUInt16:
                    return new EnumUInt16Comparer<T>();

                case ComparisonHelper.KindByte:
                    return new EnumByteComparer<T>();

                case ComparisonHelper.KindSByte:
                    return new EnumSByteComparer<T>();

                default:
                    return new DefaultComparer<T>();
            }
        }

        private static Comparer<T> CreateDefault()
        {
            // primitive types don't implement IComparable in nanoFramework: use dedicated comparers to avoid boxing on every comparison
            object probe = default(T)!;

            if (probe is Enum)
            {
                return CreateEnumComparer(ComparisonHelper.KindOf(probe));
            }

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

            if (probe == null)
            {
                Comparer<T>? nullableComparer = CreateNullableComparer();

                if (nullableComparer != null)
                {
                    return nullableComparer;
                }
            }

            return new DefaultComparer<T>();
        }

        private static Comparer<T>? CreateNullableComparer()
        {
            Type? underlyingType = Nullable.GetUnderlyingType(typeof(T));

            if (underlyingType == null)
            {
                return null;
            }

            // a boxed S? is a boxed S, which doesn't implement IComparable<S?>: compare the values with the comparer of S,
            // only known at run time
            Type comparerType = typeof(NullableComparer<>).MakeGenericType(underlyingType);

            return (Comparer<T>)comparerType.GetConstructor(new Type[0]).Invoke(null);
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
            object a = x!;
            object b = y!;

            if (a == b)
            {
                return 0;
            }

            if (a == null)
            {
                return -1;
            }

            if (b == null)
            {
                return 1;
            }

            if (x is IComparable<T> genericComparable)
            {
                return genericComparable.CompareTo(y);
            }

            if (a is IComparable comparableX)
            {
                return comparableX.CompareTo(b);
            }

            if (b is IComparable comparableY)
            {
                // reverse the sign without negating: -int.MinValue overflows
                return ComparisonHelper.Order(0, comparableY.CompareTo(a));
            }

            return ComparisonHelper.CompareBoxed(a, b);
        }
    }

    // one field-less class per underlying type: a new field would change the native checksum of the assembly
    internal sealed class EnumInt32Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindInt32);
    }

    internal sealed class EnumUInt32Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindUInt32);
    }

    internal sealed class EnumInt64Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindInt64);
    }

    internal sealed class EnumUInt64Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindUInt64);
    }

    internal sealed class EnumInt16Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindInt16);
    }

    internal sealed class EnumUInt16Comparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindUInt16);
    }

    internal sealed class EnumByteComparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindByte);
    }

    internal sealed class EnumSByteComparer<T> : Comparer<T>
    {
        public override int Compare(T x, T y) => ComparisonHelper.CompareKeys(x!, y!, ComparisonHelper.KindSByte);
    }

    /// <summary>
    /// Ordering of boxed values of types that don't implement <see cref="IComparable"/> in nanoFramework: primitives, <see cref="bool"/> and enums.
    /// </summary>
    internal static class ComparisonHelper
    {
        private const int NotSupported = 0;
        internal const int KindInt32 = 1;
        internal const int KindUInt32 = 2;
        internal const int KindInt64 = 3;
        internal const int KindUInt64 = 4;
        internal const int KindInt16 = 5;
        internal const int KindUInt16 = 6;
        internal const int KindByte = 7;
        internal const int KindSByte = 8;
        internal const int KindChar = 9;
        internal const int KindBoolean = 10;

        public static int CompareBoxed(object x, object y)
        {
            if (x.GetType() == y.GetType())
            {
                if (x is double doubleX)
                {
                    return Comparer<double>.Default.Compare(doubleX, (double)y);
                }

                if (x is float floatX)
                {
                    return Comparer<float>.Default.Compare(floatX, (float)y);
                }

                int kind = KindOf(x);

                if (kind != NotSupported)
                {
                    return CompareKeys(x, y, kind);
                }
            }

            throw new ArgumentException();
        }

        public static int CompareKeys(object x, object y, int kind)
        {
            return Order(ToKey(x, kind), ToKey(y, kind));
        }

        /// <summary>
        /// Returns -1, 0 or 1 when <paramref name="x"/> is less than, equal to or greater than <paramref name="y"/>.
        /// </summary>
        public static int Order(long x, long y)
        {
            if (x < y)
            {
                return -1;
            }

            return x > y ? 1 : 0;
        }

        public static int KindOf(object value)
        {
            if (value is Enum)
            {
                return EnumKindOf(value);
            }

            if (value is int)
            {
                return KindInt32;
            }

            if (value is uint)
            {
                return KindUInt32;
            }

            if (value is long)
            {
                return KindInt64;
            }

            if (value is ulong)
            {
                return KindUInt64;
            }

            if (value is short)
            {
                return KindInt16;
            }

            if (value is ushort)
            {
                return KindUInt16;
            }

            if (value is byte)
            {
                return KindByte;
            }

            if (value is sbyte)
            {
                return KindSByte;
            }

            if (value is char)
            {
                return KindChar;
            }

            return value is bool ? KindBoolean : NotSupported;
        }

        private static int EnumKindOf(object value)
        {
            // a boxed enum can only be unboxed as its underlying type, try them in turn
            for (int candidate = KindInt32; candidate <= KindSByte; candidate++)
            {
                try
                {
                    if (ToKey(value, candidate) <= long.MaxValue)
                    {
                        return candidate;
                    }
                }
                catch (InvalidCastException)
                {
                    // not this one
                }
            }

            return NotSupported;
        }

        /// <summary>
        /// Converts a boxed value to a <see cref="long"/> that keeps the ordering of the original type.
        /// </summary>
        public static long ToKey(object value, int kind)
        {
            switch (kind)
            {
                case KindInt32:
                    return (int)value;

                case KindUInt32:
                    return (uint)value;

                case KindInt64:
                    return (long)value;

                case KindUInt64:
                    // flip the sign bit so that the signed comparison keeps the unsigned ordering
                    return unchecked((long)((ulong)value ^ 0x8000000000000000UL));

                case KindInt16:
                    return (short)value;

                case KindUInt16:
                    return (ushort)value;

                case KindByte:
                    return (byte)value;

                case KindSByte:
                    return (sbyte)value;

                case KindChar:
                    return (char)value;

                default:
                    return (bool)value ? 1 : 0;
            }
        }
    }

    internal sealed class Int32Comparer : Comparer<int>
    {
        public override int Compare(int x, int y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class UInt32Comparer : Comparer<uint>
    {
        public override int Compare(uint x, uint y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class Int64Comparer : Comparer<long>
    {
        public override int Compare(long x, long y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class UInt64Comparer : Comparer<ulong>
    {
        public override int Compare(ulong x, ulong y)
        {
            if (x < y)
            {
                return -1;
            }

            return x > y ? 1 : 0;
        }
    }

    internal sealed class Int16Comparer : Comparer<short>
    {
        public override int Compare(short x, short y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class UInt16Comparer : Comparer<ushort>
    {
        public override int Compare(ushort x, ushort y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class ByteComparer : Comparer<byte>
    {
        public override int Compare(byte x, byte y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class SByteComparer : Comparer<sbyte>
    {
        public override int Compare(sbyte x, sbyte y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class CharComparer : Comparer<char>
    {
        public override int Compare(char x, char y) => ComparisonHelper.Order(x, y);
    }

    internal sealed class DoubleComparer : Comparer<double>
    {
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

            // x is greater than y or at least one of them is NaN, which sorts first and is equal to itself;
            // "NaN > value" is true in the CLR, so only < and == are relied upon
            if (double.IsNaN(x))
            {
                return double.IsNaN(y) ? 0 : -1;
            }

            return 1;
        }
    }

    internal sealed class SingleComparer : Comparer<float>
    {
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

            // x is greater than y or at least one of them is NaN, which sorts first and is equal to itself;
            // "NaN > value" is true in the CLR, so only < and == are relied upon
            if (float.IsNaN(x))
            {
                return float.IsNaN(y) ? 0 : -1;
            }

            return 1;
        }
    }

    internal sealed class NullableComparer<T> : Comparer<T?> where T : struct
    {
        public override int Compare(T? x, T? y)
        {
            if (x.HasValue)
            {
                return y.HasValue ? Comparer<T>.Default.Compare(x.Value, y.Value) : 1;
            }

            return y.HasValue ? -1 : 0;
        }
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
