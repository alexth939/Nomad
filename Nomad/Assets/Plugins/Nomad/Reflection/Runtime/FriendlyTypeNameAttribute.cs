using System;

namespace Nomad.Reflection.Runtime
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class FriendlyTypeNameAttribute : Attribute
    {
        public string Text { get; }

        public FriendlyTypeNameAttribute(string text) => Text = text;

        /// <summary>
        /// <para>
        ///     Returns friendly type name if defined by attribute.
        /// </para>
        /// <para>
        ///     <b>Fallback:</b>
        ///     <br></br>
        ///     Returns default <b>type.Name</b>, whithout namespaces.
        /// </para>
        /// </summary>
        /// <param name="type"></param>
        /// <param name="friendlyTypeName"></param>
        /// <returns></returns>
        public static bool TryGet(Type type, out string friendlyTypeName)
        {
            Attribute attribute = null;

            if(type is null)
            {
                friendlyTypeName = null;
            }
            else
            {
                attribute = GetCustomAttribute(type, typeof(FriendlyTypeNameAttribute));
                friendlyTypeName = (attribute as FriendlyTypeNameAttribute)?.Text;
                friendlyTypeName ??= type.Name;
            }

            return attribute is not null;
        }
    }
}
