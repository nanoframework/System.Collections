// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using System;
using System.Collections;

namespace NFUnitTests
{
    /// <summary>
    /// Tests for <see cref="Queue"/> members that were not covered elsewhere.
    /// </summary>
    [TestClass]
    public class QueueCoverageTests
    {
        [TestMethod]
        public void Queue_EmptyProperties()
        {
            Queue queue = new Queue();

            Assert.AreEqual(0, queue.Count);
            Assert.IsFalse(queue.IsSynchronized);
            Assert.IsNotNull(queue.SyncRoot);
            Assert.IsTrue(object.ReferenceEquals(queue, queue.SyncRoot));
            Assert.AreEqual(0, queue.ToArray().Length);
        }

        [TestMethod]
        public void Queue_Dequeue_Empty_Throws()
        {
            Queue queue = new Queue();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object item = queue.Dequeue();
                Assert.IsNull(item);
            });
        }

        [TestMethod]
        public void Queue_Peek_Empty_Throws()
        {
            Queue queue = new Queue();

            Assert.ThrowsException(typeof(InvalidOperationException), () =>
            {
                object item = queue.Peek();
                Assert.IsNull(item);
            });
        }

        [TestMethod]
        public void Queue_FifoOrder_AndCount()
        {
            Queue queue = new Queue();

            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            Assert.AreEqual(3, queue.Count);
            Assert.AreEqual(1, (int)queue.Peek());
            Assert.AreEqual(3, queue.Count);
            Assert.AreEqual(1, (int)queue.Dequeue());
            Assert.AreEqual(2, (int)queue.Dequeue());
            Assert.AreEqual(3, (int)queue.Dequeue());
            Assert.AreEqual(0, queue.Count);
        }

        [TestMethod]
        public void Queue_GrowsBeyondInitialCapacity()
        {
            Queue queue = new Queue();

            for (int i = 0; i < 100; i++)
            {
                queue.Enqueue(i);
            }

            Assert.AreEqual(100, queue.Count);

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(i, (int)queue.Dequeue());
            }
        }

        [TestMethod]
        public void Queue_WrapAround()
        {
            Queue queue = new Queue();

            for (int round = 0; round < 10; round++)
            {
                for (int i = 0; i < 5; i++)
                {
                    queue.Enqueue(round * 10 + i);
                }

                for (int i = 0; i < 5; i++)
                {
                    Assert.AreEqual(round * 10 + i, (int)queue.Dequeue());
                }
            }

            Assert.AreEqual(0, queue.Count);
        }

        [TestMethod]
        public void Queue_NullItems()
        {
            Queue queue = new Queue();

            queue.Enqueue(null);
            queue.Enqueue("a");

            Assert.IsTrue(queue.Contains(null));
            Assert.IsNull(queue.Peek());
            Assert.IsNull(queue.Dequeue());
            Assert.AreEqual("a", (string)queue.Dequeue());
        }

        [TestMethod]
        public void Queue_Contains_Missing()
        {
            Queue queue = new Queue();
            queue.Enqueue("a");

            Assert.IsTrue(queue.Contains("a"));
            Assert.IsFalse(queue.Contains("b"));
            Assert.IsFalse(queue.Contains(null));
        }

        [TestMethod]
        public void Queue_CopyTo_WithOffset()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);
            object[] target = new object[4];

            queue.CopyTo(target, 1);

            Assert.IsNull(target[0]);
            Assert.AreEqual(1, (int)target[1]);
            Assert.AreEqual(2, (int)target[2]);
            Assert.IsNull(target[3]);
        }

        [TestMethod]
        public void Queue_CopyTo_Invalid_Throws()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                queue.CopyTo(new object[1], 0);
            });
        }

        [TestMethod]
        public void Queue_CopyTo_AfterWrapAround_KeepsOrder()
        {
            Queue queue = new Queue();

            for (int i = 0; i < 6; i++)
            {
                queue.Enqueue(i);
            }

            queue.Dequeue();
            queue.Dequeue();
            queue.Enqueue(6);
            queue.Enqueue(7);

            object[] target = new object[6];
            queue.CopyTo(target, 0);

            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(i + 2, (int)target[i]);
            }
        }

        [TestMethod]
        public void Queue_ToArray_KeepsOrder()
        {
            Queue queue = new Queue();
            queue.Enqueue("x");
            queue.Enqueue("y");

            object[] array = queue.ToArray();

            Assert.AreEqual(2, array.Length);
            Assert.AreEqual("x", (string)array[0]);
            Assert.AreEqual("y", (string)array[1]);
        }

        [TestMethod]
        public void Queue_Clone_IsIndependent()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);

            Queue clone = (Queue)queue.Clone();
            clone.Enqueue(3);
            queue.Dequeue();

            Assert.AreEqual(1, queue.Count);
            Assert.AreEqual(3, clone.Count);
            Assert.AreEqual(1, (int)clone.Dequeue());
        }

        [TestMethod]
        public void Queue_Clone_Empty()
        {
            Queue queue = new Queue();

            Queue clone = (Queue)queue.Clone();

            Assert.AreEqual(0, clone.Count);
            Assert.IsFalse(object.ReferenceEquals(queue, clone));
        }

        [TestMethod]
        public void Queue_Clear_ThenReuse()
        {
            Queue queue = new Queue();

            for (int i = 0; i < 10; i++)
            {
                queue.Enqueue(i);
            }

            queue.Clear();

            Assert.AreEqual(0, queue.Count);
            Assert.IsFalse(queue.Contains(1));

            queue.Enqueue(42);
            Assert.AreEqual(42, (int)queue.Peek());
        }

        [TestMethod]
        public void Queue_Enumerator_Empty()
        {
            Queue queue = new Queue();

            IEnumerator enumerator = queue.GetEnumerator();

            Assert.IsFalse(enumerator.MoveNext());
        }

        [TestMethod]
        public void Queue_Enumerator_Foreach_AndReset()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            int sum = 0;

            foreach (object item in queue)
            {
                sum += (int)item;
            }

            Assert.AreEqual(6, sum);

            IEnumerator enumerator = queue.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(1, (int)enumerator.Current);
            enumerator.Reset();
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(1, (int)enumerator.Current);
        }

        [TestMethod]
        public void Queue_CopyTo_NullOrNegativeIndex_Throws()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);

            Assert.ThrowsException(typeof(ArgumentNullException), () =>
            {
                queue.CopyTo(null, 0);
            });

            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () =>
            {
                queue.CopyTo(new object[5], -1);
            });

            Assert.ThrowsException(typeof(ArgumentException), () =>
            {
                queue.CopyTo(new object[5], 6);
            });
        }
    }
}
