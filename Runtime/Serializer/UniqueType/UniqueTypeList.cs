// ------------------------------------------------------------------------------
//  File: UniqueTypeList.cs
//  Author: Ran
//  Description: A list of unique types.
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
    /// UniqueTypeList class to make sure that the type is unique in a list
    /// </summary>
    [Serializable]
    public class UniqueTypeList<T> : UniqueTypeCollection<T>
    {
        public UniqueTypeList()
        {
        }

        public UniqueTypeList(IEnumerable<UniqueType<T>> value) : base(value)
        {
        }

        public virtual void Add(T value)
        {
            if (Contains(value)) return;

            collection.Add(value);
        }

        public virtual bool Remove(T value)
        {
            return collection.RemoveAll(pair => pair.Value.Equals(value)) > 0;
        }

        public int RemoveAll(Predicate<UniqueType<T>> match)
        {
            return collection.RemoveAll(match);
        }

        public void Clear()
        {
            collection.Clear();
        }

        public bool Contains(T value)
        {
            return collection.Exists(pair => pair.Value.Equals(value));
        }
    }
}
