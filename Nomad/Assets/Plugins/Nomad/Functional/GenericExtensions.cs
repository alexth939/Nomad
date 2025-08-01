using System;

namespace Nomad.Functional
{
    public static class GenericExtensions
    {
        /// <summary>
        ///     Reverses Consumer-Consumable relation.<br/>
        ///     Allows treating the current object as an argument to a consumer,
        ///     enabling fluent chaining and null-safe invocation with the ?. operator.
        /// <example>
        ///     <code>
        ///         item?.UseMe(collection.Add);
        ///     </code>
        /// </example>
        /// </summary>
        public static void UseMe<T>(this T consumable, Action<T> consumer) => consumer.Invoke(consumable);

        /// <summary>
        ///     Reverses Consumer-Consumable relation.<br/>
        ///     Allows treating the current object as an argument to a consumer,
        ///     enabling fluent chaining and null-safe invocation with the ?. operator.
        /// <example>
        ///     <code>
        ///         int number = 12.UseMe(System.Math.Abs);
        ///     </code>
        /// </example>
        /// </summary>
        public static TOutput UseMe<TInput, TOutput>(this TInput consumable, Func<TInput, TOutput> consumer) => consumer.Invoke(consumable);

        /// <summary>
        /// Encapsulates a Func delegate that <b>may be non-nullable</b>, converting it into a <b>nullable</b> Func&lt;object&gt; delegate.
        /// <br/>
        /// <b>Note:</b> Value types will be <b>boxed</b> when invoked.
        /// <example>
        /// <code>
        ///     object encapsulatedTOrNull = (EncapsulatedDelegate as Func&lt;T&gt;).ForceNullable()?.Invoke();
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TOutput">The type of the return value of the Func delegate.</typeparam>
        /// <param name="function">The non-null Func delegate to encapsulate.</param>
        /// <returns>A nullable <b>Func&lt;object&gt;</b> delegate that wraps the original Func delegate.</returns>
        public static Func<object> ForceNullable<TOutput>(this Func<TOutput> function)
        {
            return function is not null ? () => function.Invoke() : null;
        }

        /// <summary>
        /// Encapsulates a Func delegate that <b>may be non-nullable</b>, converting it into a <b>nullable</b> Func&lt;TInput, object&gt; delegate.
        /// <br/>
        /// <b>Note:</b> Value types will be <b>boxed</b> when invoked.
        /// <example>
        /// <code>
        ///     object encapsulatedTOrNull = (EncapsulatedDelegate as Func&lt;FakeTaskResult&lt;TInput&gt;, T&gt;).ForceNullable()?.Invoke(input);
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TInput">The type of the input value of the Func delegate.</typeparam>
        /// <typeparam name="TOutput">The type of the return value of the Func delegate.</typeparam>
        /// <param name="function">The non-null Func delegate to encapsulate.</param>
        /// <returns>A nullable <b>Func&lt;TInput, object&gt;</b> delegate that wraps the original Func delegate.</returns>
        public static Func<TInput, object> ForceNullable<TInput, TOutput>(this Func<TInput, TOutput> function)
        {
            return function is not null ? input => function.Invoke(input) : null;
        }
    }
}
