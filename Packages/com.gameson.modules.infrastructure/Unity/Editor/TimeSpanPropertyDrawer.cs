using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using System;
using UnityEditor;
using UnityEngine;

namespace Gameson.Unity.Editor
{
    public class TimeSpanPropertyDrawer : OdinAttributeDrawer<TimeSpanPropertyAttribute>
    {
        private static readonly GUIContent _dayGuiContent = new GUIContent("D");
        private static readonly GUIContent _hourGuiContent = new GUIContent("H");
        private static readonly GUIContent _minuteGuiContent = new GUIContent("M");
        private static readonly GUIContent _secondGuiContent = new GUIContent("S");

        protected override void DrawPropertyLayout(GUIContent label)
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.PrefixLabel(label);

                GUIHelper.PushLabelWidth(SirenixEditorFields.SingleLetterStructLabelWidth);
                GUIHelper.PushIndentLevel(0);

                var timeSpan = TimeSpan.FromTicks((long)Property.ValueEntry.WeakSmartValue);
                var days = EditorGUILayout.IntField(_dayGuiContent.text, timeSpan.Days, GUILayout.MinWidth(30));
                var hours = EditorGUILayout.IntField(_hourGuiContent.text, timeSpan.Hours, GUILayout.MinWidth(30));
                var minutes = EditorGUILayout.IntField(_minuteGuiContent.text, timeSpan.Minutes, GUILayout.MinWidth(30));
                var seconds = EditorGUILayout.IntField(_secondGuiContent.text, timeSpan.Seconds, GUILayout.MinWidth(30));

                timeSpan = new TimeSpan(days, hours, minutes, seconds);
                Property.ValueEntry.WeakSmartValue = timeSpan.Ticks;

                GUIHelper.PopIndentLevel();
                GUIHelper.PopLabelWidth();
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}