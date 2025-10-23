// ------------------------------------------------------------------------------
//  File: InterfaceReference.cs
//  Author: Ran
//  Description: Serializable class for referencing Unity objects that implement a specific interface. This allows for type-safe references to objects that implement a given interface.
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

using UObject = UnityEngine.Object;

namespace ran.utilities
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TInterface"></typeparam>
    /// <typeparam name="TObject"></typeparam>
    [Serializable]
    public class InterfaceReference<TInterface, TObject> where TObject : UObject where TInterface : class
    {
        [SerializeField, HideInInspector] private TObject underlyingValue;

        public TInterface Value
        {
            get => underlyingValue switch
            {
                null => null,
                TInterface @interface => @interface,
                _ => throw new InvalidOperationException($"{underlyingValue} needs to implement interface {typeof(TInterface)}.")
            };
            set => underlyingValue = value switch
            {
                null => null,
                TObject newValue => newValue,
                _ => throw new ArgumentException($"{value} needs to be of type {typeof(TObject)}.", string.Empty)
            };
        }

        public TObject UnderlyingValue
        {
            get => underlyingValue;
            set => underlyingValue = value;
        }

        public InterfaceReference() { }
        public InterfaceReference(TObject target) => underlyingValue = target;
        public InterfaceReference(TInterface @interface) => underlyingValue = @interface as TObject;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TInterface"></typeparam>
    [Serializable]
    public class InterfaceReference<TInterface> : InterfaceReference<TInterface, UObject> where TInterface : class
    {
    }
}
