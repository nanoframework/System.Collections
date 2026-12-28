// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Collections
{
    /// <summary>
    /// A collection whose mutating methods increment a version number.
    /// </summary>
    internal interface IVersionedCollection
    {
        /// <summary>
        /// Gets the version number, incremented every time the collection is modified.
        /// </summary>
        int Version { get; }
    }

    /// <summary>
    /// Enumerates <c>count</c> elements of an array used as a circular buffer, starting at <c>start</c>.
    /// Throws <see cref="InvalidOperationException"/> once the owning collection is modified.
    /// </summary>
    internal sealed class VersionedArrayEnumerator : IEnumerator
    {
        private readonly IVersionedCollection _collection;
        private readonly object[] _array;
        private readonly int _start;
        private readonly int _count;
        private readonly int _version;
        private int _index;

        internal VersionedArrayEnumerator(
            IVersionedCollection collection,
            object[] array,
            int start,
            int count)
        {
            _collection = collection;
            _array = array;
            _start = start;
            _count = count;
            _version = collection.Version;
            _index = -1;
        }

        public bool MoveNext()
        {
            if (_version != _collection.Version)
            {
                throw new InvalidOperationException();
            }

            if (_index < _count)
            {
                _index++;
            }

            return _index < _count;
        }

        public object Current
        {
            get
            {
                if (_index < 0 || _index >= _count)
                {
                    throw new InvalidOperationException();
                }

                return _array[(_start + _index) % _array.Length];
            }
        }

        public void Reset()
        {
            if (_version != _collection.Version)
            {
                throw new InvalidOperationException();
            }

            _index = -1;
        }
    }
}
