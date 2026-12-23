// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections.Generic;

namespace GenericCollections
{
    [TestClass]
    public class ComparerTests
    {
        private class Version2 : IComparable<Version2>
        {
            public int Value;

            public Version2(int value)
            {
                Value = value;
            }

            public int CompareTo(Version2 other) => Value - other.Value;
        }

        private class LegacyComparable : IComparable
        {
            public int Value;

            public LegacyComparable(int value)
            {
                Value = value;
            }

            public int CompareTo(object obj) => Value - ((LegacyComparable)obj).Value;
        }

        private class NotComparable
        {
        }

        private class ReverseIntComparer : IComparer<int>
        {
            public int Compare(int x, int y) => y - x;
        }

        [TestMethod]
        public void Comparer_Default_AllPrimitiveTypes()
        {
            Assert.IsTrue(Comparer<uint>.Default.Compare(1u, uint.MaxValue) < 0);
            Assert.IsTrue(Comparer<uint>.Default.Compare(uint.MaxValue, 1u) > 0);
            Assert.AreEqual(0, Comparer<uint>.Default.Compare(3u, 3u));

            Assert.IsTrue(Comparer<long>.Default.Compare(long.MinValue, long.MaxValue) < 0);
            Assert.IsTrue(Comparer<long>.Default.Compare(5L, -5L) > 0);
            Assert.AreEqual(0, Comparer<long>.Default.Compare(7L, 7L));

            Assert.IsTrue(Comparer<ulong>.Default.Compare(1UL, ulong.MaxValue) < 0);
            Assert.AreEqual(0, Comparer<ulong>.Default.Compare(9UL, 9UL));

            Assert.IsTrue(Comparer<short>.Default.Compare(short.MinValue, short.MaxValue) < 0);
            Assert.AreEqual(0, Comparer<short>.Default.Compare((short)4, (short)4));

            Assert.IsTrue(Comparer<ushort>.Default.Compare((ushort)1, ushort.MaxValue) < 0);
            Assert.IsTrue(Comparer<ushort>.Default.Compare(ushort.MaxValue, (ushort)1) > 0);

            Assert.IsTrue(Comparer<byte>.Default.Compare((byte)1, (byte)200) < 0);
            Assert.AreEqual(0, Comparer<byte>.Default.Compare((byte)8, (byte)8));

            Assert.IsTrue(Comparer<sbyte>.Default.Compare((sbyte)-1, (sbyte)1) < 0);
            Assert.IsTrue(Comparer<sbyte>.Default.Compare((sbyte)5, (sbyte)-5) > 0);

            Assert.IsTrue(Comparer<char>.Default.Compare('a', 'b') < 0);
            Assert.IsTrue(Comparer<char>.Default.Compare('z', 'a') > 0);
            Assert.AreEqual(0, Comparer<char>.Default.Compare('q', 'q'));
        }

        [TestMethod]
        public void Comparer_Default_FloatingPoint()
        {
            Assert.IsTrue(Comparer<double>.Default.Compare(1.5, 2.5) < 0);
            Assert.IsTrue(Comparer<double>.Default.Compare(2.5, 1.5) > 0);
            Assert.AreEqual(0, Comparer<double>.Default.Compare(2.5, 2.5));

            Assert.IsTrue(Comparer<float>.Default.Compare(1.5f, 2.5f) < 0);
            Assert.IsTrue(Comparer<float>.Default.Compare(2.5f, 1.5f) > 0);
            Assert.AreEqual(0, Comparer<float>.Default.Compare(2.5f, 2.5f));
        }

        [TestMethod]
        public void Comparer_Default_NaN_SortsFirst()
        {
            double nan = double.NaN;
            float fnan = float.NaN;

            Assert.AreEqual(0, Comparer<double>.Default.Compare(nan, nan));
            Assert.IsTrue(Comparer<double>.Default.Compare(nan, 1.0) < 0);
            Assert.IsTrue(Comparer<double>.Default.Compare(1.0, nan) > 0);

            Assert.AreEqual(0, Comparer<float>.Default.Compare(fnan, fnan));
            Assert.IsTrue(Comparer<float>.Default.Compare(fnan, 1.0f) < 0);
            Assert.IsTrue(Comparer<float>.Default.Compare(1.0f, fnan) > 0);
        }

