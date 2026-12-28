// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;

namespace NFUnitTests
{
    /// <summary>
    /// Tests for keys whose hash codes collide and for lookups after Remove and Clear.
    /// </summary>
    [TestClass]
    public class HashtableCollisionTests
    {
        [TestMethod]
        public void SameHash_AllKeysStoredAndFound()
        {
            Hashtable table = new Hashtable();
            SameHashKey[] keys = CreateKeys(6, 42);

            for (int i = 0; i < keys.Length; i++)
            {
                table.Add(keys[i], i);
            }

            Assert.AreEqual(keys.Length, table.Count);

            for (int i = 0; i < keys.Length; i++)
            {
                Assert.IsTrue(table.Contains(keys[i]));
                Assert.AreEqual(i, (int)table[keys[i]]);
            }

            Assert.IsFalse(table.Contains(new SameHashKey(42)));
            Assert.IsNull(table[new SameHashKey(42)]);
        }

        [TestMethod]
        public void SameHash_SetAfterRemovingEarlierKey_OverwritesValue()
        {
            Hashtable table = new Hashtable();
            SameHashKey first = new SameHashKey(7);
            SameHashKey second = new SameHashKey(7);

            table.Add(first, "first");
            table.Add(second, "second");

            // first sits earlier in the probe sequence than second
            table.Remove(first);

            table[second] = "updated";

            Assert.AreEqual(1, table.Count);
            Assert.AreEqual("updated", (string)table[second]);
            Assert.AreEqual(1, CountByEnumeration(table));
        }

        [TestMethod]
        public void SameHash_AddAfterRemovingEarlierKey_ExistingKeyThrows()
        {
            Hashtable table = new Hashtable();
            SameHashKey first = new SameHashKey(7);
            SameHashKey second = new SameHashKey(7);

            table.Add(first, 1);
            table.Add(second, 2);
            table.Remove(first);

            Assert.ThrowsExactly<ArgumentException>(() => table.Add(second, 3));

            Assert.AreEqual(1, table.Count);
            Assert.AreEqual(2, (int)table[second]);
        }

        [TestMethod]
        public void SameHash_AddAfterRemove_ReusesEmptiedSlot()
        {
            Hashtable table = new Hashtable();
            SameHashKey first = new SameHashKey(9);
            SameHashKey second = new SameHashKey(9);
            SameHashKey third = new SameHashKey(9);

            table.Add(first, 1);
            table.Add(second, 2);
            table.Remove(first);
            table.Add(third, 3);

            Assert.AreEqual(2, table.Count);
            Assert.IsFalse(table.Contains(first));
            Assert.AreEqual(2, (int)table[second]);
            Assert.AreEqual(3, (int)table[third]);
            Assert.AreEqual(2, CountByEnumeration(table));
        }

        [TestMethod]
        public void SameHash_RemoveLaterKey_KeepsEarlierKey()
        {
            Hashtable table = new Hashtable();
            SameHashKey[] keys = CreateKeys(4, 11);

            for (int i = 0; i < keys.Length; i++)
            {
                table.Add(keys[i], i);
            }

            table.Remove(keys[1]);
            table.Remove(keys[3]);

            Assert.AreEqual(2, table.Count);
            Assert.AreEqual(0, (int)table[keys[0]]);
            Assert.AreEqual(2, (int)table[keys[2]]);
            Assert.IsFalse(table.Contains(keys[1]));
            Assert.IsFalse(table.Contains(keys[3]));
        }

        [TestMethod]
        public void SameHash_SurvivesExpand()
        {
            Hashtable table = new Hashtable();
            SameHashKey[] keys = CreateKeys(20, 3);

            for (int i = 0; i < keys.Length; i++)
            {
                table.Add(keys[i], i);
            }

            Assert.AreEqual(keys.Length, table.Count);

            for (int i = 0; i < keys.Length; i++)
            {
                Assert.AreEqual(i, (int)table[keys[i]]);
            }
        }

