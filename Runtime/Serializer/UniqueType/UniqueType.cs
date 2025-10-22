// Author   : Litsch

using System;
using UnityEngine;

namespace Litsch.Utilities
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
