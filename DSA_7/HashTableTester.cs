namespace DSA_7;

public static class HashTableTester
{
    public static int[] Test(int[] x)
    {
        int[] y = new int[x.Length];
        for (int i = 0; i < x.Length; i++)
        {
            HashTable hashTable = new HashTable(x[i] * 2);

            string lastKey = "";
            while (hashTable.Count != x[i])
            {
                lastKey = Generator.GenKey();
                hashTable.Add(lastKey, Generator.GenValue());
            }

            hashTable.GetValue(lastKey);
            y[i] = hashTable.Comparisons;
        }

        return y;
    }
}