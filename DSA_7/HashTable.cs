namespace DSA_7;

public class HashTable
{
    private readonly Entry?[] _entries;

    public HashTable(int n)
    {
        _entries = new Entry[n];
    }

    public int Count { get; private set; }
    public int Comparisons { get; private set; }

    public bool Add(string key, string value)
    {
        if (Count >= _entries.Length)
        {
            return false;
        }

        int index = HashIndex(key);
        while (_entries[index] is not null) // 23
        {
            if (_entries[index]?.Key == key)
            {
                return false;
            }
            
            index++;
            if (index == _entries.Length)
            {
                index = 0;
            }
        }

        _entries[index] = new Entry(key, value);
        Count++;
        return true;
    }
    
    

    public string? GetValue(string key)
    {
        Comparisons = 0;
        int index = HashIndex(key);
        int startIndex = index;
        
        while (_entries[index] is Entry{Key: var k} && k != key)
        {
            Comparisons++;
            
            index++;
            if (index >= _entries.Length)
            {
                index = 0;
            }
            

            if (index == startIndex)
            {
                break;
            }
        }

        Comparisons++;

        return _entries[index]?.Value;
    }

    private int HashIndex(string key)
    {
        return (int)(JenkinsHashFunction(key) % (uint)_entries.Length);
    }

    private static uint JenkinsHashFunction(string key)
    {
        int i = 0;
        uint hash = 0;
        while (i != key.Length) {
            hash += key[i++];
            hash += hash << 10;
            hash ^= hash >> 6;
        }
        hash += hash << 3;
        hash ^= hash >> 11;
        hash += hash << 15;
        return hash;
    }

    private class Entry
    {
        private readonly string _key;
        private readonly string _value;

        public Entry(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public string Key
        {
            get => _key;
            init
            {
                if (string.IsNullOrEmpty(value) || value.Length > 20)
                {
                    throw new ArgumentException("Invalid key parameter!");
                }

                _key = value;
            }
        }
        
        public string Value
        {
            get => _value;
            init
            {
                if (value is null || value.Length > 200)
                {
                    throw new ArgumentException("Invalid value parameter!");
                }

                _value = value;
            }
        }
    }
}