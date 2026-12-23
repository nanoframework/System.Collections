// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections.Generic;

namespace GenericCollections
{
    [TestClass]
    public class ListSortSearchTests
    {
        private class DescendingComparer : IComparer<int>
        {
            public int Compare(int x, int y) => y < x ? -1 : (y > x ? 1 : 0);
        }

        private class Person
        {
            public string Name;
            public int Age;

            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }

        private static List<int> MakeList(params int[] values)
        {
            List<int> list = new List<int>();

            for (int i = 0; i < values.Length; i++)
            {
                list.Add(values[i]);
            }

            return list;
        }

        private static void AssertSorted(List<int> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                Assert.IsTrue(list[i - 1] <= list[i]);
            }
        }

        // pseudo random but deterministic
        private static List<int> MakeRandom(int count, int seed)
        {
            List<int> list = new List<int>();
            int value = seed;

            for (int i = 0; i < count; i++)
            {
                value = (value * 1103515245 + 12345) & 0x7FFFFFFF;
                list.Add(value % 1000);
            }

            return list;
        }

        // -----------------------------------------------------------------------
        // Sort
        // -----------------------------------------------------------------------

        [TestMethod]
        public void List_Sort_Empty()
        {
            List<int> list = new List<int>();

            list.Sort();

            Assert.AreEqual(0, list.Count);
        }

        [TestMethod]
        public void List_Sort_SingleItem()
        {
            List<int> list = MakeList(42);

            list.Sort();

            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(42, list[0]);
        }

        [TestMethod]
        public void List_Sort_TwoItems()
        {
            List<int> list = MakeList(2, 1);

            list.Sort();

            Assert.AreEqual(1, list[0]);
            Assert.AreEqual(2, list[1]);
        }

        [TestMethod]
        public void List_Sort_Int_Default()
        {
            List<int> list = MakeList(5, 3, 8, 1, 9, 2, 7);

            list.Sort();

            int[] expected = new int[] { 1, 2, 3, 5, 7, 8, 9 };
            Assert.AreEqual(expected.Length, list.Count);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_AlreadySorted()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5);

