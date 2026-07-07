using System;
using System.Collections.Generic;
using System.Text;

namespace homework_16
{
    public static class Algorithms
    {
        // where
        public static IEnumerable<T> Where<T>(IEnumerable<T> collection, Func<T, bool> predicate)
        {
            foreach (T item in collection)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }
        }

        // First
        public static T First<T>(IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                return item;
            }

            throw new Exception("colection is empty");
        }

        // firstOrDefault
        public static T FirstOrDefault<T>(IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                return item;
            }

            return default(T);
        }

        // single
        public static T Single<T>(IEnumerable<T> collection, Func<T, bool> predicate)
        {
            T result = default(T);
            bool found = false;

            foreach (T item in collection)
            {
                if (predicate(item))
                {
                    if (found)
                    {
                        throw new Exception("more than one element found");
                    }

                    result = item;
                    found = true;
                }
            }

            if (!found)
            {
                throw new Exception("no matching element");
            }

            return result;
        }

        // SingleOrDefult
        public static T SingleOrDefault<T>(IEnumerable<T> collection, Func<T, bool> predicate)
        {
            T result = default(T);
            bool found = false;

            foreach (T item in collection)
            {
                if (predicate(item))
                {
                    if (found)
                    {
                        throw new Exception("More than one element ");
                    }

                    result = item;
                    found = true;
                }
            }

            return result;
        }

        // any
        public static bool Any<T>(IEnumerable<T> collection, Func<T, bool> predicate)
        {
            foreach (T item in collection)
            {
                if (predicate(item))
                {
                    return true;
                }
            }

            return false;
        }

        // all
        public static bool All<T>(IEnumerable<T> collection, Func<T, bool> predicate)
        {
            foreach (T item in collection)
            {
                if (!predicate(item))
                {
                    return false;
                }
            }

            return true;
        }

        // Count
        public static int Count<T>(IEnumerable<T> collection, Func<T, bool> predicate = null)
        {
            int count = 0;

            foreach (T item in collection)
            {
                if (predicate == null || predicate(item))
                {
                    count++;
                }
            }

            return count;
        }

        // distinct
        public static IEnumerable<T> Distinct<T>(IEnumerable<T> collection)
        {
            List<T> unique = new List<T>();

            foreach (T item in collection)
            {
                bool exists = false;

                foreach (T value in unique)
                {
                    if (EqualityComparer<T>.Default.Equals(item, value))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    unique.Add(item);
                    yield return item;
                }
            }
        }

        // OrderBy
        public static IEnumerable<T> OrderBy<T, TKey>(IEnumerable<T> collection, Func<T, TKey> keySelector)
            where TKey : IComparable<TKey>
        {
            List<T> list = new List<T>();

            foreach (T item in collection)
            {
                list.Add(item);
            }

            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (keySelector(list[j]).CompareTo(keySelector(list[j + 1])) > 0)
                    {
                        T temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }

            foreach (T item in list)
            {
                yield return item;
            }
        }
    }
}
