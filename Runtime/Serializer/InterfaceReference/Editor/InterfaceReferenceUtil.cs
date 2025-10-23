// ------------------------------------------------------------------------------
//  File: InterfaceReferenceUtil.cs
//  Author: Ran
//  Description: Utility class for handling InterfaceReference properties in the Unity Editor.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace ran.utilities
{
    /// <summary>
    /// 
    /// </summary>
    public class InterfaceReferenceUtil
    {
        private static GUIStyle labelStyle;

        private static void InitializeStyleIfNeeded()
        {
            if (labelStyle != null) return;

            GUIStyle style = new(EditorStyles.label)
            {
                font = EditorStyles.objectField.font,
                fontSize = EditorStyles.objectField.fontSize,
                fontStyle = EditorStyles.objectField.fontStyle,
                alignment = TextAnchor.MiddleRight,
                padding = new RectOffset(0, 2, 0, 0)
            };

            labelStyle = style;
        }

        private static void DrawInterfaceNameLabel(Rect position, string displayString, int controlID)
        {
            if (Event.current.type == EventType.Repaint)
            {
                const int additionalLeftWidth = 3;
                const int verticalIndent = 1;

                GUIContent content = EditorGUIUtility.TrTextContent(displayString);
                Vector2 size = labelStyle.CalcSize(content);
                Rect labelPos = position;

                labelPos.width = size.x + additionalLeftWidth;
                labelPos.x += position.width - labelPos.width - 18;
                labelPos.height -= verticalIndent * 2;
                labelPos.y += verticalIndent;

                labelStyle.Draw(labelPos, EditorGUIUtility.TrTextContent(displayString), controlID, DragAndDrop.activeControlID == controlID, false);
            }
        }

        public static void OnGUI(Rect position, SerializedProperty property, GUIContent label, InterfaceArgs args)
        {
            InitializeStyleIfNeeded();

            int controlID = GUIUtility.GetControlID(FocusType.Passive) - 1;
            bool isHovering = position.Contains(Event.current.mousePosition);
            string displayString = property.objectReferenceValue == null || isHovering ? $"({args.InterfaceType.Name})" : "*";

            DrawInterfaceNameLabel(position, displayString, controlID);
        }
    }
}
#endif
