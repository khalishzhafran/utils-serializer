// ------------------------------------------------------------------------------
//  File: InterfaceReferenceDrawer.cs
//  Author: Ran
//  Description: Custom property drawer for InterfaceReference.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

using UObject = UnityEngine.Object;

namespace ran.utilities
{
    /// <summary>
    /// 
    /// </summary>
    [CustomPropertyDrawer(typeof(InterfaceReference<>))]
    [CustomPropertyDrawer(typeof(InterfaceReference<,>))]
    public class InterfaceReferenceDrawer : PropertyDrawer
    {
        private const string underlyingValueFieldName = "underlyingValue";

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty underlyingProperty = property.FindPropertyRelative(underlyingValueFieldName);
            InterfaceArgs args = GetArguments(fieldInfo);

            EditorGUI.BeginProperty(position, label, property);

            UObject assignedObject = EditorGUI.ObjectField(position, label, underlyingProperty.objectReferenceValue, typeof(UObject), true);

            if (assignedObject != null)
            {
                if (assignedObject is GameObject gameObject)
                {
                    ValidateAndAssignObject(underlyingProperty, gameObject.GetComponent(args.InterfaceType), gameObject.name, args.InterfaceType.Name);
                }
                else
                {
                    ValidateAndAssignObject(underlyingProperty, assignedObject, args.InterfaceType.Name);
                }
            }
            else
            {
                underlyingProperty.objectReferenceValue = null;
            }

            EditorGUI.EndProperty();
            InterfaceReferenceUtil.OnGUI(position, underlyingProperty, label, args);
        }

        private InterfaceArgs GetArguments(FieldInfo fieldInfo)
        {
            Type fieldType = fieldInfo.FieldType;

            static bool TryGetTypesFromInterfaceReference(Type type, out Type objectType, out Type interfaceType)
            {
                objectType = interfaceType = null;

                if (type?.IsGenericType != true) return false;

                Type genericType = type.GetGenericTypeDefinition();
                if (genericType == typeof(InterfaceReference<>)) type = type.BaseType;

                if (type?.GetGenericTypeDefinition() == typeof(InterfaceReference<,>))
                {
                    Type[] types = type.GetGenericArguments();
                    interfaceType = types[0];
                    objectType = types[1];
                    return true;
                }

                return false;
            }

            static void GetTypesFromList(Type type, out Type objectType, out Type interfaceType)
            {
                objectType = interfaceType = null;

                Type listInterface = type.GetInterfaces()
                                        .FirstOrDefault(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>));

                if (listInterface != null)
                {
                    Type elementType = listInterface.GetGenericArguments()[0];
                    TryGetTypesFromInterfaceReference(elementType, out objectType, out interfaceType);
                }
            }

            if (!TryGetTypesFromInterfaceReference(fieldType, out Type objectType, out Type interfaceType))
            {
                GetTypesFromList(fieldType, out objectType, out interfaceType);
            }

            return new InterfaceArgs(objectType, interfaceType);
        }

        private void ValidateAndAssignObject(SerializedProperty property, UObject targetObject, string componentNameOrType, string interfaceName = null)
        {
            if (targetObject == null)
            {
                string message = interfaceName != null ? $"GameObject '{componentNameOrType}'" : "assigned object";

                Debug.LogWarning($"The {message} doesn't have a component that implements '{componentNameOrType}'.");
                property.objectReferenceValue = null;
                return;
            }

            property.objectReferenceValue = targetObject;
        }
    }

    public struct InterfaceArgs
    {
        public readonly Type ObjectType;
        public readonly Type InterfaceType;

        public InterfaceArgs(Type objectType, Type interfaceType)
        {
            Debug.Assert(typeof(UObject).IsAssignableFrom(objectType), $"{nameof(objectType)} needs to be of Type {typeof(UObject)}.");
            Debug.Assert(interfaceType.IsInterface, $"{nameof(interfaceType)} needs to be an interface.");

            ObjectType = objectType;
            InterfaceType = interfaceType;
        }
    }
}
#endif
