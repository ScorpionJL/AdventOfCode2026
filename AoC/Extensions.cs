using System.Numerics;

namespace AoC;

public static class Extensions
{
    extension<T>(IEnumerable<T> source) where T : INumber<T>
    {
        public T Product()
        {
            T result = T.One;
            foreach (var element in source) { result *= element; }
            return result;
        }
    }
}
