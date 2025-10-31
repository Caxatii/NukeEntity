namespace _Project.Core.Сalculations
{
    public static class LayerComparator
    {
        public static bool Has(int firstLayer, int secondLayer) => 
            (firstLayer & (1 << secondLayer)) != 0;
    }
}