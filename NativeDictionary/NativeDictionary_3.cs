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
      Assert.True(dict.IsKey("qwerty"));
      Assert.Equal(1, dict.Get("qwerty"));
      Assert.True(dict.IsKey("asdf"));
      Assert.Equal(2, dict.Get("asdf"));
      Assert.True(dict.IsKey("zx"));
      Assert.Equal(3, dict.Get("zx"));
      Assert.True(dict.IsKey("foo"));
      Assert.Equal(100, dict.Get("foo"));
      Assert.False(dict.IsKey("bar"));
      Assert.Equal(default(int), dict.Get("bar"));
    }
}
