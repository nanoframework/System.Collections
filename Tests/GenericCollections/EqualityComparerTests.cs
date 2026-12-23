// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections.Generic;

namespace GenericCollections
{
    [TestClass]
    public class EqualityComparerTests
    {
        private class CaseInsensitiveComparer : IEqualityComparer<string>
        {
            public int EqualsCalls;
            public int HashCalls;

            public bool Equals(string x, string y)
            {
                EqualsCalls++;
                return string.Compare(x.ToLower(), y.ToLower()) == 0;
            }

            public int GetHashCode(string obj)
            {
                HashCalls++;
                return obj.ToLower().GetHashCode();
            }
        }

        private class ModuloComparer : EqualityComparer<int>
        {
            public override bool Equals(int x, int y) => x % 10 == y % 10;

            public override int GetHashCode(int obj) => obj % 10;
        }

        private class Point
        {
            public int X;

            public Point(int x)
            {
                X = x;
            }

            public override bool Equals(object obj) => obj is Point p && p.X == X;

            public override int GetHashCode() => X;
        }

        [TestMethod]
        public void EqualityComparer_Default_IsNotNullAndCached()
        {
            EqualityComparer<int> first = EqualityComparer<int>.Default;
            EqualityComparer<int> second = EqualityComparer<int>.Default;

            Assert.IsNotNull(first);
            Assert.IsTrue(object.ReferenceEquals(first, second));
        }

        [TestMethod]
        public void EqualityComparer_Default_Int()
        {
            EqualityComparer<int> comparer = EqualityComparer<int>.Default;

            Assert.IsTrue(comparer.Equals(5, 5));
            Assert.IsFalse(comparer.Equals(5, 6));
            Assert.AreEqual(comparer.GetHashCode(5), comparer.GetHashCode(5));
        }

        [TestMethod]
        public void EqualityComparer_Default_String()
        {
            EqualityComparer<string> comparer = EqualityComparer<string>.Default;

            Assert.IsTrue(comparer.Equals("abc", "abc"));
            Assert.IsFalse(comparer.Equals("abc", "abd"));
            Assert.AreEqual(comparer.GetHashCode("abc"), "abc".GetHashCode());
        }

        [TestMethod]
        public void EqualityComparer_Default_Nulls()
        {
            EqualityComparer<string> comparer = EqualityComparer<string>.Default;

            Assert.IsTrue(comparer.Equals(null, null));
            Assert.IsFalse(comparer.Equals(null, "a"));
            Assert.IsFalse(comparer.Equals("a", null));
            Assert.AreEqual(0, comparer.GetHashCode(null));
        }

        [TestMethod]
        public void EqualityComparer_Default_UsesObjectEquals()
        {
            EqualityComparer<Point> comparer = EqualityComparer<Point>.Default;
            Point a = new Point(3);
            Point b = new Point(3);
            Point c = new Point(4);

            Assert.IsTrue(comparer.Equals(a, b));
            Assert.IsFalse(comparer.Equals(a, c));
            Assert.AreEqual(comparer.GetHashCode(a), comparer.GetHashCode(b));
        }

        [TestMethod]
        public void EqualityComparer_Default_ReferenceTypeWithoutOverride()
        {
            EqualityComparer<object> comparer = EqualityComparer<object>.Default;
            object a = new object();
            object b = new object();

            Assert.IsTrue(comparer.Equals(a, a));
            Assert.IsFalse(comparer.Equals(a, b));
        }

        [TestMethod]
        public void EqualityComparer_CustomSubclass()
        {
            IEqualityComparer<int> comparer = new ModuloComparer();

            Assert.IsTrue(comparer.Equals(13, 23));
            Assert.IsFalse(comparer.Equals(13, 24));
            Assert.AreEqual(3, comparer.GetHashCode(13));
        }

        [TestMethod]
        public void IEqualityComparer_Contravariance()
        {
            IEqualityComparer<object> objectComparer = EqualityComparer<object>.Default;
            IEqualityComparer<string> stringComparer = objectComparer;

            Assert.IsTrue(stringComparer.Equals("a", "a"));
        }

        // -----------------------------------------------------------------------
        // Dictionary with comparers
        // -----------------------------------------------------------------------

        [TestMethod]
        public void Dictionary_Constructor_Comparer()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>(new CaseInsensitiveComparer());

            dict.Add("Key", 1);

            Assert.AreEqual(1, dict.Count);
            Assert.IsTrue(dict.ContainsKey("KEY"));
            Assert.IsTrue(dict.ContainsKey("key"));
            Assert.IsFalse(dict.ContainsKey("other"));
            Assert.AreEqual(1, dict["kEy"]);
        }

        [TestMethod]
        public void Dictionary_Constructor_NullComparer_UsesDefault()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>((IEqualityComparer<string>)null);

            dict.Add("Key", 1);

