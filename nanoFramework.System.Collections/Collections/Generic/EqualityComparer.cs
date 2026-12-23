// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable

namespace System.Collections.Generic
{
    /// <summary>
    /// Provides a base class for implementations of the <see cref="IEqualityComparer{T}"/> interface.
    /// </summary>
    /// <typeparam name="T">The type of objects to compare.</typeparam>
    public abstract class EqualityComparer<T> : IEqualityComparer<T>
    {
        private static EqualityComparer<T>? s_default;

        /// <summary>
        /// Gets the default equality comparer for the type specified by the generic argument.
        /// It relies on <see cref="object.Equals(object)"/> and <see cref="object.GetHashCode"/>.
        /// </summary>
        public static EqualityComparer<T> Default => s_default ??= new DefaultEqualityComparer<T>();

        /// <summary>
        /// When overridden in a derived class, determines whether two objects of type <typeparamref name="T"/> are equal.
        /// </summary>
        /// <param name="x">The first object to compare.</param>
        /// <param name="y">The second object to compare.</param>
        /// <returns><see langword="true"/> if the specified objects are equal; otherwise, <see langword="false"/>.</returns>
        public abstract bool Equals(T x, T y);

        /// <summary>
        /// When overridden in a derived class, serves as a hash function for the specified object.
        /// </summary>
        /// <param name="obj">The object for which to get a hash code.</param>
        /// <returns>A hash code for the specified object.</returns>
        public abstract int GetHashCode(T obj);
    }

    internal sealed class DefaultEqualityComparer<T> : EqualityComparer<T>
    {
        public override bool Equals(T x, T y)
        {
            if (x == null)
            {
                return y == null;
            }

            return x.Equals(y);
        }

        public override int GetHashCode(T obj) => obj == null ? 0 : obj.GetHashCode();
    }
}
