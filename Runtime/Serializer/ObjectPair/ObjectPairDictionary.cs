// ------------------------------------------------------------------------------
//  File: ObjectPairDictionary.cs
//  Author: Ran
//  Description: A dictionary-like collection of unique key-value pairs.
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
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// Represents a dictionary-like collection of unique key-value pairs.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys in the collection.</typeparam>
    /// <typeparam name="TValue">The type of the values in the collection.</typeparam>
    [Serializable]
    public class ObjectPairDictionary<TKey, TValue> : ObjectPairCollection<TKey, TValue>, ISerializationCallbackReceiver
    {
        /// <summary>
        /// Indicates whether the collection is being reset.
        /// </summary>
        private bool isResetting = false;

        /// <summary>
        /// Gets the collection of keys.
        /// </summary>
        public IEnumerable<TKey> Keys => DistinctPairs.Select(pair => pair.Key);

        /// <summary>
        /// Gets the collection of values.
        /// </summary>
        public IEnumerable<TValue> Values => DistinctPairs.Select(pair => pair.Value);

        private IEnumerable<ObjectPair<TKey, TValue>> DistinctPairs => collection.DistinctBy(pair => pair.Key);

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectPairDictionary{TKey, TValue}"/> class.
        /// </summary>
        public ObjectPairDictionary() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectPairDictionary{TKey, TValue}"/> class
        /// with the specified collection of object pairs.
        /// </summary>
        /// <param name="collection">The collection of object pairs to initialize the dictionary.</param>
        public ObjectPairDictionary(IEnumerable<ObjectPair<TKey, TValue>> collection) : base(collection) { }

        public void OnBeforeSerialize()
        {
            // No need to do anything before serialization
        }

        public void OnAfterDeserialize()
        {
            HashSet<TKey> keys = new();
            List<ObjectPair<TKey, TValue>> duplicatePairs = new();

            foreach (ObjectPair<TKey, TValue> pair in collection)
            {
                if (keys.Add(pair.Key)) continue;

                duplicatePairs.Add(pair);
                Debug.LogWarning($"Duplicate key '{pair.Key}' found in the collection. Removing the duplicate pair a few seconds later.");
            }

            if (!duplicatePairs.Any()) return;

            StartDuplicateRemovalTask();
        }

        /// <summary>
        /// Starts the async task to remove duplicates after a delay.
        /// If the list changes (i.e., isResetting is set), the current task is stopped and a new task starts.
        /// </summary>
        private async void StartDuplicateRemovalTask()
        {
            isResetting = true;  // Indicate the task is resetting
            await Task.Delay(300);  // Small delay to batch changes (adjust if necessary)

            isResetting = false;  // Reset state before starting the actual async task
            await RemoveDuplicatePairsAfterDelay(3000);  // Start the 3-second countdown
        }

        /// <summary>
        /// Asynchronously removes the duplicate pairs from the collection after a delay.
        /// Resets the delay if the list changes during the countdown.
        /// </summary>
        /// <param name="delayInMilliseconds">The delay in milliseconds before removing the pairs.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task RemoveDuplicatePairsAfterDelay(int delayInMilliseconds)
        {
            int remainingDelay = delayInMilliseconds;

            while (remainingDelay > 0)
            {
                // Wait for a smaller chunk of time to allow checking if isResetting becomes true
                const int checkInterval = 100;
                await Task.Delay(checkInterval);
                remainingDelay -= checkInterval;

                // If the collection was reset during the delay, cancel the operation and start over
                if (isResetting)
                {
                    Debug.Log("Resetting the duplicate removal task, restarting the timer.");
                    return;  // Exit early to stop this task
                }
            }

            // Once the delay finishes without interruption, remove the duplicate pairs
            HashSet<TKey> keys = new();
            List<ObjectPair<TKey, TValue>> duplicatePairs = new();

            foreach (ObjectPair<TKey, TValue> pair in collection)
            {
                if (keys.Add(pair.Key)) continue;

                duplicatePairs.Add(pair);
            }

            foreach (ObjectPair<TKey, TValue> pair in duplicatePairs)
            {
                Debug.Log($"Removing duplicate pair with key '{pair.Key}' after delay.");
                collection.Remove(pair);
            }
        }

        public override IEnumerator<ObjectPair<TKey, TValue>> GetEnumerator() => DistinctPairs.GetEnumerator();

        /// <summary>
        /// Determines whether the collection contains the specified key.
        /// </summary>
        /// <param name="key">The key to locate in the collection.</param>
        /// <returns><c>true</c> if the collection contains an element with the specified key; otherwise, <c>false</c>.</returns>
        public bool ContainsKey(TKey key) => DistinctPairs.Any(pair => EqualityComparer<TKey>.Default.Equals(pair.Key, key));

        /// <summary>
        /// Determines whether the collection contains the specified value.
        /// </summary>
        /// <param name="value">The value to locate in the collection.</param>
        /// <returns><c>true</c> if the collection contains an element with the specified value; otherwise, <c>false</c>.</returns>
        public bool ContainsValue(TValue value) => DistinctPairs.Any(pair => EqualityComparer<TValue>.Default.Equals(pair.Value, value));

        /// <summary>
        /// Tries to get the value associated with the specified key from the collection.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, the default value for the type of the value parameter.</param>
        /// <returns><c>true</c> if the collection contains an element with the specified key; otherwise, <c>false</c>.</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            ObjectPair<TKey, TValue> pair = DistinctPairs.FirstOrDefault(p => EqualityComparer<TKey>.Default.Equals(p.Key, key));
            if (pair != null)
            {
                value = pair.Value;
                return true;
            }

            value = default;
            return false;
        }

        public override void Add(TKey key, TValue value)
        {
            if (ContainsKey(key))
            {
                Debug.LogWarning($"Key '{key}' already exists in the collection. Overwriting the existing value.");
                Remove(key);
            }

            base.Add(key, value);
        }

        /// <summary>
        /// Sorts the collection.
        /// </summary>
        public void Sort() => collection.Sort();
    }
}