            list.Sort();

            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(i + 1, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_ReverseSorted()
        {
            List<int> list = MakeList(5, 4, 3, 2, 1);

            list.Sort();

            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(i + 1, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_Duplicates()
        {
            List<int> list = MakeList(3, 1, 3, 2, 1, 3, 2, 2);

            list.Sort();

            int[] expected = new int[] { 1, 1, 2, 2, 2, 3, 3, 3 };

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_AllEqual()
        {
            List<int> list = MakeList(7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7);

            list.Sort();

            Assert.AreEqual(20, list.Count);

            for (int i = 0; i < list.Count; i++)
            {
                Assert.AreEqual(7, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_NegativeNumbers()
        {
            List<int> list = MakeList(0, -5, 5, -1, 1, int.MinValue, int.MaxValue);

            list.Sort();

            Assert.AreEqual(int.MinValue, list[0]);
            Assert.AreEqual(-5, list[1]);
            Assert.AreEqual(-1, list[2]);
            Assert.AreEqual(0, list[3]);
            Assert.AreEqual(1, list[4]);
            Assert.AreEqual(5, list[5]);
            Assert.AreEqual(int.MaxValue, list[6]);
        }

        [TestMethod]
        public void List_Sort_Strings()
        {
            List<string> list = new List<string>();
            list.Add("pear");
            list.Add("apple");
            list.Add("fig");
            list.Add("banana");

            list.Sort();

            Assert.AreEqual("apple", list[0]);
            Assert.AreEqual("banana", list[1]);
            Assert.AreEqual("fig", list[2]);
            Assert.AreEqual("pear", list[3]);
        }

        [TestMethod]
        public void List_Sort_Strings_WithNulls()
        {
            List<string> list = new List<string>();
            list.Add("b");
            list.Add(null);
            list.Add("a");
            list.Add(null);

            list.Sort();

            Assert.IsNull(list[0]);
            Assert.IsNull(list[1]);
            Assert.AreEqual("a", list[2]);
            Assert.AreEqual("b", list[3]);
        }

        [TestMethod]
        public void List_Sort_NotComparable_Throws()
        {
            List<Person> list = new List<Person>();
            list.Add(new Person("a", 1));
            list.Add(new Person("b", 2));

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                list.Sort();
            });
        }

        [TestMethod]
        public void List_Sort_LargeRandom_UsesHeapSortPath()
        {
            List<int> list = MakeRandom(500, 7);
            long sumBefore = 0;

            for (int i = 0; i < list.Count; i++)
            {
                sumBefore += list[i];
            }

            list.Sort();

            long sumAfter = 0;

            for (int i = 0; i < list.Count; i++)
            {
                sumAfter += list[i];
            }

            Assert.AreEqual(500, list.Count);
            Assert.AreEqual(sumBefore, sumAfter);
            AssertSorted(list);
        }

        [TestMethod]
        public void List_Sort_ThresholdBoundaries()
        {
            // 16 is the insertion sort limit; 17 and above use heapsort
            int[] sizes = new int[] { 2, 15, 16, 17, 18, 33, 100 };

            for (int s = 0; s < sizes.Length; s++)
            {
                List<int> list = MakeRandom(sizes[s], sizes[s]);

                list.Sort();

                Assert.AreEqual(sizes[s], list.Count);
                AssertSorted(list);
            }
        }

        [TestMethod]
        public void List_Sort_LargeReverseAndSorted()
        {
            List<int> descending = new List<int>();
            List<int> ascending = new List<int>();

            for (int i = 0; i < 64; i++)
            {
                descending.Add(64 - i);
                ascending.Add(i);
            }

            descending.Sort();
            ascending.Sort();

            AssertSorted(descending);
            AssertSorted(ascending);
            Assert.AreEqual(1, descending[0]);
            Assert.AreEqual(64, descending[63]);
        }

        [TestMethod]
        public void List_Sort_Comparison()
        {
            List<int> list = MakeList(1, 5, 3, 4, 2);

            list.Sort((x, y) => y - x);

            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(5 - i, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_Comparison_Null_Throws()
        {
            List<int> list = MakeList(1, 2);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                list.Sort((Comparison<int>)null);
            });
        }

        [TestMethod]
        public void List_Sort_Comparison_ReferenceType()
        {
            List<Person> list = new List<Person>();
            list.Add(new Person("c", 30));
            list.Add(new Person("a", 10));
            list.Add(new Person("b", 20));

            list.Sort((x, y) => x.Age - y.Age);

            Assert.AreEqual("a", list[0].Name);
            Assert.AreEqual("b", list[1].Name);
            Assert.AreEqual("c", list[2].Name);
        }

        [TestMethod]
        public void List_Sort_IComparer()
        {
            List<int> list = MakeList(1, 5, 3, 4, 2);

            list.Sort(new DescendingComparer());

            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(5 - i, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_IComparer_Null_UsesDefault()
        {
            List<int> list = MakeList(3, 1, 2);

            list.Sort((IComparer<int>)null);

            Assert.AreEqual(1, list[0]);
            Assert.AreEqual(2, list[1]);
            Assert.AreEqual(3, list[2]);
        }

        [TestMethod]
        public void List_Sort_IComparer_Large()
        {
            List<int> list = MakeRandom(200, 3);

            list.Sort(new DescendingComparer());

            for (int i = 1; i < list.Count; i++)
            {
                Assert.IsTrue(list[i - 1] >= list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_Range()
        {
            List<int> list = MakeList(9, 8, 5, 4, 3, 2, 1, 0);

            list.Sort(2, 4, null);

            // elements 2..5 sorted, the rest untouched
            Assert.AreEqual(9, list[0]);
            Assert.AreEqual(8, list[1]);
            Assert.AreEqual(2, list[2]);
            Assert.AreEqual(3, list[3]);
            Assert.AreEqual(4, list[4]);
            Assert.AreEqual(5, list[5]);
            Assert.AreEqual(1, list[6]);
            Assert.AreEqual(0, list[7]);
        }

        [TestMethod]
        public void List_Sort_Range_Large_LeavesOutsideUntouched()
        {
            List<int> list = new List<int>();

            for (int i = 0; i < 60; i++)
            {
                list.Add(100 - i);
            }

            list.Sort(10, 40, Comparer<int>.Default);

            for (int i = 0; i < 10; i++)
            {
                Assert.AreEqual(100 - i, list[i]);
            }

            for (int i = 11; i < 50; i++)
            {
                Assert.IsTrue(list[i - 1] <= list[i]);
            }

            for (int i = 50; i < 60; i++)
            {
                Assert.AreEqual(100 - i, list[i]);
            }
        }

        [TestMethod]
        public void List_Sort_Range_ZeroAndOneCount()
        {
            List<int> list = MakeList(3, 2, 1);

            list.Sort(0, 0, null);
            list.Sort(1, 1, null);
            list.Sort(3, 0, null);

            Assert.AreEqual(3, list[0]);
            Assert.AreEqual(2, list[1]);
            Assert.AreEqual(1, list[2]);
        }

        [TestMethod]
        public void List_Sort_Range_Invalid_Throws()
        {
            List<int> list = MakeList(3, 2, 1);

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.Sort(-1, 1, null);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                list.Sort(0, -1, null);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Sort(1, 3, null);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Sort(4, 0, null);
            });
        }

        [TestMethod]
        public void List_Sort_IncrementsVersion_EnumeratorThrows()
        {
            List<int> list = MakeList(3, 2, 1);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                foreach (int item in list)
                {
                    list.Sort();
                }
            });
        }

        [TestMethod]
        public void List_Sort_ComparerThrows_Propagates()
        {
            List<int> list = MakeList(3, 2, 1);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                list.Sort((x, y) => throw new InvalidOperationException());
            });
        }

        private class ThrowingComparer : IComparer<int>
        {
            private int _callsLeft;

            public ThrowingComparer(int callsBeforeThrow)
            {
                _callsLeft = callsBeforeThrow;
            }

            public int Compare(int x, int y)
            {
                if (_callsLeft-- <= 0)
                {
                    throw new Exception();
                }

                return x < y ? -1 : (x > y ? 1 : 0);
            }
        }

        private class IndexOutOfRangeComparer : IComparer<int>
        {
            public int Compare(int x, int y) => throw new IndexOutOfRangeException();
        }

        private static void AssertSameItems(List<int> list, int count)
        {
            // the list was built from 0..count-1, in any order
            Assert.AreEqual(count, list.Count);

            bool[] seen = new bool[count];

            for (int i = 0; i < list.Count; i++)
            {
                Assert.IsFalse(seen[list[i]]);
                seen[list[i]] = true;
            }
        }

        private static List<int> MakeShuffled(int count)
        {
            List<int> list = new List<int>();

            for (int i = 0; i < count; i++)
            {
                list.Add((i * 7) % count);
            }

            return list;
        }

        [TestMethod]
        public void List_Sort_ComparerThrowsIndexOutOfRange_ThrowsArgumentException()
        {
            List<int> list = MakeList(3, 2, 1);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Sort((x, y) => throw new IndexOutOfRangeException());
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                list.Sort(new IndexOutOfRangeComparer());
            });
        }

        [TestMethod]
        public void List_Sort_ComparerThrows_KeepsAllItems()
        {
            // 10 items use insertion sort, 30 use heap sort; both make at least count - 1 comparisons
            for (int count = 10; count <= 30; count += 20)
            {
                for (int calls = 0; calls < count - 1; calls += 2)
                {
                    List<int> list = MakeShuffled(count);

                    Assert.ThrowsException(typeof(InvalidOperationException), () =>
                    {
                        list.Sort(new ThrowingComparer(calls));
                    });

                    AssertSameItems(list, count);
                }
            }
        }

        [TestMethod]
        public void List_Sort_ComparerThrows_InvalidatesEnumerator()
        {
            List<int> list = MakeList(3, 2, 1);
            IEnumerator<int> enumerator = list.GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                list.Sort(new ThrowingComparer(1));
            });

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                bool moved = enumerator.MoveNext();
                Assert.IsTrue(moved);
            });
        }

        // -----------------------------------------------------------------------
        // BinarySearch
        // -----------------------------------------------------------------------

        [TestMethod]
        public void List_BinarySearch_Empty()
        {
            List<int> list = new List<int>();

            Assert.AreEqual(~0, list.BinarySearch(1));
        }

        [TestMethod]
        public void List_BinarySearch_Found()
        {
            List<int> list = MakeList(1, 3, 5, 7, 9, 11);

            Assert.AreEqual(0, list.BinarySearch(1));
            Assert.AreEqual(2, list.BinarySearch(5));
            Assert.AreEqual(5, list.BinarySearch(11));
        }

        [TestMethod]
        public void List_BinarySearch_NotFound_ReturnsComplementOfInsertionPoint()
        {
            List<int> list = MakeList(1, 3, 5, 7, 9, 11);

            Assert.AreEqual(~0, list.BinarySearch(0));
            Assert.AreEqual(~1, list.BinarySearch(2));
            Assert.AreEqual(~3, list.BinarySearch(6));
            Assert.AreEqual(~6, list.BinarySearch(12));
        }

        [TestMethod]
        public void List_BinarySearch_SingleItem()
        {
            List<int> list = MakeList(5);

            Assert.AreEqual(0, list.BinarySearch(5));
            Assert.AreEqual(~0, list.BinarySearch(4));
            Assert.AreEqual(~1, list.BinarySearch(6));
        }

        [TestMethod]
        public void List_BinarySearch_Duplicates_ReturnsAMatch()
        {
            List<int> list = MakeList(1, 2, 2, 2, 3);

            int index = list.BinarySearch(2);

            Assert.IsTrue(index >= 1 && index <= 3);
            Assert.AreEqual(2, list[index]);
        }

        [TestMethod]
        public void List_BinarySearch_Strings()
        {
            List<string> list = new List<string>();
            list.Add("a");
            list.Add("c");
            list.Add("e");

            Assert.AreEqual(1, list.BinarySearch("c"));
            Assert.AreEqual(~1, list.BinarySearch("b"));
            Assert.AreEqual(~0, list.BinarySearch(null));
        }

        [TestMethod]
        public void List_BinarySearch_WithComparer()
        {
            List<int> list = MakeList(9, 7, 5, 3, 1);
            DescendingComparer comparer = new DescendingComparer();

            Assert.AreEqual(2, list.BinarySearch(5, comparer));
            Assert.AreEqual(~2, list.BinarySearch(6, comparer));
        }

        [TestMethod]
        public void List_BinarySearch_NullComparer_UsesDefault()
        {
            List<int> list = MakeList(1, 2, 3);

            Assert.AreEqual(1, list.BinarySearch(2, null));
        }

        [TestMethod]
        public void List_BinarySearch_Range()
        {
            List<int> list = MakeList(1, 3, 5, 7, 9, 11);

            Assert.AreEqual(3, list.BinarySearch(2, 3, 7, null));
            // 1 exists outside the range, so it is not found: insertion point is the range start
            Assert.AreEqual(~2, list.BinarySearch(2, 3, 1, null));
            Assert.AreEqual(~5, list.BinarySearch(2, 3, 11, null));
            Assert.AreEqual(~2, list.BinarySearch(2, 0, 7, null));
        }

        [TestMethod]
        public void List_BinarySearch_Range_Invalid_Throws()
        {
            List<int> list = MakeList(1, 2, 3);

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.BinarySearch(-1, 1, 1, null);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.BinarySearch(0, -1, 1, null);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                int result = list.BinarySearch(2, 2, 1, null);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void List_BinarySearch_NotComparable_Throws()
        {
            List<Person> list = new List<Person>();
            list.Add(new Person("a", 1));

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                int result = list.BinarySearch(new Person("b", 2));
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void List_BinarySearch_AfterSort()
        {
            List<int> list = MakeRandom(100, 11);
            list.Sort();

            for (int i = 0; i < list.Count; i++)
            {
                int index = list.BinarySearch(list[i]);

                Assert.IsTrue(index >= 0);
                Assert.AreEqual(list[i], list[index]);
            }
        }

        // -----------------------------------------------------------------------
        // Find / FindIndex / FindLast / FindAll / Exists / TrueForAll
        // -----------------------------------------------------------------------

        [TestMethod]
        public void List_Find()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            Assert.AreEqual(2, list.Find(x => x % 2 == 0));
            Assert.AreEqual(0, list.Find(x => x > 100));
        }

        [TestMethod]
        public void List_Find_Empty()
        {
            List<int> list = new List<int>();

            Assert.AreEqual(0, list.Find(x => true));
        }

        [TestMethod]
        public void List_Find_ReferenceType()
        {
            List<Person> list = new List<Person>();
            list.Add(new Person("a", 10));
            list.Add(new Person("b", 20));
            list.Add(null);

            Person found = list.Find(p => p != null && p.Age == 20);
            Person missing = list.Find(p => p != null && p.Age == 99);

            Assert.IsNotNull(found);
            Assert.AreEqual("b", found.Name);
            Assert.IsNull(missing);
        }

        [TestMethod]
        public void List_Find_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int result = list.Find(null);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void List_FindIndex()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            Assert.AreEqual(1, list.FindIndex(x => x % 2 == 0));
            Assert.AreEqual(-1, list.FindIndex(x => x > 100));
        }

        [TestMethod]
        public void List_FindIndex_Empty()
        {
            List<int> list = new List<int>();

            Assert.AreEqual(-1, list.FindIndex(x => true));
        }

        [TestMethod]
        public void List_FindIndex_StartIndex()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            Assert.AreEqual(3, list.FindIndex(2, x => x % 2 == 0));
            Assert.AreEqual(-1, list.FindIndex(6, x => true));
            Assert.AreEqual(5, list.FindIndex(5, x => true));
        }

        [TestMethod]
        public void List_FindIndex_StartIndexAndCount()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            Assert.AreEqual(3, list.FindIndex(2, 3, x => x == 4));
            Assert.AreEqual(-1, list.FindIndex(2, 2, x => x == 5));
            Assert.AreEqual(-1, list.FindIndex(0, 0, x => true));
            Assert.AreEqual(5, list.FindIndex(5, 1, x => x == 6));
        }

        [TestMethod]
        public void List_FindIndex_Invalid_Throws()
        {
            List<int> list = MakeList(1, 2, 3);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int result = list.FindIndex(null);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.FindIndex(-1, x => true);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.FindIndex(4, x => true);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.FindIndex(0, -1, x => true);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                int result = list.FindIndex(1, 3, x => true);
                Assert.AreEqual(0, result);
            });

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int result = list.FindIndex(0, 1, null);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void List_FindLast()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6, 7);

            Assert.AreEqual(6, list.FindLast(x => x % 2 == 0));
            Assert.AreEqual(0, list.FindLast(x => x > 100));
        }

        [TestMethod]
        public void List_FindLast_ReferenceTypeAndEmpty()
        {
            List<string> list = new List<string>();

            Assert.IsNull(list.FindLast(s => true));

            list.Add("a1");
            list.Add("b");
            list.Add("a2");

            Assert.AreEqual("a2", list.FindLast(s => s.StartsWith("a")));
            Assert.IsNull(list.FindLast(s => s == "zzz"));
        }

        [TestMethod]
        public void List_FindLast_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int result = list.FindLast(null);
                Assert.AreEqual(0, result);
            });
        }

        [TestMethod]
        public void List_FindAll()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            List<int> evens = list.FindAll(x => x % 2 == 0);

            Assert.IsNotNull(evens);
            Assert.AreEqual(3, evens.Count);
            Assert.AreEqual(2, evens[0]);
            Assert.AreEqual(4, evens[1]);
            Assert.AreEqual(6, evens[2]);
            Assert.AreEqual(6, list.Count);
        }

        [TestMethod]
        public void List_FindAll_NoMatchAndEmpty()
        {
            List<int> list = MakeList(1, 2, 3);
            List<int> none = list.FindAll(x => x > 100);
            List<int> emptyResult = new List<int>().FindAll(x => true);

            Assert.IsNotNull(none);
            Assert.AreEqual(0, none.Count);
            Assert.IsNotNull(emptyResult);
            Assert.AreEqual(0, emptyResult.Count);
        }

        [TestMethod]
        public void List_FindAll_AllMatch_ReturnsNewList()
        {
            List<int> list = MakeList(1, 2, 3);

            List<int> all = list.FindAll(x => true);

            Assert.AreEqual(3, all.Count);
            Assert.IsFalse(object.ReferenceEquals(list, all));

            all.Add(4);
            Assert.AreEqual(3, list.Count);
        }

        [TestMethod]
        public void List_FindAll_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                List<int> result = list.FindAll(null);
                Assert.IsNull(result);
            });
        }

        [TestMethod]
        public void List_Exists()
        {
            List<int> list = MakeList(1, 2, 3);

            Assert.IsTrue(list.Exists(x => x == 2));
            Assert.IsFalse(list.Exists(x => x == 4));
            Assert.IsFalse(new List<int>().Exists(x => true));
        }

        [TestMethod]
        public void List_Exists_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                bool result = list.Exists(null);
                Assert.IsFalse(result);
            });
        }

        [TestMethod]
        public void List_TrueForAll()
        {
            List<int> list = MakeList(2, 4, 6);

            Assert.IsTrue(list.TrueForAll(x => x % 2 == 0));
            Assert.IsFalse(list.TrueForAll(x => x > 2));
            Assert.IsTrue(new List<int>().TrueForAll(x => false));
        }

        [TestMethod]
        public void List_TrueForAll_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                bool result = list.TrueForAll(null);
                Assert.IsFalse(result);
            });
        }

        // -----------------------------------------------------------------------
        // RemoveAll
        // -----------------------------------------------------------------------

        [TestMethod]
        public void List_RemoveAll()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);

            int removed = list.RemoveAll(x => x % 2 == 0);

            Assert.AreEqual(3, removed);
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(1, list[0]);
            Assert.AreEqual(3, list[1]);
            Assert.AreEqual(5, list[2]);
        }

        [TestMethod]
        public void List_RemoveAll_NoMatch_DoesNotChangeVersion()
        {
            List<int> list = MakeList(1, 2, 3);

            int removed = 0;

            foreach (int item in list)
            {
                removed = list.RemoveAll(x => x > 100);
            }

            Assert.AreEqual(0, removed);
            Assert.AreEqual(3, list.Count);
        }

        [TestMethod]
        public void List_RemoveAll_Everything()
        {
            List<int> list = MakeList(1, 2, 3);

            int removed = list.RemoveAll(x => true);

            Assert.AreEqual(3, removed);
            Assert.AreEqual(0, list.Count);
        }

        [TestMethod]
        public void List_RemoveAll_Empty()
        {
            List<int> list = new List<int>();

            Assert.AreEqual(0, list.RemoveAll(x => true));
        }

        [TestMethod]
        public void List_RemoveAll_ConsecutiveAndEdges()
        {
            List<int> list = MakeList(1, 1, 2, 3, 3, 3, 4, 1);

            int removed = list.RemoveAll(x => x == 1 || x == 3);

            Assert.AreEqual(6, removed);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(2, list[0]);
            Assert.AreEqual(4, list[1]);
        }

        [TestMethod]
        public void List_RemoveAll_PredicateThrows_KeepsUncheckedItems()
        {
            List<int> list = MakeList(1, 2, 3, 4, 5, 6);
            IEnumerator<int> enumerator = list.GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                int removed = list.RemoveAll(x =>
                {
                    if (x == 5)
                    {
                        throw new InvalidOperationException();
                    }

                    return x % 2 == 0;
                });

                Assert.AreEqual(0, removed);
            });

            // 2 and 4 were removed before the predicate threw, 5 and 6 weren't checked
            Assert.AreEqual(4, list.Count);
            Assert.AreEqual(1, list[0]);
            Assert.AreEqual(3, list[1]);
            Assert.AreEqual(5, list[2]);
            Assert.AreEqual(6, list[3]);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                bool moved = enumerator.MoveNext();
                Assert.IsTrue(moved);
            });
        }

        [TestMethod]
        public void List_RemoveAll_ClearsReferencesAndAllowsReuse()
        {
            List<string> list = new List<string>();
            list.Add("a");
            list.Add("b");
            list.Add("c");

            int removed = list.RemoveAll(s => s != "b");

            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, list.Count);

            list.Add("x");
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("b", list[0]);
            Assert.AreEqual("x", list[1]);
        }

        [TestMethod]
        public void List_RemoveAll_ReferenceTypesWithNulls()
        {
            List<string> list = new List<string>();
            list.Add(null);
            list.Add("a");
            list.Add(null);

            int removed = list.RemoveAll(s => s == null);

            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual("a", list[0]);
        }

        [TestMethod]
        public void List_RemoveAll_IncrementsVersion_EnumeratorThrows()
        {
            List<int> list = MakeList(1, 2, 3);

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                foreach (int item in list)
                {
                    list.RemoveAll(x => x == 2);
                }
            });
        }

        [TestMethod]
        public void List_RemoveAll_NullPredicate_Throws()
        {
            List<int> list = MakeList(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                int result = list.RemoveAll(null);
                Assert.AreEqual(0, result);
            });
        }
    }
}
