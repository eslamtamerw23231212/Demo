using System;
using System.Collections;

namespace GenericsC_2
{
    internal class StringEqualityComparer : IEqualityComparer
    {
        public new bool Equals(object? x, object? y)
        {
            string? X = x as string;
            string? Y = y as string;
            if (X == null || Y == null)
            {
                return false;
            }
            return X.ToLower() == Y.ToLower();
        }

        public int GetHashCode(object obj)
        {
            string? value = obj as string;
            return value?.ToLower().GetHashCode() ?? throw new ArgumentException("obj can not be null");
        }
    }
}
