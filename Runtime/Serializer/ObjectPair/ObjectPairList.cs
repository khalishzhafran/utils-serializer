// Author   : Litsch

using System;
using System.Collections.Generic;

namespace Litsch.Utilities
{
    /// <summary>
    /// Represents a list of key-value pairs.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys in the collection.</typeparam>
    /// <typeparam name="TValue">The type of the values in the collection.</typeparam>
    [Serializable]
    public class ObjectPairList<TKey, TValue> : ObjectPairCollection<TKey, TValue>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectPairList{TKey, TValue}"/> class that is empty.
        /// </summary>
        public ObjectPairList() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectPairList{TKey, TValue}"/> class that contains elements copied from the specified collection.
        /// </summary>
        /// <param name="collection">The collection whose elements are copied to the new list.</param>
        public ObjectPairList(IEnumerable<ObjectPair<TKey, TValue>> collection) : base(collection) { }
    }
}
