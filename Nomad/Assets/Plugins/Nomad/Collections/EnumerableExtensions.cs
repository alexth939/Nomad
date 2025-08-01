using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nomad.Collections
{
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Ensures that the resulting sequence contains exactly <paramref name="desiredCount"/> elements,
        /// appending the specified <paramref name="defaultValue"/> to the end of the sequence
        /// if the original <paramref name="source"/> has fewer elements.
        /// </summary>
        /// <typeparam name="T">The type of elements in the sequence.</typeparam>
        /// <param name="source">The input sequence to process.</param>
        /// <param name="defaultValue">The value to append if the source has fewer
        /// than <paramref name="desiredCount"/> elements.</param>
        /// <param name="desiredCount">The total number of elements that the resulting sequence should contain.</param>
        /// <returns>
        /// A sequence of exactly <paramref name="desiredCount"/> elements consisting of the
        /// original items from <paramref name="source"/>,
        /// followed by zero or more instances of <paramref name="defaultValue"/> to reach the desired count.
        /// </returns>
        /// <remarks>
        /// This method does not truncate the input sequence.
        /// If the source has more elements than <paramref name="desiredCount"/>,
        /// all elements will be returned, possibly exceeding the intended count.
        /// </remarks>

        public static IEnumerable<T> AppendMissing<T>(this IEnumerable<T> source, T defaultValue, int desiredCount)
        {
            int returnenElementsCount = 0;

            foreach(var item in source)
            {
                yield return item;

                returnenElementsCount++;
            }

            while(returnenElementsCount < desiredCount)
            {
                yield return defaultValue;

                returnenElementsCount++;
            }
        }

        public static void Traverse<T>(this T node, Func<T, IEnumerable<T>> childrenGetter, Action<T> nodeProcessor)
        {
            nodeProcessor.Invoke(node);
            IEnumerable<T> children = childrenGetter.Invoke(node);

            foreach(T child in children)
            {
                child.Traverse(childrenGetter, nodeProcessor);
            }
        }

        /// <summary>
        ///     Adds the item to specified collection.<br/>
        ///     This extension allows the use of the null-conditional operator (?.)<br/>
        ///     to avoid explicit null checks when adding items to a collection.
        /// <example>
        ///     <code>
        ///         item?.AddMeTo(collection);
        ///     </code>
        /// </example>
        /// </summary>
        /// <typeparam name="T"></typeparam>\
        [Obsolete("This extension is forbidden due to limited applicability.\n" +
            "Please use the 'Nomad.System.CommonExtensions.UseMe' extension for broader context coverage.")]
        public static void AddMeTo<T>(this T item, ICollection<T> collection) => collection.Add(item);

        public static IEnumerable<T> AsEnumerable<T>(this IEnumerable enumerable) where T : class
        {
            foreach(object item in enumerable)
            {
                yield return item as T;
            }
        }

        public static IEnumerable<T> ToEnumerable<T>(this IEnumerable enumerable)
        {
            foreach(object item in enumerable)
            {
                yield return (T)item;
            }
        }

        public static bool IsEmpty<T>(this IEnumerable<T> enumerable)
        {
            int count = enumerable.Count();

            return count.Equals(0);
        }

        /// <summary>
        ///     Splits collection into (1-st) collection whos elements satisfies condition,<br/>
        ///     and (2-nd) collection whos elementss doesn't satisfies condition.
        /// </summary>
        public static (IEnumerable<T>, IEnumerable<T>) SplitBy<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate)
        {
            (IEnumerable<T> First, IEnumerable<T> Second) twoCollections;
            twoCollections.First = enumerable.Where(predicate);
            twoCollections.Second = enumerable.Where(item => predicate.Invoke(item) == false);

            return twoCollections;
        }

        /// <summary>
        ///     Unlike the traditional SingleOrDefault extension,
        ///     returns default even when collection has more than one element.
        /// </summary>
        public static T SingleOrDefaultSafe<T>(this IEnumerable<T> enumerable)
        {
            try
            {
                return enumerable.SingleOrDefault();
            }
            catch(InvalidOperationException)
            {
                return default;
            }
        }

        /// <summary>
        ///     Creates new List&lt;<typeparamref name="T"/>&gt; with this single element.
        /// </summary>
        public static List<T> WrapToList<T>(this T instance) => new() { instance };

        /// <summary>
        ///     Creates new List&lt;<typeparamref name="T"/>&gt; with this single element.
        /// </summary>
        public static List<T> WrapToList<T>(this T instance, int capacity) => new(capacity) { instance };

        /// <summary>
        ///     Yields single element.
        /// </summary>
        public static IEnumerable<T> WrapToEnumerable<T>(this T instance)
        {
            yield return instance;
        }

        public static string JoinToString<T>(this IEnumerable<T> elements, string separator)
        {
            return string.Join(separator, elements.Select(element => $"{element}"));
        }

        public static string JoinToString<T>(this IEnumerable<T> elements, string separator, Func<string, string> stringDecorator = null)
        {
            return string.Join(separator, elements.Select(element => stringDecorator.Invoke(element.ToString())));
        }

        /// <summary>
        ///     Finds indexes of items of specific type.
        /// </summary>
        /// <typeparam name="T">Collection's generic type.</typeparam>
        public static IEnumerator<int> EnumerateIndexesOfType<T>(
            this IEnumerable<T> enumerable,
            Type desiredType,
            EnumeratingOrder mode = EnumeratingOrder.Ascending)
        {
            int currentItemIndex = mode == EnumeratingOrder.Descending ? -enumerable.Count() + 1 : 0;
            var preparedCollection = mode == EnumeratingOrder.Descending ? enumerable.Reverse() : enumerable;
            IEnumerator<T> itemsEnumerator = preparedCollection.GetEnumerator();

            while(itemsEnumerator.MoveNext())
            {
                if(itemsEnumerator.Current.GetType() == desiredType)
                    yield return Math.Abs(currentItemIndex);

                currentItemIndex++;
            }
        }

        public static void RemoveRange<T>(this List<T> list, Range range)
        {
            int startIndex = range.Start.Value;
            int count = range.End.GetOffset(list.Count) - startIndex;
            list.RemoveRange(startIndex, count);
        }

        /// <summary>
        ///     Uses System.Linq.Append to append when element is not null.
        /// </summary>
        /// <returns>New IEnumerable&lt;<typeparamref name="T"/>&gt; if element was added, otherwise original.</returns>
        public static IEnumerable<T> AppendIfNotNull<T>(this IEnumerable<T> enumerable, T value) where T : class
        {
            return value is null ? enumerable : enumerable.Append(value);
        }

        public static float MaxOr(this IEnumerable<float> enumerable, float fallbackValue)
        {
            bool isEnumerableEmpty = enumerable.IsEmpty();
            float result = isEnumerableEmpty ? fallbackValue : enumerable.Max();

            return result;
        }

        public static float MaxOr<T>(this IEnumerable<T> enumerable, Func<T, float> selector, float fallbackValue)
        {
            bool isEnumerableEmpty = enumerable.IsEmpty();
            float result = isEnumerableEmpty ? fallbackValue : enumerable.Max(selector);

            return result;
        }

        public static float AverageOr<T>(this IEnumerable<T> enumerable, Func<T, float> selector, float fallbackValue)
        {
            bool isEnumerableEmpty = enumerable.IsEmpty();
            float result = isEnumerableEmpty ? fallbackValue : enumerable.Average(selector);

            return result;
        }
    }
}
