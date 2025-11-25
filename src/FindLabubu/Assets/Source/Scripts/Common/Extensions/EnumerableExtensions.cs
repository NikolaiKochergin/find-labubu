using System;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

namespace Source.Scripts.Common.Extensions
{
    public static class EnumerableExtensions
    {
        public static bool TryGetFirst<T>(this IEnumerable<T> enumerable, Predicate<T> condition, out T result)
        {
            result = default;
            foreach (T item in enumerable)
            {
                if (condition.Invoke(item))
                {
                    result = item;
                    return true;
                }
            }

            return false;
        }

        public static bool Contains<T>(this IEnumerable<T> enumerable, Predicate<T> condition) =>
            enumerable.Any(condition.Invoke);

        public static int IndexOf<T>(this IEnumerable<T> enumerable, T item)
        {
            if (enumerable == null) throw new ArgumentNullException(nameof(enumerable));

            int index = 0;
            foreach (T element in enumerable)
            {
                if (EqualityComparer<T>.Default.Equals(element, item))
                    return index;
                index++;
            }

            return -1;
        }

        public static bool ContainsAll<T, TCompare>(this IEnumerable<T> enumerable, IEnumerable<T> items,
            Func<T, TCompare> compare)
        {
            HashSet<TCompare> targetValues = new(enumerable.Select(compare));

            foreach (T item in items)
            {
                if (!targetValues.Contains(compare(item)))
                    return false;
            }

            return true;
        }

        public static List<T> Shuffle<T>(this List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[j], list[i]) = (list[i], list[j]);
            }

            return list;
        }

        public static T GetRandomElement<T>(this IReadOnlyList<T> list) =>
            list[Random.Range(0, list.Count)];

        public static T GetRandomElement<T>(this IReadOnlyList<T> list, T exclude) =>
            list
                .Where(l => Equals(l, exclude) == false)
                .ToList()
                .GetRandomElement();

        public static void CopyTo<T>(this IReadOnlyList<T> from, List<T> to) =>
            to.AddRange(from);
    }
}