        [TestMethod]
        public void Comparer_Default_DateTimeAndTimeSpan()
        {
            Assert.IsTrue(Comparer<DateTime>.Default.Compare(new DateTime(2020, 1, 1), new DateTime(2021, 1, 1)) < 0);
            Assert.AreEqual(0, Comparer<DateTime>.Default.Compare(new DateTime(2020, 1, 1), new DateTime(2020, 1, 1)));
            Assert.IsTrue(Comparer<TimeSpan>.Default.Compare(new TimeSpan(2), new TimeSpan(1)) > 0);
        }

        [TestMethod]
        public void Comparer_Default_IsNotNullAndCached()
        {
            Comparer<int> first = Comparer<int>.Default;
            Comparer<int> second = Comparer<int>.Default;

            Assert.IsNotNull(first);
            Assert.IsTrue(object.ReferenceEquals(first, second));
        }

        [TestMethod]
        public void Comparer_Default_Int()
        {
            Comparer<int> comparer = Comparer<int>.Default;

            Assert.IsTrue(comparer.Compare(1, 2) < 0);
            Assert.IsTrue(comparer.Compare(2, 1) > 0);
            Assert.AreEqual(0, comparer.Compare(5, 5));
            Assert.IsTrue(comparer.Compare(int.MinValue, int.MaxValue) < 0);
        }

        [TestMethod]
        public void Comparer_Default_String()
        {
            Comparer<string> comparer = Comparer<string>.Default;

            Assert.IsTrue(comparer.Compare("a", "b") < 0);
            Assert.IsTrue(comparer.Compare("b", "a") > 0);
            Assert.AreEqual(0, comparer.Compare("abc", "abc"));
        }

        [TestMethod]
        public void Comparer_Default_Nulls()
        {
            Comparer<string> comparer = Comparer<string>.Default;

            Assert.AreEqual(0, comparer.Compare(null, null));
            Assert.IsTrue(comparer.Compare(null, "a") < 0);
            Assert.IsTrue(comparer.Compare("a", null) > 0);
        }

        [TestMethod]
        public void Comparer_Default_UsesGenericIComparable()
        {
            Comparer<Version2> comparer = Comparer<Version2>.Default;

            Assert.IsTrue(comparer.Compare(new Version2(1), new Version2(2)) < 0);
            Assert.IsTrue(comparer.Compare(new Version2(3), new Version2(2)) > 0);
            Assert.AreEqual(0, comparer.Compare(new Version2(4), new Version2(4)));
        }

        [TestMethod]
        public void Comparer_Default_FallsBackToNonGenericIComparable()
        {
            Comparer<LegacyComparable> comparer = Comparer<LegacyComparable>.Default;

            Assert.IsTrue(comparer.Compare(new LegacyComparable(1), new LegacyComparable(2)) < 0);
            Assert.IsTrue(comparer.Compare(new LegacyComparable(3), new LegacyComparable(2)) > 0);
            Assert.AreEqual(0, comparer.Compare(new LegacyComparable(7), new LegacyComparable(7)));
        }

