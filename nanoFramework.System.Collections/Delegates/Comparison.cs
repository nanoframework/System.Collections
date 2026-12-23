// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System
{
    /// <summary>
    /// Represents the method that compares two objects of the same type.
    /// </summary>
    /// <typeparam name="T">The type of the objects to compare.</typeparam>
    /// <param name="x">The first object to compare.</param>
    /// <param name="y">The second object to compare.</param>
    /// <returns>
    /// A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>:
    /// less than zero if <paramref name="x"/> is less than <paramref name="y"/>, zero if they are equal, greater than zero if <paramref name="x"/> is greater than <paramref name="y"/>.
    /// </returns>
    public delegate int Comparison<in T>(T x, T y);
}
