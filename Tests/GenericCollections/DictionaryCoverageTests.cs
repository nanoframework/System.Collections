// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericCollections
{
    /// <summary>
    /// Tests for <see cref="Dictionary{TKey, TValue}"/>, <see cref="KeyValuePair{TKey, TValue}"/> members and interfaces that were not covered elsewhere.
    /// </summary>
    [TestClass]
    public class DictionaryCoverageTests
    {
        private static Dictionary<int, string> MakeDictionary(int count)
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();

            for (int i = 0; i < count; i++)
            {
                dict.Add(i, "v" + i);
            }

            return dict;
        }

        [TestMethod]
        public void KeyValuePair_Properties()
        {
            KeyValuePair<int, string> pair = new KeyValuePair<int, string>(1, "one");

            Assert.AreEqual(1, pair.Key);
            Assert.AreEqual("one", pair.Value);
        }

        [TestMethod]
        public void KeyValuePair_Default()
        {
            KeyValuePair<int, string> pair = default;

            Assert.AreEqual(0, pair.Key);
            Assert.IsNull(pair.Value);
        }

        [TestMethod]
        public void KeyValuePair_Create()
        {
            KeyValuePair<string, int> pair = KeyValuePair.Create("a", 5);

            Assert.AreEqual("a", pair.Key);
            Assert.AreEqual(5, pair.Value);
        }

        [TestMethod]
        public void KeyValuePair_Deconstruct()
        {
            KeyValuePair<int, string> pair = new KeyValuePair<int, string>(7, "seven");
            int key;
            string value;

            pair.Deconstruct(out key, out value);

            Assert.AreEqual(7, key);
            Assert.AreEqual("seven", value);
        }

        [TestMethod]
        public void Dictionary_IsReadOnly_IsFalse()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();

            Assert.IsFalse(dict.IsReadOnly);
        }

        [TestMethod]
        public void Dictionary_Keys_Enumerate()
        {
            Dictionary<int, string> dict = MakeDictionary(5);
            int sum = 0;
            int count = 0;

            foreach (int key in dict.Keys)
            {
                sum += key;
                count++;
            }

            Assert.AreEqual(5, count);
            Assert.AreEqual(10, sum);
            Assert.AreEqual(5, dict.Keys.Count);
        }

        [TestMethod]
        public void Dictionary_Values_Enumerate()
        {
            Dictionary<int, string> dict = MakeDictionary(3);
            string joined = string.Empty;

            foreach (string value in dict.Values)
            {
                joined += value;
            }

            Assert.AreEqual("v0v1v2", joined);
            Assert.AreEqual(3, dict.Values.Count);
        }

        [TestMethod]
        public void Dictionary_Keys_Values_ReflectChanges()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            Dictionary<int, string>.KeyCollection keys = dict.Keys;
            Dictionary<int, string>.ValueCollection values = dict.Values;

            dict.Add(10, "ten");

            Assert.AreEqual(3, keys.Count);
            Assert.AreEqual(3, values.Count);
            Assert.IsTrue(object.ReferenceEquals(keys, dict.Keys));
            Assert.IsTrue(object.ReferenceEquals(values, dict.Values));
        }

        [TestMethod]
        public void Dictionary_KeyCollection_CopyTo()
        {
            Dictionary<int, string> dict = MakeDictionary(3);
            int[] target = new int[4];

            dict.Keys.CopyTo(target, 1);

            Assert.AreEqual(0, target[0]);
            Assert.AreEqual(0, target[1]);
            Assert.AreEqual(1, target[2]);
            Assert.AreEqual(2, target[3]);
        }

        [TestMethod]
        public void Dictionary_KeyCollection_CopyTo_Invalid_Throws()
        {
            Dictionary<int, string> dict = MakeDictionary(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                dict.Keys.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                dict.Keys.CopyTo(new int[3], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                dict.Keys.CopyTo(new int[3], 1);
            });
        }

        [TestMethod]
        public void Dictionary_ValueCollection_CopyTo()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            string[] target = new string[3];

            dict.Values.CopyTo(target, 1);

            Assert.IsNull(target[0]);
            Assert.AreEqual("v0", target[1]);
            Assert.AreEqual("v1", target[2]);
        }

        [TestMethod]
        public void Dictionary_ValueCollection_CopyTo_Invalid_Throws()
        {
            Dictionary<int, string> dict = MakeDictionary(2);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                dict.Values.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                dict.Values.CopyTo(new string[2], 3);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                dict.Values.CopyTo(new string[2], 1);
            });
        }

        [TestMethod]
        public void Dictionary_KeyAndValueCollections_AreReadOnly()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            ICollection<int> keys = dict.Keys;
            ICollection<string> values = dict.Values;

            Assert.IsTrue(keys.IsReadOnly);
            Assert.IsTrue(values.IsReadOnly);
            Assert.IsTrue(keys.Contains(1));
            Assert.IsFalse(keys.Contains(9));
            Assert.IsTrue(values.Contains("v1"));
            Assert.IsFalse(values.Contains("nope"));

            Assert.ThrowsException(typeof(NotSupportedException), () => { keys.Add(5); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { keys.Clear(); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { keys.Remove(1); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { values.Add("x"); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { values.Clear(); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { values.Remove("v1"); });
        }

        [TestMethod]
        public void Dictionary_KeyCollection_NullDictionary_Throws()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                Dictionary<int, string>.KeyCollection keys = new Dictionary<int, string>.KeyCollection(null);
                Assert.IsNull(keys);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                Dictionary<int, string>.ValueCollection values = new Dictionary<int, string>.ValueCollection(null);
                Assert.IsNull(values);
            });
        }

        [TestMethod]
        public void Dictionary_KeyCollection_Enumerator_NonGenericAndModification()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            IEnumerator enumerator = ((IEnumerable)dict.Keys).GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(0, (int)enumerator.Current);

            dict.Add(50, "x");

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
        public void Dictionary_ValueCollection_Enumerator_NonGenericAndModification()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            IEnumerator enumerator = ((IEnumerable)dict.Values).GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual("v0", (string)enumerator.Current);
            Assert.IsTrue(enumerator.MoveNext());
            Assert.IsFalse(enumerator.MoveNext());

            enumerator.Reset();
            Assert.IsTrue(enumerator.MoveNext());

            dict.Add(10, "ten");

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                enumerator.MoveNext();
            });
        }

        [TestMethod]
        public void Dictionary_Enumerator_CurrentAndReset()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            Dictionary<int, string>.Enumerator enumerator = dict.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(0, enumerator.Current.Key);
            Assert.AreEqual("v0", enumerator.Current.Value);
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(1, enumerator.Current.Key);
            Assert.IsFalse(enumerator.MoveNext());
            enumerator.Dispose();

            IEnumerator reset = ((IEnumerable)dict).GetEnumerator();

            Assert.IsTrue(reset.MoveNext());
            reset.Reset();
            Assert.IsTrue(reset.MoveNext());
            Assert.AreEqual(0, ((KeyValuePair<int, string>)reset.Current).Key);
        }

        [TestMethod]
        public void Dictionary_Enumerator_NonGenericCurrent_OutOfRange_Throws()
        {
            Dictionary<int, string> dict = MakeDictionary(1);
            IEnumerator enumerator = ((IEnumerable)dict).GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });

            Assert.IsTrue(enumerator.MoveNext());
            Assert.IsFalse(enumerator.MoveNext());

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });
        }

        [TestMethod]
        public void Dictionary_Enumerator_AddDuringEnumeration_Throws()
        {
            Dictionary<int, string> dict = MakeDictionary(3);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                foreach (KeyValuePair<int, string> pair in dict)
                {
                    dict.Add(pair.Key + 100, "x");
                }
            });
        }

        [TestMethod]
        public void Dictionary_Enumerator_RemoveDuringEnumeration_IsAllowed()
        {
            Dictionary<int, string> dict = MakeDictionary(5);
            int visited = 0;

            foreach (KeyValuePair<int, string> pair in dict)
            {
                Assert.IsTrue(dict.Remove(pair.Key));
                visited++;
            }

            Assert.AreEqual(5, visited);
            Assert.AreEqual(0, dict.Count);
        }

        [TestMethod]
        public void Dictionary_Enumerator_ClearDuringEnumeration_IsAllowed()
        {
            Dictionary<int, string> dict = MakeDictionary(5);
            int visited = 0;

            foreach (KeyValuePair<int, string> pair in dict)
            {
                dict.Clear();
                visited++;
            }

            Assert.AreEqual(1, visited);
            Assert.AreEqual(0, dict.Count);
        }

        [TestMethod]
        public void Dictionary_Enumerator_OverwriteDuringEnumeration_IsAllowed()
        {
            Dictionary<int, string> dict = MakeDictionary(3);
            int visited = 0;

            foreach (int key in dict.Keys)
            {
                dict[key] = "changed";
                visited++;
            }

            Assert.AreEqual(3, visited);
            Assert.AreEqual("changed", dict[2]);
        }

        [TestMethod]
        public void Dictionary_Enumerator_SkipsRemovedEntries()
        {
            Dictionary<int, string> dict = MakeDictionary(5);
            dict.Remove(1);
            dict.Remove(3);

            int count = 0;
            int sum = 0;

            foreach (KeyValuePair<int, string> pair in dict)
            {
                count++;
                sum += pair.Key;
            }

            Assert.AreEqual(3, count);
            Assert.AreEqual(6, sum);
        }

        [TestMethod]
        public void Dictionary_Remove_ReusesFreeList()
        {
            Dictionary<int, string> dict = MakeDictionary(4);

            dict.Remove(1);
            dict.Remove(2);
            dict.Add(100, "a");
            dict.Add(200, "b");

            Assert.AreEqual(4, dict.Count);
            Assert.AreEqual("a", dict[100]);
            Assert.AreEqual("b", dict[200]);
            Assert.IsFalse(dict.ContainsKey(1));
            Assert.IsFalse(dict.ContainsKey(2));
        }

        [TestMethod]
        public void Dictionary_Remove_NullKey_Throws()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                dict.Remove(null);
            });
        }

        [TestMethod]
        public void Dictionary_Remove_OnEmpty_ReturnsFalse()
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();

            Assert.IsFalse(dict.Remove(1));
        }

        [TestMethod]
        public void Dictionary_ContainsKey_NullKey_Throws()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                bool result = dict.ContainsKey(null);
                Assert.IsFalse(result);
            });
        }

        [TestMethod]
        public void Dictionary_TryGetValue_NullKey_Throws()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int value;
                bool result = dict.TryGetValue(null, out value);
                Assert.IsFalse(result);
            });
        }

        [TestMethod]
        public void Dictionary_Indexer_NullKey_Throws()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int value = dict[null];
                Assert.AreEqual(0, value);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                dict[null] = 1;
            });
        }

        [TestMethod]
        public void Dictionary_Constructor_FromDictionary_IsIndependentCopy()
        {
            Dictionary<int, string> source = MakeDictionary(2);

            Dictionary<int, string> copy = new Dictionary<int, string>(source);

            Assert.AreEqual(2, copy.Count);
            Assert.IsFalse(object.ReferenceEquals(source, copy));

            copy.Add(10, "x");
            Assert.AreEqual(2, source.Count);
        }

        [TestMethod]
        public void Dictionary_Clear_ThenReuse()
        {
            Dictionary<int, string> dict = MakeDictionary(5);

            dict.Clear();
            dict.Clear();

            Assert.AreEqual(0, dict.Count);
            Assert.IsFalse(dict.ContainsKey(1));

            dict.Add(1, "again");
            Assert.AreEqual("again", dict[1]);
            Assert.AreEqual(1, dict.Count);
        }

        [TestMethod]
        public void Dictionary_CopyTo_WithOffset()
        {
            Dictionary<int, string> dict = MakeDictionary(2);
            KeyValuePair<int, string>[] target = new KeyValuePair<int, string>[3];

            dict.CopyTo(target, 1);

            Assert.AreEqual(0, target[0].Key);
            Assert.IsNull(target[0].Value);
            Assert.AreEqual(0, target[1].Key);
            Assert.AreEqual("v0", target[1].Value);
            Assert.AreEqual(1, target[2].Key);
        }

        [TestMethod]
        public void Dictionary_CopyTo_IndexOutOfRange_Throws()
        {
            Dictionary<int, string> dict = MakeDictionary(2);

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                dict.CopyTo(new KeyValuePair<int, string>[2], -1);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                dict.CopyTo(new KeyValuePair<int, string>[2], 3);
            });
        }

        [TestMethod]
        public void Dictionary_IDictionary_Interface()
        {
            IDictionary<int, string> dict = new Dictionary<int, string>();

            dict.Add(1, "one");
            dict[2] = "two";

            Assert.AreEqual(2, dict.Count);
            Assert.IsTrue(dict.ContainsKey(2));
            Assert.AreEqual(2, dict.Keys.Count);
            Assert.AreEqual(2, dict.Values.Count);
            Assert.IsFalse(dict.IsReadOnly);

            string value;
            Assert.IsTrue(dict.TryGetValue(1, out value));
            Assert.AreEqual("one", value);
            Assert.IsTrue(dict.Remove(1));
            Assert.AreEqual(1, dict.Count);
        }

        [TestMethod]
        public void Dictionary_ICollectionOfKeyValuePair_Add()
        {
            ICollection<KeyValuePair<int, string>> dict = new Dictionary<int, string>();

            dict.Add(new KeyValuePair<int, string>(1, "one"));

            Assert.AreEqual(1, dict.Count);
            Assert.IsTrue(dict.Contains(new KeyValuePair<int, string>(1, "one")));
            Assert.IsFalse(dict.Contains(new KeyValuePair<int, string>(1, "other")));
            Assert.IsFalse(dict.Contains(new KeyValuePair<int, string>(2, "one")));
            Assert.IsFalse(dict.Remove(new KeyValuePair<int, string>(2, "one")));

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                dict.Add(new KeyValuePair<int, string>(1, "dup"));
            });
        }

        [TestMethod]
        public void Dictionary_IReadOnlyDictionary_Interface()
        {
            IReadOnlyDictionary<int, string> dict = MakeDictionary(3);

            Assert.AreEqual(3, dict.Count);
            Assert.AreEqual("v2", dict[2]);
            Assert.IsTrue(dict.ContainsKey(1));
            Assert.IsFalse(dict.ContainsKey(7));

            string value;
            Assert.IsTrue(dict.TryGetValue(0, out value));
            Assert.AreEqual("v0", value);

            int keyCount = 0;

            foreach (int key in dict.Keys)
            {
                keyCount++;
            }

            int valueCount = 0;

            foreach (string v in dict.Values)
            {
                valueCount++;
            }

            Assert.AreEqual(3, keyCount);
            Assert.AreEqual(3, valueCount);
        }

        [TestMethod]
        public void Dictionary_NullValues_AreAllowed()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();

            dict.Add(1, null);

            string value = "x";
            Assert.IsTrue(dict.TryGetValue(1, out value));
            Assert.IsNull(value);
            Assert.IsTrue(dict.ContainsValue(null));
        }

        [TestMethod]
        public void Dictionary_StructKeysAndValues()
        {
            Dictionary<long, double> dict = new Dictionary<long, double>();

            for (long i = 0; i < 40; i++)
            {
                dict[i * 1000000000L] = i * 0.5;
            }

            Assert.AreEqual(40, dict.Count);
            Assert.AreEqual(19.5, dict[39 * 1000000000L]);
            Assert.IsTrue(dict.ContainsValue(10.0));
        }

        [TestMethod]
        public void Dictionary_ManyCollidingBuckets()
        {
            // keys that share hash buckets (multiples of a prime-sized table)
            Dictionary<int, int> dict = new Dictionary<int, int>(3);

            for (int i = 0; i < 100; i++)
            {
                dict.Add(i * 3, i);
            }

            for (int i = 0; i < 100; i += 2)
            {
                Assert.IsTrue(dict.Remove(i * 3));
            }

            for (int i = 1; i < 100; i += 2)
            {
                Assert.AreEqual(i, dict[i * 3]);
            }

            Assert.AreEqual(50, dict.Count);
        }

        [TestMethod]
        public void KeyValuePair_ToString()
        {
            Assert.AreEqual("[a, 3]", new KeyValuePair<string, int>("a", 3).ToString());
            Assert.AreEqual("[, 3]", new KeyValuePair<string, int>(null, 3).ToString());
            Assert.AreEqual("[1, ]", new KeyValuePair<int, string>(1, null).ToString());
        }

        [TestMethod]
        public void KeyNotFoundException_Constructors()
        {
            Exception inner = new ArgumentException();

            Assert.IsNotNull(new KeyNotFoundException());
            Assert.AreEqual("text", new KeyNotFoundException("text").Message);

            KeyNotFoundException wrapped = new KeyNotFoundException("outer", inner);

            Assert.AreEqual("outer", wrapped.Message);
            Assert.IsTrue(object.ReferenceEquals(inner, wrapped.InnerException));
        }
    }
}
