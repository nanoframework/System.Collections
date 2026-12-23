// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;

namespace NFUnitTests
{
    /// <summary>
    /// Tests for <see cref="Hashtable"/>, <see cref="DictionaryEntry"/> and enumerator members that were not covered elsewhere.
    /// </summary>
    [TestClass]
    public class HashtableCoverageTests
    {
        private static Hashtable MakeTable(int count)
        {
            Hashtable table = new Hashtable();

            for (int i = 0; i < count; i++)
            {
                table.Add(i, "v" + i);
            }

            return table;
        }

        [TestMethod]
        public void DictionaryEntry_Constructor_SetsFields()
        {
            DictionaryEntry entry = new DictionaryEntry("key", 42);

            Assert.AreEqual("key", (string)entry.Key);
            Assert.AreEqual(42, (int)entry.Value);

            entry.Key = "other";
            entry.Value = null;

            Assert.AreEqual("other", (string)entry.Key);
            Assert.IsNull(entry.Value);
        }

        [TestMethod]
        public void DictionaryEntry_NullKeyAndValue()
        {
            DictionaryEntry entry = new DictionaryEntry(null, null);

            Assert.IsNull(entry.Key);
            Assert.IsNull(entry.Value);
        }

        [TestMethod]
        public void Ctor_CapacityAndLoadFactor()
        {
            Hashtable table = new Hashtable(10, 0.5f);

            Assert.AreEqual(0, table.Count);

            table.Add("a", 1);
            Assert.AreEqual(1, table.Count);

            Hashtable minLoad = new Hashtable(5, 0.1f);
            Hashtable maxLoad = new Hashtable(5, 1.0f);

            Assert.AreEqual(0, minLoad.Count);
            Assert.AreEqual(0, maxLoad.Count);
        }