            Assert.IsTrue(dict.ContainsKey("Key"));
            Assert.IsFalse(dict.ContainsKey("key"));
        }

        [TestMethod]
        public void Dictionary_Constructor_CapacityAndComparer()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>(10, new CaseInsensitiveComparer());

            dict.Add("A", 1);
            dict.Add("B", 2);

            Assert.AreEqual(2, dict.Count);
            Assert.AreEqual(2, dict["b"]);
        }

        [TestMethod]
        public void Dictionary_Constructor_CapacityAndNullComparer()
        {
            Dictionary<int, int> dict = new Dictionary<int, int>(0, null);

            dict.Add(1, 1);

            Assert.IsTrue(dict.ContainsKey(1));
        }

        [TestMethod]
        public void Dictionary_Constructor_NegativeCapacityWithComparer_Throws()
        {
            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                Dictionary<int, int> dict = new Dictionary<int, int>(-1, new ModuloComparer());
                Assert.IsNull(dict);
            });
        }

        [TestMethod]
        public void Dictionary_Constructor_DictionaryAndComparer()
        {
            Dictionary<string, int> source = new Dictionary<string, int>();
            source.Add("one", 1);
            source.Add("two", 2);

            Dictionary<string, int> dict = new Dictionary<string, int>(source, new CaseInsensitiveComparer());

            Assert.AreEqual(2, dict.Count);
            Assert.AreEqual(1, dict["ONE"]);
            Assert.AreEqual(2, dict["Two"]);
        }

        [TestMethod]
        public void Dictionary_Constructor_DictionaryAndComparer_CollidingKeys_Throws()
        {
            Dictionary<string, int> source = new Dictionary<string, int>();
            source.Add("one", 1);
            source.Add("ONE", 2);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                Dictionary<string, int> dict = new Dictionary<string, int>(source, new CaseInsensitiveComparer());
                Assert.IsNull(dict);
            });
        }

        [TestMethod]
        public void Dictionary_Constructor_NullDictionaryWithComparer_Throws()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                Dictionary<string, int> dict = new Dictionary<string, int>(null, new CaseInsensitiveComparer());
                Assert.IsNull(dict);
            });
        }

        [TestMethod]
        public void Dictionary_Comparer_Add_DuplicateByComparer_Throws()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>(new ModuloComparer());
            dict.Add(1, "a");

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                dict.Add(11, "b");
            });
        }

        [TestMethod]
        public void Dictionary_Comparer_Indexer_Set_OverwritesEquivalentKey()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>(new ModuloComparer());
            dict[1] = "a";
            dict[21] = "b";

            Assert.AreEqual(1, dict.Count);
            Assert.AreEqual("b", dict[1]);
        }

        [TestMethod]
        public void Dictionary_Comparer_Remove()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>(new ModuloComparer());
            dict.Add(5, "a");

            Assert.IsFalse(dict.Remove(6));
            Assert.IsTrue(dict.Remove(15));
            Assert.AreEqual(0, dict.Count);
        }

        [TestMethod]
        public void Dictionary_Comparer_TryGetValue()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>(new ModuloComparer());
            dict.Add(7, "seven");

            string value;
            Assert.IsTrue(dict.TryGetValue(17, out value));
            Assert.AreEqual("seven", value);
            Assert.IsFalse(dict.TryGetValue(8, out value));
            Assert.IsNull(value);
        }

        [TestMethod]
        public void Dictionary_Comparer_IsInvoked()
        {
            CaseInsensitiveComparer comparer = new CaseInsensitiveComparer();
            Dictionary<string, int> dict = new Dictionary<string, int>(comparer);

            dict.Add("a", 1);
            Assert.IsTrue(comparer.HashCalls > 0);

            bool found = dict.ContainsKey("A");

            Assert.IsTrue(found);
            Assert.IsTrue(comparer.EqualsCalls > 0);
        }

        [TestMethod]
        public void Dictionary_Comparer_GrowthKeepsLookups()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>(new CaseInsensitiveComparer());

            for (int i = 0; i < 50; i++)
            {
                dict.Add("Key" + i, i);
            }

            for (int i = 0; i < 50; i++)
            {
                Assert.AreEqual(i, dict["KEY" + i]);
            }
        }

        [TestMethod]
        public void Dictionary_ValueEquality_UsesDefaultComparer()
        {
            Dictionary<int, Point> dict = new Dictionary<int, Point>();
            dict.Add(1, new Point(9));

            Assert.IsTrue(dict.ContainsValue(new Point(9)));
            Assert.IsFalse(dict.ContainsValue(new Point(10)));
            Assert.IsTrue(((ICollection<KeyValuePair<int, Point>>)dict).Contains(new KeyValuePair<int, Point>(1, new Point(9))));
            Assert.IsFalse(((ICollection<KeyValuePair<int, Point>>)dict).Contains(new KeyValuePair<int, Point>(1, new Point(8))));
            Assert.IsFalse(((ICollection<KeyValuePair<int, Point>>)dict).Remove(new KeyValuePair<int, Point>(1, new Point(8))));
            Assert.IsTrue(((ICollection<KeyValuePair<int, Point>>)dict).Remove(new KeyValuePair<int, Point>(1, new Point(9))));
            Assert.AreEqual(0, dict.Count);
        }
    }
}
