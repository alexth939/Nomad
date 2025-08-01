using UnityEngine;

namespace Nomad.Math
{
    public static class Vector3Extensions
    {
        public static Vector2 GetXZ(this Vector3 source) => new(source.x, source.z);

        public static Vector3 GetXZY(this Vector3 source) => new(source.x, source.z, source.y);
    }
}
