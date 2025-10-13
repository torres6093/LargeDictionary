namespace TestDictionary;

public class LargeDictionary<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<int, Dictionary<TKey, TValue>> _storage;
    
    private readonly IEqualityComparer<TKey> _comparer;

    public long Count { get; private set; }

    public IEqualityComparer<TKey> Comparer => _comparer;

    public LargeDictionary() : this(0)
    {
    }

    public LargeDictionary(IEqualityComparer<TKey>? comparer) : this(0, comparer)
    {
    }

    public LargeDictionary(int capacity, IEqualityComparer<TKey>? comparer = null)
    {
        _comparer = comparer ?? EqualityComparer<TKey>.Default;
        
        // ~ sqrt for 1st level
        var estimatedFirstLevel = capacity > 0 ? (int)Math.Sqrt(capacity) : 0;
        _storage = new Dictionary<int, Dictionary<TKey, TValue>>(estimatedFirstLevel);
        Count = 0;
    }

    public LargeDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey>? comparer = null)
        : this(0, comparer)
    {
        ArgumentNullException.ThrowIfNull(collection);

        AddRange(collection);
    }

    public LargeDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer = null) 
        : this(dictionary?.Count ?? 0, comparer)
    {
        ArgumentNullException.ThrowIfNull(dictionary);

        AddRange(dictionary);
    }

    public TValue this[TKey key]
    {
        get
        {
            var partitionIndex = GetPartitionIndex(key);
            
            if (_storage.TryGetValue(partitionIndex, out var innerDict))
            {
                return innerDict[key];
            }
            
            throw new KeyNotFoundException($"Key '{key}' not found.");
        }
        set
        {
            var partitionIndex = GetPartitionIndex(key);
            
            if (!_storage.TryGetValue(partitionIndex, out var innerDict))
            {
                innerDict = new Dictionary<TKey, TValue>(_comparer);
                _storage[partitionIndex] = innerDict;
            }

            if (!innerDict.ContainsKey(key))
                Count++;
            
            innerDict[key] = value;
        }
    }

    public void Add(TKey key, TValue value)
    {
        var partitionIndex = GetPartitionIndex(key);
        
        if (!_storage.TryGetValue(partitionIndex, out var innerDict))
        {
            innerDict = new Dictionary<TKey, TValue>(_comparer);
            _storage[partitionIndex] = innerDict;
        }

        innerDict.Add(key, value); // throw exception if key is not new
        Count++;
    }

    public bool TryGetValue(TKey key, out TValue? value)
    {
        var partitionIndex = GetPartitionIndex(key);
        
        if (_storage.TryGetValue(partitionIndex, out var innerDict))
        {
            return innerDict.TryGetValue(key, out value);
        }

        value = default;
        return false;
    }

    public bool ContainsKey(TKey key)
    {
        var partitionIndex = GetPartitionIndex(key);
        
        return _storage.TryGetValue(partitionIndex, out var innerDict) && innerDict.ContainsKey(key);
    }

    public bool Remove(TKey key)
    {
        var partitionIndex = GetPartitionIndex(key);

        if (!_storage.TryGetValue(partitionIndex, out var innerDict))
            return false;
        if (!innerDict.Remove(key))
            return false;

        Count--;

        if (innerDict.Count == 0)
        {
            _storage.Remove(partitionIndex);
        }
                
        return true;
    }

    public void Clear()
    {
        _storage.Clear();
        Count = 0;
    }

    public IEnumerable<TKey> Keys
        => _storage.Values.SelectMany(innerDict => innerDict.Keys);

    public IEnumerable<TValue> Values
        => _storage.Values.SelectMany(innerDict => innerDict.Values);

    public IEnumerable<KeyValuePair<TKey, TValue>> Entries
        => _storage.Values.SelectMany(innerDict => innerDict);

    private void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> collection)
    {
        foreach (var kvp in collection)
        {
            Add(kvp.Key, kvp.Value);
        }
    }

    private int GetPartitionIndex(TKey key)
    {
        if (key is not long longKey)
            return _comparer.GetHashCode(key);
        
        var hash = (int)(longKey ^ (longKey >> 32));
        hash ^= hash >> 16;
        hash ^= hash >> 8;
        return hash;
    }
}
