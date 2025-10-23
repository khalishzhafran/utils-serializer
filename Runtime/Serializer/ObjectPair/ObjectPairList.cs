// ------------------------------------------------------------------------------
//  File: ObjectPairList.cs
//  Author: Ran
//  Description: A list of key-value pairs.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace ran.utilities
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
