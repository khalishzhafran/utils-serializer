// ------------------------------------------------------------------------------
//  File: ObjectPairCollection.cs
//  Author: Ran
//  Description: A collection class to store multiple ObjectPair instances.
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
using System.Linq;
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// ObjectPairCollection class to store a collection of ObjectPair
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public abstract class ObjectPairCollection<TKey, TValue> : IEnumerable<ObjectPair<TKey, TValue>>
    {
        [SerializeField] protected List<ObjectPair<TKey, TValue>> collection = new();

        /// <summary>
        /// Gets the number of elements contained in the collection.
        /// </summary>
        public int Count => collection.Count;

        /// <summary>
        /// Gets the ObjectPair at the specified index.
        /// </summary>
        /// <param name="index">Index of the ObjectPair to get.</param>
        /// <returns>The ObjectPair at the specified index.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is out of range.</exception>
        public virtual ObjectPair<TKey, TValue> this[int index]
        {
            get
            {
                return index < 0 || index >= collection.Count
                    ? throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.")
                    : collection[index];
            }
            set
            {
                if (index < 0 || index >= collection.Count)
                    throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");

                collection[index] = value;
            }
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The value associated with the specified key, or the default value if the key is not found.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not found in the collection.</exception>
        public virtual TValue this[TKey key]
        {
            get
            {
                ObjectPair<TKey, TValue> pair = collection.FirstOrDefault(pair => pair.Key.Equals(key)) ?? throw new KeyNotFoundException($"Key '{key}' not found in the collection.");
                return pair.Value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the ObjectPairCollection class that is empty.
        /// </summary>
        public ObjectPairCollection() { }

        /// <summary>
        /// Initializes a new instance of the ObjectPairCollection class that contains elements copied from the specified collection.
        /// </summary>
        /// <param name="collection">The collection whose elements are copied to the new collection.</param>
        public ObjectPairCollection(IEnumerable<ObjectPair<TKey, TValue>> collection) => this.collection = new(collection);

        /// <summary>
        /// Adds an ObjectPair to the collection.
        /// </summary>
        /// <param name="pair">The ObjectPair to add to the collection.</param>
        public virtual void Add(ObjectPair<TKey, TValue> pair) => collection.Add(pair);

        /// <summary>
        /// Adds a key-value pair to the collection.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The value of the element to add.</param>
        public virtual void Add(TKey key, TValue value) => collection.Add(new ObjectPair<TKey, TValue>(key, value));

        /// <summary>
        /// Removes the ObjectPair with the specified key from the collection.
        /// </summary>
        /// <param name="key">The key of the ObjectPair to remove.</param>
        /// <returns><c>true</c> if the ObjectPair was successfully removed; otherwise, <c>false</c>.</returns>
        public virtual bool Remove(TKey key)
        {
            ObjectPair<TKey, TValue> pair = collection.FirstOrDefault(p => p.Key.Equals(key));
            return pair != null && collection.Remove(pair);
        }

        /// <summary>
        /// Removes all elements that match the conditions defined by the specified predicate from the collection.
        /// </summary>
        /// <param name="match">The predicate that defines the conditions of the elements to remove.</param>
        /// <returns>The number of elements removed from the collection.</returns>
        public int RemoveWhere(Func<TKey, TValue, bool> match) => collection.RemoveAll(pair => match(pair.Key, pair.Value));

        /// <summary>
        /// Removes all the key-value pairs that match the conditions defined by the specified predicate.
        /// </summary>
        /// <param name="match">The Predicate delegate that defines the conditions of the elements to remove.</param>
        /// <returns>The number of elements removed from the collection.</returns>
        public int RemoveAll(Predicate<ObjectPair<TKey, TValue>> match)
        {
            if (match == null) throw new ArgumentNullException(nameof(match));
            return collection.RemoveAll(match);
        }

        /// <summary>
        /// Returns the index of the specified ObjectPair in the collection.
        /// </summary>
        /// <param name="pair">The ObjectPair to locate in the collection.</param>
        /// <returns>The index of the ObjectPair in the collection, if found; otherwise, -1.</returns>
        public virtual int IndexOf(ObjectPair<TKey, TValue> pair) => collection.IndexOf(pair);

        /// <summary>
        /// Clears all ObjectPairs from the collection.
        /// </summary>
        public virtual void Clear() => collection.Clear();

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
        public virtual IEnumerator<ObjectPair<TKey, TValue>> GetEnumerator() => collection.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