        [TestMethod]
        public void Ctor_CapacityAndLoadFactor_Invalid_Throws()
        {
            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                Hashtable table = new Hashtable(-1, 0.5f);
                Assert.IsNull(table);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                Hashtable table = new Hashtable(5, 0.05f);
                Assert.IsNull(table);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                Hashtable table = new Hashtable(5, 1.5f);
                Assert.IsNull(table);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                Hashtable table = new Hashtable(5, float.NaN);
                Assert.IsNull(table);
            });
        }

        [TestMethod]
        public void Ctor_ZeroCapacity()
        {
            Hashtable table = new Hashtable(0);

            table.Add(1, "one");

            Assert.AreEqual(1, table.Count);
            Assert.AreEqual("one", (string)table[1]);
        }

        [TestMethod]
        public void Properties_Defaults()
        {
            Hashtable table = MakeTable(2);

            Assert.AreEqual(2, table.Count);
            Assert.IsFalse(table.IsReadOnly);
            Assert.IsFalse(table.IsFixedSize);
            Assert.IsFalse(table.IsSynchronized);
            Assert.IsNotNull(table.SyncRoot);
            Assert.IsTrue(object.ReferenceEquals(table, table.SyncRoot));
        }

        [TestMethod]
        public void Indexer_Get_Missing_ReturnsNull()
        {
            Hashtable table = MakeTable(2);

            Assert.IsNull(table[99]);
        }

        [TestMethod]
        public void Indexer_Set_AddsAndOverwrites()
        {
            Hashtable table = new Hashtable();

            table["a"] = 1;
            table["b"] = 2;
            table["a"] = 3;

            Assert.AreEqual(2, table.Count);
            Assert.AreEqual(3, (int)table["a"]);
            Assert.AreEqual(2, (int)table["b"]);
        }

        [TestMethod]
        public void Indexer_NullKey_Throws()
        {
            Hashtable table = new Hashtable();

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                object value = table[null];
                Assert.IsNull(value);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                table[null] = 1;
            });
        }

        [TestMethod]
        public void Indexer_NullValue_IsAllowed()
        {
            Hashtable table = new Hashtable();

            table["a"] = null;

            Assert.AreEqual(1, table.Count);
            Assert.IsTrue(table.Contains("a"));
            Assert.IsNull(table["a"]);
        }

        [TestMethod]
        public void Add_NullKey_Throws()
        {
            Hashtable table = new Hashtable();

            // the exact exception type comes from the native implementation: only require that a null key is rejected
            bool threw = false;

            try
            {
                table.Add(null, 1);
            }
            catch (Exception)
            {
                threw = true;
            }

            Assert.IsTrue(threw);
            Assert.AreEqual(0, table.Count);
        }

        [TestMethod]
        public void Contains_And_ContainsKey_Missing()
        {
            Hashtable table = MakeTable(3);

            Assert.IsTrue(table.Contains(1));
            Assert.IsFalse(table.Contains(10));
            Assert.IsFalse(table.Contains("1"));
        }

        [TestMethod]
        public void Remove_Existing_And_Missing()
        {
            Hashtable table = MakeTable(3);

            table.Remove(1);
            table.Remove(100);

            Assert.AreEqual(2, table.Count);
            Assert.IsFalse(table.Contains(1));
            Assert.IsTrue(table.Contains(0));
            Assert.IsTrue(table.Contains(2));
        }

        [TestMethod]
        public void Remove_NullKey_Throws()
        {
            Hashtable table = MakeTable(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                table.Remove(null);
            });
        }

        [TestMethod]
        public void Remove_ThenAddSameKey()
        {
            Hashtable table = MakeTable(3);

            table.Remove(1);
            table.Add(1, "again");

            Assert.AreEqual(3, table.Count);
            Assert.AreEqual("again", (string)table[1]);
        }

        [TestMethod]
        public void Clear_RemovesEverything()
        {
            Hashtable table = MakeTable(10);

            table.Clear();

            Assert.AreEqual(0, table.Count);
            Assert.IsFalse(table.Contains(1));

            table.Add(1, "x");
            Assert.AreEqual(1, table.Count);
        }

        [TestMethod]
        public void Keys_Collection()
        {
            Hashtable table = MakeTable(4);
            ICollection keys = table.Keys;

            Assert.AreEqual(4, keys.Count);
            Assert.IsFalse(keys.IsSynchronized);
            Assert.IsNotNull(keys.SyncRoot);

            int sum = 0;

            foreach (object key in keys)
            {
                sum += (int)key;
            }

            Assert.AreEqual(6, sum);
        }

        [TestMethod]
        public void Values_Collection()
        {
            Hashtable table = MakeTable(3);
            ICollection values = table.Values;

            Assert.AreEqual(3, values.Count);
            Assert.IsFalse(values.IsSynchronized);
            Assert.IsNotNull(values.SyncRoot);

            int length = 0;

            foreach (object value in values)
            {
                length += ((string)value).Length;
            }

            Assert.AreEqual(6, length);
        }

        [TestMethod]
        public void Keys_CopyTo()
        {
            Hashtable table = MakeTable(3);
            object[] target = new object[4];

            table.Keys.CopyTo(target, 1);

            Assert.IsNull(target[0]);

            int sum = 0;

            for (int i = 1; i < 4; i++)
            {
                sum += (int)target[i];
            }

            Assert.AreEqual(3, sum);
        }

        [TestMethod]
        public void Keys_CopyTo_Invalid_Throws()
        {
            Hashtable table = MakeTable(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                table.Keys.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                table.Keys.CopyTo(new object[3], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                table.Keys.CopyTo(new object[3], 1);
            });
        }

        [TestMethod]
        public void Values_CopyTo()
        {
            Hashtable table = MakeTable(2);
            object[] target = new object[3];

            table.Values.CopyTo(target, 1);

            Assert.IsNull(target[0]);
            Assert.IsNotNull(target[1]);
            Assert.IsNotNull(target[2]);
        }

        [TestMethod]
        public void Values_CopyTo_Invalid_Throws()
        {
            Hashtable table = MakeTable(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                table.Values.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                table.Values.CopyTo(new object[3], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                table.Values.CopyTo(new object[3], 1);
            });
        }

        [TestMethod]
        public void CopyTo_Invalid_Throws()
        {
            Hashtable table = MakeTable(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                table.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                table.CopyTo(new DictionaryEntry[3], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                table.CopyTo(new DictionaryEntry[3], 1);
            });
        }

        [TestMethod]
        public void CopyTo_WithOffset()
        {
            Hashtable table = MakeTable(2);
            DictionaryEntry[] target = new DictionaryEntry[3];

            table.CopyTo(target, 1);

            Assert.IsNull(target[0]);
            Assert.IsNotNull(target[1]);
            Assert.IsNotNull(target[2]);
        }

        [TestMethod]
        public void Enumerator_DictionaryEntries()
        {
            Hashtable table = MakeTable(3);
            int count = 0;
            int keySum = 0;

            foreach (DictionaryEntry entry in table)
            {
                count++;
                keySum += (int)entry.Key;
                Assert.AreEqual("v" + (int)entry.Key, (string)entry.Value);
            }

            Assert.AreEqual(3, count);
            Assert.AreEqual(3, keySum);
        }

        [TestMethod]
        public void Enumerator_IDictionaryEnumerator_Members()
        {
            Hashtable table = new Hashtable();
            table.Add("k", "v");

            IDictionaryEnumerator enumerator = (IDictionaryEnumerator)table.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual("k", (string)enumerator.Key);
            Assert.AreEqual("v", (string)enumerator.Value);
            Assert.AreEqual("k", (string)enumerator.Entry.Key);
            Assert.AreEqual("v", (string)enumerator.Entry.Value);

            DictionaryEntry current = (DictionaryEntry)enumerator.Current;
            Assert.AreEqual("k", (string)current.Key);

            Assert.IsFalse(enumerator.MoveNext());
        }

        [TestMethod]
        public void Enumerator_BeforeFirstMoveNext_Throws()
        {
            Hashtable table = MakeTable(1);
            IDictionaryEnumerator enumerator = (IDictionaryEnumerator)table.GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object key = enumerator.Key;
                Assert.IsNull(key);
            });

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object value = enumerator.Value;
                Assert.IsNull(value);
            });

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                DictionaryEntry entry = enumerator.Entry;
                Assert.IsNull(entry);
            });

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });
        }

        [TestMethod]
        public void Enumerator_AfterEnd_Throws()
        {
            Hashtable table = MakeTable(1);
            IDictionaryEnumerator enumerator = (IDictionaryEnumerator)table.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.IsFalse(enumerator.MoveNext());

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });
        }

        [TestMethod]
        public void Enumerator_Reset()
        {
            Hashtable table = MakeTable(2);
            IEnumerator enumerator = table.GetEnumerator();

            int first = 0;

            while (enumerator.MoveNext())
            {
                first++;
            }

            enumerator.Reset();

            int second = 0;

            while (enumerator.MoveNext())
            {
                second++;
            }

            Assert.AreEqual(2, first);
            Assert.AreEqual(2, second);
        }

        [TestMethod]
        public void Enumerator_ModifiedDuringEnumeration_Throws()
        {
            Hashtable table = MakeTable(3);
            IEnumerator enumerator = table.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());

            table.Add(100, "x");

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                enumerator.MoveNext();
            });

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                enumerator.Reset();
            });
        }

        [TestMethod]
        public void Enumerator_Empty()
        {
            Hashtable table = new Hashtable();
            IEnumerator enumerator = table.GetEnumerator();

            Assert.IsFalse(enumerator.MoveNext());
        }

        [TestMethod]
        public void Growth_ManyEntries()
        {
            Hashtable table = new Hashtable(1);

            for (int i = 0; i < 200; i++)
            {
                table.Add(i, i * 2);
            }

            Assert.AreEqual(200, table.Count);

            for (int i = 0; i < 200; i++)
            {
                Assert.AreEqual(i * 2, (int)table[i]);
            }
        }

        [TestMethod]
        public void Clone_Independent()
        {
            Hashtable table = MakeTable(3);
            Hashtable clone = (Hashtable)table.Clone();

            clone.Add(100, "x");
            table.Remove(0);

            Assert.AreEqual(4, clone.Count);
            Assert.AreEqual(2, table.Count);
            Assert.IsTrue(clone.Contains(0));
            Assert.IsFalse(clone.IsReadOnly);
        }
    }
}
