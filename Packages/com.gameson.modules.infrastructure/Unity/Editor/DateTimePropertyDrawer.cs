using System;
using UnityEditor;
using UnityEngine;

namespace Gameson.Unity.Editor
{
    [CustomPropertyDrawer(typeof(DateTimePropertyAttribute), true)]
    public class DateTimePropertyDrawer : PropertyDrawer
    {
        private static readonly GUIContent _dayGuiContent = new GUIContent("Day");
        private static readonly GUIContent _monthGuiContent = new GUIContent("Month");
        private static readonly GUIContent _yearGuiContent = new GUIContent("Year");
        private static readonly GUIContent _hourGuiContent = new GUIContent("Hour");
        private static readonly GUIContent _minuteGuiContent = new GUIContent("Min");
        private static readonly GUIContent _secondGuiContent = new GUIContent("Sec");

        private const float _headerHeight = 16f;
        private const float _spacing = 4f;

        public override void OnGUI(Rect pos, SerializedProperty prop, GUIContent label)
        {
            label = EditorGUI.BeginProperty(pos, label, prop);
            pos = EditorGUI.PrefixLabel(pos, label);

            float labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 14f;

            var dateTime = new DateTime(prop.longValue);
            int day = dateTime.Day;
            int month = dateTime.Month;
            int year = dateTime.Year;
            int hour = dateTime.Hour;
            int minute = dateTime.Minute;
            int second = dateTime.Second;

            Rect fieldRect = new Rect(pos);
            fieldRect.width /= 6;
            fieldRect.width -= 2;

            Rect labelRect = new Rect(fieldRect);
            labelRect.yMax -= EditorGUIUtility.singleLineHeight;

            fieldRect.yMin += _headerHeight;

            EditorGUI.LabelField(labelRect, _dayGuiContent);
            day = EditorGUI.IntField(fieldRect, GUIContent.none, day);

            labelRect.x += labelRect.width + _spacing;
            EditorGUI.LabelField(labelRect, _monthGuiContent);
            fieldRect.x += fieldRect.width + _spacing;
            month = EditorGUI.IntField(fieldRect, GUIContent.none, month);

            labelRect.x += labelRect.width + _spacing;
            EditorGUI.LabelField(labelRect, _yearGuiContent);
            fieldRect.x += fieldRect.width + _spacing;
            year = EditorGUI.IntField(fieldRect, GUIContent.none, year);

            labelRect.x += labelRect.width + _spacing;
            EditorGUI.LabelField(labelRect, _hourGuiContent);
            fieldRect.x += fieldRect.width + _spacing;
            hour = EditorGUI.IntField(fieldRect, GUIContent.none, hour);

            labelRect.x += labelRect.width + _spacing;
            EditorGUI.LabelField(labelRect, _minuteGuiContent);
            fieldRect.x += fieldRect.width + _spacing;
            minute = EditorGUI.IntField(fieldRect, GUIContent.none, minute);

            labelRect.x += labelRect.width + _spacing;
            EditorGUI.LabelField(labelRect, _secondGuiContent);
            fieldRect.x += fieldRect.width + _spacing;
            second = EditorGUI.IntField(fieldRect, GUIContent.none, second);

            dateTime = new DateTime(year, month, day, hour, minute, second);

            prop.longValue = dateTime.Ticks;

            EditorGUIUtility.labelWidth = labelWidth;

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return _headerHeight + EditorGUIUtility.singleLineHeight;
        }
    }
}