using System;

namespace Utils
{
    public static class EnumExtensions
    {
        public static T GetRandom<T>() where T : Enum
        {
            Array values = Enum.GetValues(typeof(T));
            return (T)values.GetValue(UnityEngine.Random.Range(0, values.Length));
        }
    }
}