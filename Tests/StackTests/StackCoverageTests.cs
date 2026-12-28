// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;

namespace NFUnitTests
{
    /// <summary>
    /// Tests for <see cref="Stack"/> members that were not covered elsewhere.
    /// </summary>
    [TestClass]
    public class StackCoverageTests
    {
        [TestMethod]
        public void Stack_EmptyProperties()
        {
            Stack stack = new Stack();

            Assert.AreEqual(0, stack.Count);
            Assert.IsFalse(stack.IsSynchronized);
            Assert.IsNotNull(stack.SyncRoot);
            Assert.IsTrue(object.ReferenceEquals(stack, stack.SyncRoot));
            Assert.AreEqual(0, stack.ToArray().Length);
        }

        [TestMethod]
        public void Stack_Pop_Empty_Throws()
        {
            Stack stack = new Stack();

            Assert.ThrowsExactly<InvalidOperationException>(() =>
            {
                object item = stack.Pop();
                Assert.IsNull(item);
            });
        }

        [TestMethod]
        public void Stack_Peek_Empty_Throws()
        {
            Stack stack = new Stack();

            Assert.ThrowsExactly<InvalidOperationException>(() =>
            {
                object item = stack.Peek();
                Assert.IsNull(item);
            });
        }

        [TestMethod]
        public void Stack_LifoOrder_AndCount()
        {
            Stack stack = new Stack();

            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Assert.AreEqual(3, stack.Count);
            Assert.AreEqual(3, (int)stack.Peek());
            Assert.AreEqual(3, stack.Count);
            Assert.AreEqual(3, (int)stack.Pop());
            Assert.AreEqual(2, (int)stack.Pop());
            Assert.AreEqual(1, (int)stack.Pop());
            Assert.AreEqual(0, stack.Count);
        }

        [TestMethod]
        public void Stack_GrowsBeyondInitialCapacity()
        {
            Stack stack = new Stack();

            for (int i = 0; i < 100; i++)
            {
                stack.Push(i);
            }

            Assert.AreEqual(100, stack.Count);

            for (int i = 99; i >= 0; i--)
            {
                Assert.AreEqual(i, (int)stack.Pop());
            }
        }

        [TestMethod]
        public void Stack_NullItems()
        {
            Stack stack = new Stack();

            stack.Push("a");
            stack.Push(null);

            Assert.IsTrue(stack.Contains(null));
            Assert.IsNull(stack.Peek());
            Assert.IsNull(stack.Pop());
            Assert.AreEqual("a", (string)stack.Pop());
        }

        [TestMethod]
        public void Stack_Contains_Missing()
        {
            Stack stack = new Stack();
            stack.Push("a");

            Assert.IsTrue(stack.Contains("a"));
            Assert.IsFalse(stack.Contains("b"));
            Assert.IsFalse(stack.Contains(null));
        }

        [TestMethod]
        public void Stack_CopyTo_WithOffset_TopFirst()
        {
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            object[] target = new object[4];

            stack.CopyTo(target, 1);

            Assert.IsNull(target[0]);
            Assert.AreEqual(2, (int)target[1]);
            Assert.AreEqual(1, (int)target[2]);
            Assert.IsNull(target[3]);
        }

