// ------------------------------------------------------------------------------
//  File: ObjectPair.cs
//  Author: Ran
//  Description: A class to represent a pair of objects.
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
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// ObjectPair class to store a pair of data and value.
    /// </summary>
    /// <typeparam name="TKey">Type of the key.</typeparam>
    /// <typeparam name="TValue">Type of the value.</typeparam>
    [Serializable]
    public class ObjectPair<TKey, TValue> : IEquatable<ObjectPair<TKey, TValue>>
    {
        [SerializeField] private TKey key;
        [SerializeField] private TValue value;

        /// <summary>
        /// Gets the key of the pair.
        /// </summary>
        public TKey Key => key;

        /// <summary>
        /// Gets the value of the pair.
        /// </summary>
        public TValue Value => value;

        /// <summary>
        /// Initializes a new instance of the ObjectPair class with the specified key and value.
        /// </summary>
        /// <param name="key">The key of the pair.</param>
        /// <param name="value">The value of the pair.</param>
        public ObjectPair(TKey key, TValue value)
        {
            this.key = key;
            this.value = value;
        }

        /// <summary>
        /// Deconstructs the object pair into separate key and value variables.
        /// </summary>
        /// <param name="key">The key of the pair.</param>
        /// <param name="value">The value of the pair.</param>
        public void Deconstruct(out TKey key, out TValue value)
        {
            key = this.key;
            value = this.value;
        }

        /// <summary>
        /// Returns a string representation of the object pair.
        /// </summary>
        /// <returns>A string that represents the object pair.</returns>
        public override string ToString() => $"[{key}, {value}] ({typeof(TKey).Name}, {typeof(TValue).Name})";

        /// <summary>
        /// Determines whether the specified object is equal to the current object.
        /// </summary>
        /// <param name="obj">The object to compare with the current object.</param>
        /// <returns><c>true</c> if the specified object is equal to the current object; otherwise, <c>false</c>.</returns>
        public override bool Equals(object obj) => Equals(obj as ObjectPair<TKey, TValue>);

        /// <summary>
        /// Determines whether the specified ObjectPair is equal to the current object.
        /// </summary>
        /// <param name="other">The ObjectPair to compare with the current object.</param>
        /// <returns><c>true</c> if the specified ObjectPair is equal to the current object; otherwise, <c>false</c>.</returns>
        public virtual bool Equals(ObjectPair<TKey, TValue> other)
        {
            if (other == null) return false;
            return EqualityComparer<TKey>.Default.Equals(key, other.key) &&
                   EqualityComparer<TValue>.Default.Equals(value, other.value);
        }

        /// <summary>
        /// Serves as the default hash function.
        /// </summary>
        /// <returns>A hash code for the current object.</returns>
        public override int GetHashCode() => HashCode.Combine(key, value);
    }
}
