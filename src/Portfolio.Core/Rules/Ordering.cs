namespace Portfolio.Core.Rules;

public static class Ordering
{
    public static bool TryApply<T>(IReadOnlyDictionary<int, T> items, IReadOnlyList<int> ids, Action<T, int> setPosition)
    {
        if (!items.Keys.Order().SequenceEqual(ids.Order()))
        {
            return false;
        }

        for (var position = 0; position < ids.Count; position++)
        {
            setPosition(items[ids[position]], position);
        }

        return true;
    }
}
