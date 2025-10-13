namespace LargeDictionary.Tests;

public class LargeDictionaryTests
{
    #region basic tests

    [Fact]
    public void Constructor_Default_CreatesEmptyDictionary()
    {
        var dict = new LargeDictionary<int, string>();

        Assert.Equal(0, dict.Count);
    }

    [Fact]
    public void Constructor_WithCapacity_CreatesEmptyDictionary()
    {
        var dict = new LargeDictionary<int, string>(100);

        Assert.Equal(0, dict.Count);
    }

    [Fact]
    public void Add_IncreasesCount()
    {
        var dict = new LargeDictionary<int, string>();

        dict.Add(1, "one");
        dict.Add(2, "two");
        dict.Add(3, "three");

        Assert.Equal(3, dict.Count);
    }

    [Fact]
    public void Add_DuplicateKey_ThrowsException()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");
        
        Assert.Throws<ArgumentException>(() => dict.Add(1, "duplicate"));
    }

    [Fact]
    public void Indexer_Get_ReturnsCorrectValue()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(42, "answer");

        var value = dict[42];

        Assert.Equal("answer", value);
    }

    [Fact]
    public void Indexer_Set_UpdatesExistingValue()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "old");

        dict[1] = "new";

        Assert.Equal("new", dict[1]);
        Assert.Equal(1, dict.Count);
    }

    [Fact]
    public void Indexer_Set_AddsNewValue()
    {
        var dict = new LargeDictionary<int, string>
        {
            [1] = "new"
        };

        Assert.Equal("new", dict[1]);
        Assert.Equal(1, dict.Count);
    }

    [Fact]
    public void Indexer_Get_NonExistentKey_ThrowsException()
    {
        var dict = new LargeDictionary<int, string>();

        Assert.Throws<KeyNotFoundException>(() => dict[999]);
    }

    [Fact]
    public void ContainsKey_ExistingKey_ReturnsTrue()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");

        var result = dict.ContainsKey(1);

        Assert.True(result);
    }

    [Fact]
    public void ContainsKey_NonExistentKey_ReturnsFalse()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");

        var result = dict.ContainsKey(999);

        Assert.False(result);
    }

    [Fact]
    public void TryGetValue_ExistingKey_ReturnsTrueAndValue()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");

        var result = dict.TryGetValue(1, out var value);

        Assert.True(result);
        Assert.Equal("one", value);
    }

    [Fact]
    public void TryGetValue_NonExistentKey_ReturnsFalse()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");

        var result = dict.TryGetValue(999, out var value);

        Assert.False(result);
        Assert.Null(value);
    }

    [Fact]
    public void Remove_ExistingKey_ReturnsTrueAndDecreasesCount()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");
        dict.Add(2, "two");

        var result = dict.Remove(1);

        Assert.True(result);
        Assert.Equal(1, dict.Count);
        Assert.False(dict.ContainsKey(1));
    }

    [Fact]
    public void Remove_NonExistentKey_ReturnsFalse()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");

        var result = dict.Remove(999);

        Assert.False(result);
        Assert.Equal(1, dict.Count);
    }

    [Fact]
    public void Clear_RemovesAllElements()
    {
        var dict = new LargeDictionary<int, string>();
        dict.Add(1, "one");
        dict.Add(2, "two");
        dict.Add(3, "three");

        dict.Clear();

        Assert.Equal(0, dict.Count);
        Assert.False(dict.ContainsKey(1));
        Assert.False(dict.ContainsKey(2));
        Assert.False(dict.ContainsKey(3));
    }

    #endregion

    #region long keys

    [Fact]
    public void LongKeys_WorksCorrectly()
    {
        var dict = new LargeDictionary<long, long>
        {
            // big
            [long.MaxValue - 1] = 999,
            [long.MaxValue / 2] = 500,
            [1000000000000L] = 123,
            
            // negative
            [-1] = 100,
            [-1000000] = 200,
            [long.MinValue] = 300
        };
        
        // small
        for (long i = 0; i < 1000; i++)
        {
            dict[i] = i * 2;
        }

        Assert.Equal(1006, dict.Count);
        Assert.Equal(999, dict[long.MaxValue - 1]);
        Assert.Equal(500, dict[long.MaxValue / 2]);
        Assert.Equal(0, dict[0]);
        Assert.Equal(123, dict[1000000000000L]);
        Assert.Equal(500, dict[250]);
        Assert.Equal(1998, dict[999]);
        Assert.Equal(100, dict[-1]);
        Assert.Equal(200, dict[-1000000]);
        Assert.Equal(300, dict[long.MinValue]);
    }

    #endregion

    #region comparer

    [Fact]
    public void CustomComparer_CaseInsensitive_TreatsKeysAsEqual()
    {
        var dict = new LargeDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["ABC"] = 1,
            ["abc"] = 2
        };

        Assert.Equal(1, dict.Count);
        Assert.Equal(2, dict["ABC"]);
        Assert.Equal(2, dict["abc"]);
        Assert.Equal(2, dict["AbC"]);
    }

    [Fact]
    public void CustomComparer_CaseInsensitive_ContainsKeyWorks()
    {
        var dict = new LargeDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Hello"] = 123
        };

        Assert.True(dict.ContainsKey("HELLO"));
        Assert.True(dict.ContainsKey("hello"));
        Assert.True(dict.ContainsKey("HeLLo"));
    }

    [Fact]
    public void CustomComparer_CaseInsensitive_RemoveWorks()
    {
        const string originalKey = "Hello";
        
        var dict = new LargeDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            [originalKey] = 123
        };

        var result = dict.Remove("HELLO");

        Assert.True(result);
        Assert.Equal(0, dict.Count);
        Assert.False(dict.ContainsKey(originalKey));
    }

    [Fact]
    public void CustomComparer_CaseSensitive_TreatsKeysAsDifferent()
    {
        var dict = new LargeDictionary<string, int>(StringComparer.Ordinal)
        {
            ["ABC"] = 1,
            ["abc"] = 2
        };

        Assert.Equal(2, dict.Count);
        Assert.Equal(1, dict["ABC"]);
        Assert.Equal(2, dict["abc"]);
    }

    [Fact]
    public void ComparerProperty_ReturnsCorrectComparer()
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        var dict = new LargeDictionary<string, int>(comparer);

        var result = dict.Comparer;

        Assert.Same(comparer, result);
    }

    #endregion

    #region Keys, Values, Entries

    [Fact]
    public void Keys_ReturnsAllKeys()
    {
        var dict = new LargeDictionary<int, string>
        {
            [1] = "one",
            [2] = "two",
            [3] = "three"
        };

        var keys = dict.Keys.ToList();

        Assert.Equal(3, keys.Count);
        Assert.Contains(1, keys);
        Assert.Contains(2, keys);
        Assert.Contains(3, keys);
    }

    [Fact]
    public void Values_ReturnsAllValues()
    {
        var dict = new LargeDictionary<int, string>
        {
            [1] = "one",
            [2] = "two",
            [3] = "three"
        };

        var values = dict.Values.ToList();

        Assert.Equal(3, values.Count);
        Assert.Contains("one", values);
        Assert.Contains("two", values);
        Assert.Contains("three", values);
    }

    [Fact]
    public void Entries_ReturnsAllKeyValuePairs()
    {
        var dict = new LargeDictionary<int, string>
        {
            [1] = "one",
            [2] = "two"
        };

        var entries = dict.Entries.ToList();

        Assert.Equal(2, entries.Count);
        Assert.Contains(new KeyValuePair<int, string>(1, "one"), entries);
        Assert.Contains(new KeyValuePair<int, string>(2, "two"), entries);
    }

    #endregion

    #region big data

    [Fact]
    public void LargeVolume_WorksCorrectly()
    {
        var dict = new LargeDictionary<long, long>();
        const int count = 1_000_000;
        
        for (long i = 0; i < count; i++)
        {
            dict[i] = i * 2;
        }

        Assert.Equal(count, dict.Count);
        
        Assert.Equal(0, dict[0]);
        Assert.Equal(1000, dict[500]);
        Assert.Equal(999998, dict[499999]);
        Assert.Equal(1999998, dict[999999]);
    }

    [Fact]
    public void LargeKeys_WorksCorrectly()
    {
        var dict = new LargeDictionary<long, long>();
        
        for (long i = 0; i < 1000; i++)
        {
            var key = i * 1_000_000_000L;
            dict[key] = i;
        }

        Assert.Equal(1000, dict.Count);
        Assert.Equal(0, dict[0]);
        Assert.Equal(500, dict[500_000_000_000L]);
        Assert.Equal(999, dict[999_000_000_000L]);
    }

    #endregion

    #region edge cases

    [Fact]
    public void EmptyDictionary_WorksCorrectly()
    {
        var dict = new LargeDictionary<int, string>();

        Assert.Equal(0, dict.Count);
        Assert.False(dict.ContainsKey(1));
        Assert.False(dict.TryGetValue(1, out _));
        Assert.False(dict.Remove(1));
        Assert.Empty(dict.Keys);
        Assert.Empty(dict.Values);

        dict.Clear(); // no exception
        Assert.Equal(0, dict.Count);
    }

    [Fact]
    public void NullValue_WorksCorrectly()
    {
        var dict = new LargeDictionary<int, string?>
        {
            [1] = null
        };

        Assert.Equal(1, dict.Count);
        Assert.True(dict.ContainsKey(1));
        Assert.Null(dict[1]);
        Assert.True(dict.TryGetValue(1, out var value));
        Assert.Null(value);
    }

    [Fact]
    public void MultiplePartitions_DataDistributed()
    {
        var dict = new LargeDictionary<long, long>
        {
            [0] = 0,
            [int.MaxValue] = 1,
            [(long)int.MaxValue * 2] = 2,
            [long.MaxValue - 1] = 3,
            [long.MaxValue - int.MaxValue] = 4
        };

        Assert.Equal(5, dict.Count);
        Assert.Equal(0, dict[0]);
        Assert.Equal(1, dict[int.MaxValue]);
        Assert.Equal(2, dict[(long)int.MaxValue * 2]);
        Assert.Equal(3, dict[long.MaxValue - 1]);
        Assert.Equal(4, dict[long.MaxValue - int.MaxValue]);
    }

    #endregion

    #region constructors

    [Fact]
    public void Constructor_WithDictionary_CopiesAllElements()
    {
        var source = new Dictionary<int, string>
        {
            { 1, "one" },
            { 2, "two" },
            { 3, "three" }
        };

        var dict = new LargeDictionary<int, string>(source);

        Assert.Equal(3, dict.Count);
        Assert.Equal("one", dict[1]);
        Assert.Equal("two", dict[2]);
        Assert.Equal("three", dict[3]);
    }

    [Fact]
    public void Constructor_WithDictionary_NullThrowsException()
    {
        Dictionary<int, string>? source = null;

        Assert.Throws<ArgumentNullException>(() => new LargeDictionary<int, string>(source!));
    }

    [Fact]
    public void Constructor_WithDictionaryAndComparer_UseComparer()
    {
        var source = new Dictionary<string, int>
        {
            { "ABC", 1 },
            { "DEF", 2 }
        };

        var dict = new LargeDictionary<string, int>(source, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(2, dict.Count);
        Assert.Equal(1, dict["abc"]);
        Assert.Equal(2, dict["def"]);
    }

    [Fact]
    public void Constructor_WithEnumerable_CopiesAllElements()
    {
        var source = new List<KeyValuePair<int, string>>
        {
            new(1, "one"),
            new(2, "two"),
            new(3, "three")
        };

        var dict = new LargeDictionary<int, string>(source);

        Assert.Equal(3, dict.Count);
        Assert.Equal("one", dict[1]);
        Assert.Equal("two", dict[2]);
        Assert.Equal("three", dict[3]);
    }

    [Fact]
    public void Constructor_WithEnumerable_NullThrowsException()
    {
        IEnumerable<KeyValuePair<int, string>>? source = null;

        Assert.Throws<ArgumentNullException>(() => new LargeDictionary<int, string>(source!));
    }

    [Fact]
    public void Constructor_WithEnumerableAndComparer_UseComparer()
    {
        var source = new List<KeyValuePair<string, int>>
        {
            new("Hello", 1),
            new("World", 2)
        };

        var dict = new LargeDictionary<string, int>(source, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(2, dict.Count);
        Assert.True(dict.ContainsKey("HELLO"));
        Assert.True(dict.ContainsKey("world"));
    }

    [Fact]
    public void Constructor_WithDuplicateKeysInEnumerable_ThrowsException()
    {
        var source = new List<KeyValuePair<int, string>>
        {
            new(1, "one"),
            new(1, "duplicate")
        };

        Assert.Throws<ArgumentException>(() => new LargeDictionary<int, string>(source));
    }

    [Fact]
    public void Constructor_WithEmptyDictionary_CreatesEmptyDictionary()
    {
        var source = new Dictionary<int, string>();

        var dict = new LargeDictionary<int, string>(source);

        Assert.Equal(0, dict.Count);
    }

    [Fact]
    public void Constructor_WithLargeDictionary_CopiesFromAnotherLargeDictionary()
    {
        var source = new LargeDictionary<long, long>();
        for (long i = 0; i < 1000; i++)
        {
            source[i] = i * 2;
        }

        var dict = new LargeDictionary<long, long>(source.Entries);

        Assert.Equal(1000, dict.Count);
        Assert.Equal(0, dict[0]);
        Assert.Equal(1000, dict[500]);
        Assert.Equal(1998, dict[999]);
    }

    #endregion
}

