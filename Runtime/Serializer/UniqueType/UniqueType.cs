// ------------------------------------------------------------------------------
//  File: UniqueType.cs
//  Author: Ran
//  Description: A class to make sure that the type is unique
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

using System;
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// A class to make sure that the type is unique
    /// </summary>
    [Serializable]
    public class UniqueType<T>
    {
        [SerializeField] protected T value;

        public T Value => value;

        public UniqueType(T value)
        {
            this.value = value;
        }

        public void Deconstruct(out T value)
        {
            value = this.value;
        }

        public static implicit operator T(UniqueType<T> uniqueType)
        {
            return uniqueType.value;
        }

        public static implicit operator UniqueType<T>(T value)
        {
            return new UniqueType<T>(value);
        }

        public override string ToString()
        {
            return value.ToString();
        }
    }
}
