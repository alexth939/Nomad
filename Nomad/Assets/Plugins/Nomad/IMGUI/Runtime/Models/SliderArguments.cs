using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Nomad.IMGUI.Runtime.Models
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class SliderArguments
    {
        private static readonly Stack<SliderArguments> _pool = new();

        private SliderArguments()
        { }

        public float Value { get; set; }

        public float MaxValue { get; set; }

        public float MinValue { get; set; }

        public Rect Position { get; set; }

        public static SliderArguments Rent() => _pool.Count > 0 ? _pool.Pop() : new();

        public void Release() => _pool.Push(this);
    }
}
