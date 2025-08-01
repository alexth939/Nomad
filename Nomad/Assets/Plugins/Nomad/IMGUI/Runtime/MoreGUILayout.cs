using System;
using UnityEngine;

namespace Nomad.IMGUI.Runtime
{
    public static class MoreGUILayout
    {
        public static void PerformArea(Rect rect, Action guiContent)
        {
            GUILayout.BeginArea(rect, GUIContent.none, GUI.skin.box);
            guiContent.Invoke();
            GUILayout.EndArea();
        }

        public static void GroupHorizontally(Action guiContent)
        {
            GUILayout.BeginHorizontal();
            guiContent.Invoke();
            GUILayout.EndHorizontal();
        }

        public static void GroupVertically(Action guiContent)
        {
            GUILayout.BeginVertical();
            guiContent.Invoke();
            GUILayout.EndVertical();
        }

        public static void PerformButton(GUIContent content, Action clickCallback = null, params GUILayoutOption[] options)
        {
            if(GUILayout.Button(content, options))
                clickCallback?.Invoke();
        }

        public static void PerformButton(string text, Action clickCallback = null, params GUILayoutOption[] options)
        {
            if(GUILayout.Button(text, options))
                clickCallback?.Invoke();
        }
    }
}
