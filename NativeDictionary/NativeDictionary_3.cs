namespace AlgorithmsDataStructures;

public class NativeDictionaryTest {
  [Fact]
  public void Test1() {
    NativeDictionary<int> dict = new NativeDictionary<int>(17);
    Assert.False(dict.IsKey("foo"));
    Assert.Equal(default(int), dict.Get("foo"));

    dict.Put("foo", 42);
    Assert.True(dict.IsKey("foo"));
    Assert.Equal(42, dict.Get("foo"));
    Assert.False(dict.IsKey("bar"));
    Assert.Equal(default(int), dict.Get("bar"));

    dict.Put("qwerty", 1);
    dict.Put("asdf", 2);
    dict.Put("zx", 3);
    dict.Put("foo", 100);
    dict.Put("1234", 4);
    dict.Put("5678", 5);
    Assert.True(dict.IsKey("qwerty"));
    Assert.Equal(1, dict.Get("qwerty"));
    Assert.True(dict.IsKey("asdf"));
    Assert.Equal(2, dict.Get("asdf"));
    Assert.True(dict.IsKey("zx"));
    Assert.Equal(3, dict.Get("zx"));
    Assert.True(dict.IsKey("foo"));
    Assert.Equal(100, dict.Get("foo"));
    Assert.True(dict.IsKey("1234"));
    Assert.Equal(4, dict.Get("1234"));
    Assert.True(dict.IsKey("5678"));
    Assert.Equal(5, dict.Get("5678"));
    Assert.False(dict.IsKey("bar"));
    Assert.Equal(default(int), dict.Get("bar"));
  }
}

public class OrdListDictionaryTest {
  [Fact]
  public void Test1() {
    OrdListDictionary<int> dict = new OrdListDictionary<int>();
    Assert.False(dict.IsKey("foo"));
    Assert.Equal(default(int), dict.Get("foo"));

    dict.Put("foo", 42);
    Assert.True(dict.IsKey("foo"));
    Assert.Equal(42, dict.Get("foo"));
    Assert.False(dict.IsKey("bar"));
    Assert.Equal(default(int), dict.Get("bar"));

    dict.Put("qwerty", 1);
    dict.Put("asdf", 2);
    dict.Put("zx", 3);
    dict.Put("foo", 100);
    dict.Put("1234", 4);
    dict.Put("5678", 5);
    dict.Put("x", 6);
    dict.Put("y", 7);
    dict.Put("z", 8);
    Assert.True(dict.IsKey("qwerty"));
    Assert.Equal(1, dict.Get("qwerty"));
    Assert.True(dict.IsKey("asdf"));
    Assert.Equal(2, dict.Get("asdf"));
    Assert.True(dict.IsKey("zx"));
    Assert.Equal(3, dict.Get("zx"));
    Assert.True(dict.IsKey("foo"));
    Assert.Equal(100, dict.Get("foo"));
    Assert.True(dict.IsKey("1234"));
    Assert.Equal(4, dict.Get("1234"));
    Assert.True(dict.IsKey("5678"));
    Assert.Equal(5, dict.Get("5678"));
    Assert.True(dict.IsKey("x"));
    Assert.Equal(6, dict.Get("x"));
    Assert.True(dict.IsKey("y"));
    Assert.Equal(7, dict.Get("y"));
    Assert.True(dict.IsKey("z"));
    Assert.Equal(8, dict.Get("z"));
    Assert.False(dict.IsKey("bar"));
    Assert.Equal(default(int), dict.Get("bar"));
  }
}

public class BitMaskDictionaryTest {
  [Fact]
  public void Test1() {
    BitMaskDictionary<string> dict = new BitMaskDictionary<string>(8);
    Assert.False(dict.IsKey(42));
    Assert.Equal(default(string), dict.Get(42));

    dict.Put(42, "foo");
    Assert.True(dict.IsKey(42));
    Assert.Equal("foo", dict.Get(42));
    Assert.False(dict.IsKey(128));
    Assert.Equal(default(string), dict.Get(128));

    dict.Put(10, "qwerty");
    dict.Put(20, "asdf");
    dict.Put(30, "zx");
    dict.Put(42, "boo");
    dict.Put(40, "1234");
    dict.Put(50, "5678");
    Assert.True(dict.IsKey(10));
    Assert.Equal("qwerty", dict.Get(10));
    Assert.True(dict.IsKey(20));
    Assert.Equal("asdf", dict.Get(20));
    Assert.True(dict.IsKey(30));
    Assert.Equal("zx", dict.Get(30));
    Assert.True(dict.IsKey(42));
    Assert.Equal("boo", dict.Get(42));
    Assert.True(dict.IsKey(40));
    Assert.Equal("1234", dict.Get(40));
    Assert.True(dict.IsKey(50));
    Assert.Equal("5678", dict.Get(50));
    Assert.False(dict.IsKey(128));
    Assert.Equal(default(string), dict.Get(128));
  }
}
