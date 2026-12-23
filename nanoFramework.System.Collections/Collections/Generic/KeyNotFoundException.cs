// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable

namespace System.Collections.Generic
{
    /// <summary>
    /// The exception that is thrown when the key specified for accessing an element in a collection does not match any key in the collection.
    /// </summary>
    [Serializable]
    public class KeyNotFoundException : SystemException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KeyNotFoundException"/> class.
        /// </summary>
        public KeyNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyNotFoundException"/> class with the specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public KeyNotFoundException(string? message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyNotFoundException"/> class with the specified error message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public KeyNotFoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