        [TestMethod]
        public void ZeroHashKey_GetAfterRemove_ReturnsNull()
        {
            Hashtable table = new Hashtable();

            // 0.GetHashCode() is 0, the hash a removed bucket is reset to
            table.Add(0, "zero");
            table.Remove(0);

            Assert.IsNull(table[0]);
            Assert.IsFalse(table.Contains(0));
            Assert.AreEqual(0, table.Count);

            table[0] = "again";

            Assert.AreEqual("again", (string)table[0]);
            Assert.AreEqual(1, table.Count);
        }

        [TestMethod]
        public void RemoveAndReAdd_ManyKeys_CountAndValuesConsistent()
        {
            Hashtable table = new Hashtable();

            for (int i = 0; i < 60; i++)
            {
                table.Add(i, i * 10);
            }

            for (int i = 0; i < 60; i += 2)
            {
                table.Remove(i);
            }

            Assert.AreEqual(30, table.Count);

            for (int i = 0; i < 60; i += 2)
            {
                // existing odd keys must not be duplicated by the re-adds
                table[i] = i * 100;
                table[i + 1] = (i + 1) * 100;
            }

            Assert.AreEqual(60, table.Count);
            Assert.AreEqual(60, CountByEnumeration(table));

            for (int i = 0; i < 60; i++)
            {
                Assert.AreEqual(i * 100, (int)table[i]);
            }
        }

        [TestMethod]
        public void Clear_ThenAddSameKeys_NoDuplicates()
        {
            Hashtable table = new Hashtable();
            SameHashKey[] keys = CreateKeys(5, 5);

            for (int i = 0; i < keys.Length; i++)
            {
                table.Add(keys[i], i);
            }

            table.Clear();

            Assert.AreEqual(0, table.Count);
            Assert.IsFalse(table.Contains(keys[0]));

            for (int i = 0; i < keys.Length; i++)
            {
                table.Add(keys[i], -i);
            }

            Assert.ThrowsExactly<ArgumentException>(() => table.Add(keys[4], 0));
            Assert.AreEqual(keys.Length, table.Count);
            Assert.AreEqual(-4, (int)table[keys[4]]);
        }

        [TestMethod]
        public void StringKey_EqualContent_IsSameKey()
        {
            Hashtable table = new Hashtable();
            table.Add("key", 1);

            // built at runtime: a different instance with the same content
            string other = new string(new char[] { 'k', 'e', 'y' });

            Assert.IsTrue(table.Contains(other));
            Assert.AreEqual(1, (int)table[other]);
            Assert.ThrowsExactly<ArgumentException>(() => table.Add(other, 2));
        }

        [TestMethod]
        public void Contains_NullKey_ThrowsArgumentNullException()
        {
            Hashtable table = new Hashtable();

            Assert.ThrowsExactly<ArgumentNullException>(() => Assert.IsFalse(table.Contains(null)));
        }

        [TestMethod]
        public void CopyTo_IndexBeyondBucketCount_Copies()
        {
            Hashtable table = new Hashtable();
            table.Add("a", 1);

            object[] array = new object[20];
            table.CopyTo(array, 15);

            Assert.IsNull(array[14]);
            Assert.AreEqual("a", (string)((DictionaryEntry)array[15]).Key);
            Assert.AreEqual(1, (int)((DictionaryEntry)array[15]).Value);
        }

        private static SameHashKey[] CreateKeys(int count, int hash)
        {
            SameHashKey[] keys = new SameHashKey[count];

            for (int i = 0; i < count; i++)
            {
                keys[i] = new SameHashKey(hash);
            }

            return keys;
        }

        private static int CountByEnumeration(Hashtable table)
        {
            int count = 0;

            foreach (DictionaryEntry entry in table)
            {
                Assert.IsNotNull(entry.Key);
                count++;
            }

            return count;
        }

        /// <summary>
        /// Distinct instances (reference equality) that all return the same hash code.
        /// </summary>
        private sealed class SameHashKey
        {
            private readonly int _hash;

            public SameHashKey(int hash)
            {
                _hash = hash;
            }

            public override int GetHashCode() => _hash;
        }
    }
}
