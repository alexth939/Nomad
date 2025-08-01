using System;
using UnityEngine;
using Nomad.IMGUI.Runtime.Models;

namespace Nomad.IMGUI.Runtime
{
    public static class MoreGUI
    {
        public static void PerformHorizontalSlider(Action<SliderArguments> argumentsSetter, out float outValue)
        {
            var arguments = SliderArguments.Rent();
            argumentsSetter.Invoke(arguments);

            outValue = GUI.HorizontalSlider(
                position: arguments.Position,
                value: arguments.Value,
                leftValue: arguments.MinValue,
                rightValue: arguments.MaxValue);

            arguments.Release();
        }

        public static void PerformVerticalSlider(Action<SliderArguments> argumentsSetter, out float outValue)
        {
            var arguments = SliderArguments.Rent();
            argumentsSetter.Invoke(arguments);

            outValue = GUI.VerticalSlider(
                position: arguments.Position,
                value: arguments.Value,
                topValue: arguments.MinValue,
                bottomValue: arguments.MaxValue);

            arguments.Release();
        }

        /// <summary>
        ///     Draws guiContent then restores initial state.
        /// </summary>
        public static void OverrideEnabledOption(bool isEnabled, Action guiContent)
        {
            bool initialOptionValue = GUI.enabled;

            GUI.enabled = isEnabled;
            guiContent.Invoke();
            GUI.enabled = initialOptionValue;
        }
    }
}
