// ------------------------------------------------------------------------------
//  File: UniqueTypeCollection.cs
//  Author: Ran
//  Description: A collection of unique types.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// UniqueTypeCollection class to make sure that the type is unique in a collection
    /// </summary>
    [Serializable]
    public class UniqueTypeCollection<T> : IEnumerable<UniqueType<T>>
    {
        [SerializeField] protected List<UniqueType<T>> collection = new();

        public int Count => collection.Count;

        public virtual UniqueType<T> this[int index] => collection[index];
        public virtual T this[T value]
        {
            get
            {
                UniqueType<T> uniqueType = collection.Find(uniqueType => uniqueType.Value.Equals(value));
                return uniqueType != null ? uniqueType.Value : default;
            }
        }

        public UniqueTypeCollection()
        {
        }

        public UniqueTypeCollection(IEnumerable<UniqueType<T>> collection)
        {
            this.collection = new(collection);
        }

        public virtual IEnumerator<UniqueType<T>> GetEnumerator()
        {
            return collection.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
