// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericCollections
{
    /// <summary>
    /// Tests for <see cref="List{T}"/> members and interfaces that were not covered elsewhere.
    /// </summary>
    [TestClass]
    public class ListCoverageTests
    {
        private static List<int> MakeList(int count)
        {
            List<int> list = new List<int>();

            for (int i = 0; i < count; i++)
            {
                list.Add(i);
            }

            return list;
        }

        [TestMethod]
        public void List_CopyTo_RangeOverload()
        {
            List<int> list = MakeList(6);
            int[] target = new int[5];

            list.CopyTo(2, target, 1, 3);

            Assert.AreEqual(0, target[0]);
            Assert.AreEqual(2, target[1]);
            Assert.AreEqual(3, target[2]);
            Assert.AreEqual(4, target[3]);
            Assert.AreEqual(0, target[4]);
        }

        [TestMethod]
        public void List_CopyTo_RangeOverload_ZeroCount()
        {
            List<int> list = MakeList(3);
            int[] target = new int[3];

            list.CopyTo(3, target, 0, 0);

            Assert.AreEqual(0, target[0]);
        }

        [TestMethod]
        public void List_CopyTo_RangeOverload_Invalid_Throws()
        {
            List<int> list = MakeList(3);
            int[] target = new int[10];

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.CopyTo(2, target, 0, 2);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list.CopyTo(0, null, 0, 1);
            });
        }

        [TestMethod]
        public void List_CopyTo_NoIndexOverload()
        {
            List<int> list = MakeList(3);
            int[] target = new int[3];

            list.CopyTo(target);

            Assert.AreEqual(0, target[0]);
            Assert.AreEqual(1, target[1]);
            Assert.AreEqual(2, target[2]);
        }

        [TestMethod]
        public void List_CopyTo_TargetTooSmall_Throws()
        {
            List<int> list = MakeList(3);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.CopyTo(new int[2], 0);
            });
        }

        [TestMethod]
        public void List_CopyTo_NullArray_Throws()
        {
            List<int> list = MakeList(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list.CopyTo(null, 0);
            });
        }

        [TestMethod]
        public void List_ICollection_CopyTo()
        {
            List<int> list = MakeList(3);
            ICollection collection = list;
            int[] target = new int[4];

            collection.CopyTo(target, 1);

            Assert.AreEqual(0, target[0]);
            Assert.AreEqual(0, target[1]);
            Assert.AreEqual(1, target[2]);
            Assert.AreEqual(2, target[3]);
        }

        [TestMethod]
        public void List_ICollection_CopyTo_WrongArrayType_Throws()
        {
            ICollection collection = MakeList(2);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                collection.CopyTo(new string[2], 0);
            });
        }

        [TestMethod]
        public void List_ICollection_Properties()
        {
            List<int> list = MakeList(2);
            ICollection collection = list;

            Assert.AreEqual(2, collection.Count);
            Assert.IsFalse(collection.IsSynchronized);
            Assert.IsNotNull(collection.SyncRoot);
            Assert.IsTrue(object.ReferenceEquals(list, collection.SyncRoot));
        }

        [TestMethod]
        public void List_IList_Properties()
        {
            IList list = MakeList(2);

            Assert.IsFalse(list.IsFixedSize);
            Assert.IsFalse(list.IsReadOnly);
            Assert.IsFalse(((ICollection<int>)list).IsReadOnly);
        }

        [TestMethod]
        public void List_NonGenericIList_Add_ReturnsIndex()
        {
            IList list = new List<int>();

            int first = list.Add(10);
            int second = list.Add(20);

            Assert.AreEqual(0, first);
            Assert.AreEqual(1, second);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(20, list[1]);
        }

        [TestMethod]
        public void List_NonGenericIList_Add_WrongType_Throws()
        {
            IList list = new List<int>();

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Add("text");
            });
        }

        [TestMethod]
        public void List_NonGenericIList_Contains_IndexOf_Remove()
        {
            IList list = new List<int>();
            list.Add(5);
            list.Add(6);

            Assert.IsTrue(list.Contains(6));
            Assert.IsFalse(list.Contains(7));
            Assert.IsFalse(list.Contains("text"));
            Assert.IsFalse(list.Contains(null));
            Assert.AreEqual(1, list.IndexOf(6));
            Assert.AreEqual(-1, list.IndexOf(7));
            Assert.AreEqual(-1, list.IndexOf("text"));

            list.Remove(5);
            list.Remove("text");

            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(6, list[0]);
        }

        [TestMethod]
        public void List_NonGenericIList_Insert()
        {
            IList list = new List<int>();
            list.Add(1);
            list.Add(3);

            list.Insert(1, 2);

            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(2, list[1]);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list.Insert(0, null);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Insert(0, "text");
            });
        }

        [TestMethod]
        public void List_NonGenericIList_IndexerSet()
        {
            IList list = new List<int>();
            list.Add(1);

            list[0] = 99;

            Assert.AreEqual(99, list[0]);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list[0] = "text";
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list[5] = 1;
            });
        }

        [TestMethod]
        public void List_NonGenericIList_ReferenceTypeAcceptsNull()
        {
            IList list = new List<string>();

            list.Add(null);

            Assert.AreEqual(1, list.Count);
            Assert.IsNull(list[0]);
            Assert.IsTrue(list.Contains(null));
            Assert.AreEqual(0, list.IndexOf(null));
        }

        [TestMethod]
        public void List_IReadOnlyList()
        {
            IReadOnlyList<int> readOnly = MakeList(3);

            Assert.AreEqual(3, readOnly.Count);
            Assert.AreEqual(2, readOnly[2]);

            int sum = 0;

            foreach (int item in readOnly)
            {
                sum += item;
            }

            Assert.AreEqual(3, sum);
        }

        [TestMethod]
        public void List_IReadOnlyList_Covariance()
        {
            List<string> strings = new List<string>();
            strings.Add("a");

            IReadOnlyList<object> objects = strings;

            Assert.AreEqual(1, objects.Count);
            Assert.AreEqual("a", (string)objects[0]);
        }

        [TestMethod]
        public void List_Capacity_GrowsByDoubling()
        {
            List<int> list = new List<int>();

            Assert.AreEqual(0, list.Capacity);

            list.Add(1);
            Assert.AreEqual(4, list.Capacity);

            for (int i = 0; i < 4; i++)
            {
                list.Add(i);
            }

            Assert.AreEqual(8, list.Capacity);
        }

        [TestMethod]
        public void List_Capacity_SetToZeroOnEmptyAndShrink()
        {
            List<int> list = new List<int>(10);

            list.Capacity = 0;
            Assert.AreEqual(0, list.Capacity);

            list.Add(1);
            list.Add(2);
            list.Capacity = 2;

            Assert.AreEqual(2, list.Capacity);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(2, list[1]);
        }

        [TestMethod]
        public void List_Indexer_NegativeIndex_Throws()
        {
            List<int> list = MakeList(2);

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int value = list[-1];
                Assert.AreEqual(0, value);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list[-1] = 1;
            });
        }

        [TestMethod]
        public void List_Remove_ReturnsFalseWhenMissing()
        {
            List<string> list = new List<string>();
            list.Add("a");
            list.Add(null);

            Assert.IsFalse(list.Remove("z"));
            Assert.IsTrue(list.Remove(null));
            Assert.IsTrue(list.Remove("a"));
            Assert.AreEqual(0, list.Count);
        }

        [TestMethod]
        public void List_Insert_NegativeIndex_Throws()
        {
            List<int> list = MakeList(2);

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.Insert(-1, 5);
            });
        }

        [TestMethod]
        public void List_Insert_TriggersGrowth()
        {
            List<int> list = MakeList(4);

            list.Insert(2, 100);

            Assert.AreEqual(5, list.Count);
            Assert.AreEqual(100, list[2]);
            Assert.AreEqual(2, list[3]);
            Assert.AreEqual(3, list[4]);
        }

        [TestMethod]
        public void List_Enumerator_CurrentAndMoveNext()
        {
            List<int> list = MakeList(2);
            List<int>.Enumerator enumerator = list.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(0, enumerator.Current);
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(1, enumerator.Current);
            Assert.IsFalse(enumerator.MoveNext());
            Assert.IsFalse(enumerator.MoveNext());
            enumerator.Dispose();
        }

        [TestMethod]
        public void List_Enumerator_NonGenericCurrent_BeforeStartAndAfterEnd_Throws()
        {
            List<int> list = MakeList(1);
            IEnumerator enumerator = ((IEnumerable)list).GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(0, (int)enumerator.Current);
            Assert.IsFalse(enumerator.MoveNext());

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object current = enumerator.Current;
                Assert.IsNull(current);
            });
        }

        [TestMethod]
        public void List_Enumerator_Reset_AfterModification_Throws()
        {
            List<int> list = MakeList(2);
            IEnumerator enumerator = ((IEnumerable)list).GetEnumerator();

            list.Add(5);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                enumerator.Reset();
            });
        }

        [TestMethod]
        public void List_IEnumerableOfT_GetEnumerator()
        {
            IEnumerable<int> source = MakeList(3);
            int count = 0;

            using (IEnumerator<int> enumerator = source.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Assert.AreEqual(count, enumerator.Current);
                    count++;
                }
            }

            Assert.AreEqual(3, count);
        }

        [TestMethod]
        public void List_Constructor_FromList_IsIndependentCopy()
        {
            List<int> source = MakeList(5);
            List<int> copy = new List<int>(source);

            Assert.AreEqual(5, copy.Count);
            Assert.IsFalse(object.ReferenceEquals(source, copy));

            copy.Add(99);
            Assert.AreEqual(5, source.Count);
        }

        [TestMethod]
        public void List_ToArray_ReturnsCopy()
        {
            List<int> list = MakeList(3);

            int[] array = list.ToArray();
            array[0] = 99;

            Assert.AreEqual(0, list[0]);
            Assert.AreEqual(3, array.Length);
        }

        [TestMethod]
        public void List_Clear_ReferenceTypes_ThenReuse()
        {
            List<string> list = new List<string>();
            list.Add("a");
            list.Add("b");

            list.Clear();

            Assert.AreEqual(0, list.Count);

            list.Add("c");
            Assert.AreEqual("c", list[0]);
        }

        [TestMethod]
        public void List_IList_Generic_Members()
        {
            IList<int> list = new List<int>();

            list.Add(1);
            list.Add(3);
            list.Insert(1, 2);

            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(1, list.IndexOf(2));
            Assert.IsTrue(list.Contains(3));
            Assert.IsFalse(list.IsReadOnly);

            list.RemoveAt(0);
            Assert.IsTrue(list.Remove(3));
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(2, list[0]);

            list.Clear();
            Assert.AreEqual(0, list.Count);
        }

        [TestMethod]
        public void List_CopyTo_NegativeValues_Throws()
        {
            List<int> list = MakeList(3);
            int[] target = new int[5];

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.CopyTo(target, -1);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.CopyTo(-1, target, 0, 1);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.CopyTo(0, target, -1, 1);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.CopyTo(0, target, 0, -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.CopyTo(0, target, 4, 2);
            });
        }

        [TestMethod]
        public void List_ICollection_CopyTo_Invalid_Throws()
        {
            ICollection collection = MakeList(3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                collection.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                collection.CopyTo(new int[3], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                collection.CopyTo(new int[3], 1);
            });
        }

        [TestMethod]
        public void List_NonGenericIList_NullIntoValueTypeList_Throws()
        {
            IList list = new List<int>();
            list.Add(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list.Add(null);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list[0] = null;
            });

            Assert.AreEqual(1, list.Count);
        }
    }
}
