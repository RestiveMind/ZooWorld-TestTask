namespace ZooWorld.Game
{
    public static class RandomExtensions
    {
        public static T Random<T>(this T[] array)
        {
            if (array.Length == 0) return default;
            var index = UnityEngine.Random.Range(0, array.Length);
            return array[index];
        }
    }
}