        [TestMethod]
        public void Comparer_Default_NotComparable_Throws()
        {
            Comparer<NotComparable> comparer = Comparer<NotComparable>.Default;

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                int result = comparer.Compare(new NotComparable(), new NotComparable());
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void Comparer_Default_NotComparable_WithNullDoesNotThrow()
        {
            Comparer<NotComparable> comparer = Comparer<NotComparable>.Default;

            Assert.AreEqual(0, comparer.Compare(null, null));
            Assert.IsTrue(comparer.Compare(null, new NotComparable()) < 0);
            Assert.IsTrue(comparer.Compare(new NotComparable(), null) > 0);
        }

        [TestMethod]
        public void Comparer_Default_IsIComparer()
        {
            IComparer<int> comparer = Comparer<int>.Default;

            Assert.IsTrue(comparer.Compare(1, 2) < 0);
        }

        [TestMethod]
        public void Comparer_Create_UsesComparison()
        {
            Comparer<int> reverse = Comparer<int>.Create((x, y) => y - x);

            Assert.IsNotNull(reverse);
            Assert.IsTrue(reverse.Compare(1, 2) > 0);
            Assert.IsTrue(reverse.Compare(2, 1) < 0);
            Assert.AreEqual(0, reverse.Compare(3, 3));
        }

        [TestMethod]
        public void Comparer_Create_NullThrows()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                Comparer<int> comparer = Comparer<int>.Create(null);
                Assert.IsNull(comparer);
            });
        }

        [TestMethod]
        public void Comparer_Create_PropagatesComparisonException()
        {
            Comparer<int> comparer = Comparer<int>.Create((x, y) => throw new InvalidOperationException());

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                int result = comparer.Compare(1, 2);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void Comparer_CustomSubclass()
        {
            IComparer<int> comparer = new ReverseIntComparer();

            Assert.IsTrue(comparer.Compare(1, 2) > 0);
        }

        [TestMethod]
        public void IComparer_Contravariance()
        {
            Comparer<object> objectComparer = Comparer<object>.Create((x, y) => string.Compare(x.ToString(), y.ToString()));
            IComparer<string> stringComparer = objectComparer;

            Assert.IsTrue(stringComparer.Compare("a", "b") < 0);
        }

        [TestMethod]
        public void Comparison_Delegate_Invoke()
        {
            Comparison<string> comparison = (x, y) => x.Length - y.Length;

            Assert.IsTrue(comparison("a", "bb") < 0);
            Assert.AreEqual(0, comparison("aa", "bb"));
            Assert.IsTrue(comparison("aaa", "b") > 0);
        }

        [TestMethod]
        public void Predicate_Delegate_Invoke()
        {
            Predicate<int> isEven = x => x % 2 == 0;

            Assert.IsTrue(isEven(2));
            Assert.IsFalse(isEven(3));
        }

        [TestMethod]
        public void Predicate_Delegate_Contravariance()
        {
            Predicate<object> notNull = o => o != null;
            Predicate<string> stringPredicate = notNull;

            Assert.IsTrue(stringPredicate("x"));
            Assert.IsFalse(stringPredicate(null));
        }

        private enum IntEnum
        {
            Low = -1,
            High = 1
        }

        private enum ByteEnum : byte
        {
            First,
            Second
        }

        private enum LongEnum : long
        {
            Small = 1,
            Big = 5000000000
        }

        private enum ULongEnum : ulong
        {
            Small = 1,
            Big = ulong.MaxValue
        }

        [TestMethod]
        public void Comparer_Default_Enums()
        {
            Assert.IsTrue(Comparer<IntEnum>.Default.Compare(IntEnum.Low, IntEnum.High) < 0);
            Assert.AreEqual(0, Comparer<IntEnum>.Default.Compare(IntEnum.High, IntEnum.High));
            Assert.IsTrue(Comparer<ByteEnum>.Default.Compare(ByteEnum.Second, ByteEnum.First) > 0);
            Assert.IsTrue(Comparer<LongEnum>.Default.Compare(LongEnum.Small, LongEnum.Big) < 0);
            Assert.IsTrue(Comparer<ULongEnum>.Default.Compare(ULongEnum.Big, ULongEnum.Small) > 0);
        }

        [TestMethod]
        public void Comparer_Default_EnumList_Sorts()
        {
            List<ByteEnum> list = new List<ByteEnum>();
            list.Add(ByteEnum.Second);
            list.Add(ByteEnum.First);

            list.Sort();

            Assert.IsTrue(list[0] == ByteEnum.First);
            Assert.IsTrue(list[1] == ByteEnum.Second);
        }

        [TestMethod]
        public void Comparer_Default_Boolean()
        {
            Assert.IsTrue(Comparer<bool>.Default.Compare(false, true) < 0);
            Assert.IsTrue(Comparer<bool>.Default.Compare(true, false) > 0);
            Assert.AreEqual(0, Comparer<bool>.Default.Compare(true, true));
        }

        [TestMethod]
        public void Comparer_Default_Nullable()
        {
            Comparer<int?> comparer = Comparer<int?>.Default;

            Assert.IsTrue(comparer.Compare(null, 1) < 0);
            Assert.IsTrue(comparer.Compare(1, null) > 0);
            Assert.AreEqual(0, comparer.Compare(null, null));
            Assert.IsTrue(comparer.Compare(2, 1) > 0);
            Assert.AreEqual(0, comparer.Compare(3, 3));
        }

        private struct GenericOnlyComparable : IComparable<GenericOnlyComparable>
        {
            public int Value;

            public GenericOnlyComparable(int value)
            {
                Value = value;
            }

            public int CompareTo(GenericOnlyComparable other) => Value - other.Value;
        }

        [TestMethod]
        public void Comparer_Default_Nullable_GenericOnlyComparable()
        {
            // the underlying struct implements only IComparable<S>
            Comparer<GenericOnlyComparable?> comparer = Comparer<GenericOnlyComparable?>.Default;

            Assert.IsTrue(comparer.Compare(new GenericOnlyComparable(1), new GenericOnlyComparable(2)) < 0);
            Assert.IsTrue(comparer.Compare(new GenericOnlyComparable(2), new GenericOnlyComparable(1)) > 0);
            Assert.AreEqual(0, comparer.Compare(new GenericOnlyComparable(3), new GenericOnlyComparable(3)));
            Assert.IsTrue(comparer.Compare(null, new GenericOnlyComparable(1)) < 0);
            Assert.IsTrue(comparer.Compare(new GenericOnlyComparable(1), null) > 0);
            Assert.AreEqual(0, comparer.Compare(null, null));
        }

        [TestMethod]
        public void List_Sort_Nullable_GenericOnlyComparable()
        {
            List<GenericOnlyComparable?> list = new List<GenericOnlyComparable?>();
            list.Add(new GenericOnlyComparable(3));
            list.Add(null);
            list.Add(new GenericOnlyComparable(1));
            list.Add(new GenericOnlyComparable(2));

            list.Sort();

            Assert.IsFalse(list[0].HasValue);
            Assert.AreEqual(1, list[1].Value.Value);
            Assert.AreEqual(2, list[2].Value.Value);
            Assert.AreEqual(3, list[3].Value.Value);
        }

        private class MinValueComparable : IComparable
        {
            public int CompareTo(object obj) => int.MinValue;
        }

        [TestMethod]
        public void Comparer_Default_ReversedComparison_MinValue()
        {
            // only the second argument is comparable: its result is reversed, int.MinValue included
            Comparer<object> comparer = Comparer<object>.Default;

            Assert.IsTrue(comparer.Compare(new NotComparable(), new MinValueComparable()) > 0);
        }

        [TestMethod]
        public void Comparer_Default_Object_BoxedValues()
        {
            Comparer<object> comparer = Comparer<object>.Default;

            Assert.IsTrue(comparer.Compare(1, 2) < 0);
            Assert.IsTrue(comparer.Compare(2.5, 1.5) > 0);
            Assert.IsTrue(comparer.Compare(1.0f, 2.0f) < 0);
            Assert.IsTrue(comparer.Compare("a", "b") < 0);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                int result = comparer.Compare(1, 2L);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void Comparer_Default_SameReference_IsZero()
        {
            NotComparable instance = new NotComparable();

            Assert.AreEqual(0, Comparer<NotComparable>.Default.Compare(instance, instance));
        }
    }
}
