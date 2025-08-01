using System;

namespace Nomad.Functional
{
    public static class LazyExtensions
    {
        private const string NotInitializedMessage = "The value has not been initialized.";

        public static T GetInitializedValue<T>(this Lazy<T> instance)
        {
            return instance.IsValueCreated ? instance.Value : throw new InvalidOperationException(NotInitializedMessage);
        }

        public static T GetInitializedValueOrDefault<T>(this Lazy<T> instance)
        {
            return instance.IsValueCreated ? instance.Value : default;
        }
    }
}
