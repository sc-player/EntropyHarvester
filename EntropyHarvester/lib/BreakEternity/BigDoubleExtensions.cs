namespace EntropyHarvester.lib.BreakEternity
{
    public static class BigDoubleExtensions
    {
        public static BigDouble Sum(this IEnumerable<BigDouble> source) => source.Aggregate((x, y) => x + y);
    }
}