        [TestMethod]
        public void Stack_CopyTo_Invalid_Throws()
        {
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);

            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                stack.CopyTo(new object[1], 0);
            });
        }

        [TestMethod]
        public void Stack_ToArray_TopFirst()
        {
            Stack stack = new Stack();
            stack.Push("x");
            stack.Push("y");

            object[] array = stack.ToArray();

            Assert.AreEqual(2, array.Length);
            Assert.AreEqual("y", (string)array[0]);
            Assert.AreEqual("x", (string)array[1]);
        }

        [TestMethod]
        public void Stack_Clone_IsIndependent()
        {
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);

            Stack clone = (Stack)stack.Clone();
            clone.Push(3);
            stack.Pop();

            Assert.AreEqual(1, stack.Count);
            Assert.AreEqual(3, clone.Count);
            Assert.AreEqual(3, (int)clone.Pop());
            Assert.AreEqual(2, (int)clone.Pop());
        }

        [TestMethod]
        public void Stack_Clone_LargerThanDefaultCapacity()
        {
            Stack stack = new Stack();

            for (int i = 0; i < 50; i++)
            {
                stack.Push(i);
            }

            Stack clone = (Stack)stack.Clone();

            Assert.AreEqual(50, clone.Count);
            Assert.AreEqual(49, (int)clone.Peek());
        }

        [TestMethod]
        public void Stack_Clone_Empty()
        {
            Stack stack = new Stack();

            Stack clone = (Stack)stack.Clone();

            Assert.AreEqual(0, clone.Count);
            Assert.IsFalse(object.ReferenceEquals(stack, clone));
        }

        [TestMethod]
        public void Stack_Clear_ThenReuse()
        {
            Stack stack = new Stack();

            for (int i = 0; i < 10; i++)
            {
                stack.Push(i);
            }

            stack.Clear();

            Assert.AreEqual(0, stack.Count);
            Assert.IsFalse(stack.Contains(1));

            stack.Push(42);
            Assert.AreEqual(42, (int)stack.Peek());
        }

        [TestMethod]
        public void Stack_Enumerator_Empty()
        {
            Stack stack = new Stack();

            IEnumerator enumerator = stack.GetEnumerator();

            Assert.IsFalse(enumerator.MoveNext());
        }

        [TestMethod]
        public void Stack_Enumerator_Foreach_TopFirst_AndReset()
        {
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            int first = -1;
            int sum = 0;

            foreach (object item in stack)
            {
                if (first < 0)
                {
                    first = (int)item;
                }

                sum += (int)item;
            }

            Assert.AreEqual(3, first);
            Assert.AreEqual(6, sum);

            IEnumerator enumerator = stack.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(3, (int)enumerator.Current);
            enumerator.Reset();
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(3, (int)enumerator.Current);
        }

        [TestMethod]
        public void Stack_CopyTo_NullOrNegativeIndex_Throws()
        {
            Stack stack = new Stack();
            stack.Push(1);

            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                stack.CopyTo(null, 0);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                stack.CopyTo(new object[5], -1);
            });

            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                stack.CopyTo(new object[5], 6);
            });
        }

        [TestMethod]
        public void Stack_Enumerator_MoveNext_AfterAdd_Throws()
        {
            Stack c = new Stack();
            c.Push(1);
            c.Push(2);

            IEnumerator e = c.GetEnumerator();
            Assert.IsTrue(e.MoveNext());

            c.Push(3);

            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsTrue(e.MoveNext()); });
            Assert.ThrowsExactly<InvalidOperationException>(() => { e.Reset(); });
        }

        [TestMethod]
        public void Stack_Enumerator_MoveNext_AfterRemove_Throws()
        {
            Stack c = new Stack();
            c.Push(1);
            c.Push(2);

            IEnumerator e = c.GetEnumerator();
            Assert.IsTrue(e.MoveNext());

            Assert.AreEqual(c.Peek(), c.Pop());

            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsTrue(e.MoveNext()); });
        }

        [TestMethod]
        public void Stack_Enumerator_MoveNext_AfterClear_Throws()
        {
            Stack c = new Stack();
            c.Push(1);

            IEnumerator e = c.GetEnumerator();

            c.Clear();

            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsFalse(e.MoveNext()); });
        }

        [TestMethod]
        public void Stack_Enumerator_MoveNext_AfterAddThenRemove_Throws()
        {
            Stack c = new Stack();
            c.Push(1);
            c.Push(2);

            IEnumerator e = c.GetEnumerator();

            // count and storage end up as before: only a version check catches this
            c.Push(3);
            Assert.IsNotNull(c.Pop());

            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsTrue(e.MoveNext()); });
        }

        [TestMethod]
        public void Stack_Enumerator_ForeachWithMutation_Throws()
        {
            Stack c = new Stack();
            c.Push(1);
            c.Push(2);

            Assert.ThrowsExactly<InvalidOperationException>(() =>
            {
                foreach (object item in c)
                {
                    c.Push(item);
                }
            });
        }

        [TestMethod]
        public void Stack_Enumerator_NonMutatingCalls_DoNotInvalidate()
        {
            Stack c = new Stack();
            c.Push(1);
            c.Push(2);

            IEnumerator e = c.GetEnumerator();
            Assert.IsTrue(e.MoveNext());

            Assert.IsNotNull(c.Peek());
            Assert.IsTrue(c.Contains(1));
            Assert.AreEqual(2, c.ToArray().Length);
            Assert.AreEqual(2, ((Stack)c.Clone()).Count);
            c.CopyTo(new object[2], 0);

            Assert.IsTrue(e.MoveNext());
            Assert.IsFalse(e.MoveNext());
            e.Reset();
            Assert.IsTrue(e.MoveNext());
        }

        [TestMethod]
        public void Stack_Enumerator_Current_BeforeStartOrAfterEnd_Throws()
        {
            Stack c = new Stack();
            c.Push(1);

            IEnumerator e = c.GetEnumerator();

            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsNotNull(e.Current); });
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual(1, (int)e.Current);
            Assert.IsFalse(e.MoveNext());
            Assert.ThrowsExactly<InvalidOperationException>(() => { Assert.IsNotNull(e.Current); });
        }
    }
}
