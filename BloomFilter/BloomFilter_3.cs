namespace AlgorithmsDataStructures;

public class BloomFilterTest {
  [Fact]
  public void Test() {
    BloomFilter filter = new BloomFilter(32);
    Assert.False(filter.IsValue("foo"));
    Assert.False(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));

    filter.Add("foo");
    Assert.True(filter.IsValue("foo"));
    Assert.False(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));

    filter.Add("bar");
    Assert.True(filter.IsValue("foo"));
    Assert.True(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));
  }

  [Fact]
  public void TestMerge() {
    BloomFilter a = new BloomFilter(32);
    a.Add("foo");
    a.Add("boo");
    BloomFilter b = new BloomFilter(32);
    a.Add("bar");
    a.Add("boo");
    BloomFilter c = a.Merge(b);
    Assert.True(c.IsValue("foo"));
    Assert.True(c.IsValue("bar"));
    Assert.True(c.IsValue("boo"));
  }
}

public class BitMaskTest {
  [Fact]
  public void TestSmall() {
    const int size = 6;
    BitMask mask = new BitMask(size);
    Assert.Equal(size, mask.Size());
    for (int i = 0; i < size; ++i) {
      Assert.False(mask.Get(i));
    }

    mask.Set(3);
    for (int i = 0; i < size; ++i) {
      if (i == 3) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }

    mask.Set(5);
    for (int i = 0; i < size; ++i) {
      if (i == 3 || i == 5) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }
  }

  [Fact]
  public void TestLong() {
    const int size = 64;
    BitMask mask = new BitMask(size);
    Assert.Equal(size, mask.Size());
    for (int i = 0; i < size; ++i) {
      Assert.False(mask.Get(i));
    }

    mask.Set(3);
    for (int i = 0; i < size; ++i) {
      if (i == 3) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }

    mask.Set(63);
    for (int i = 0; i < size; ++i) {
      if (i == 3 || i == 63) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }
  }

  [Fact]
  public void TestHuge() {
    const int size = 257;
    BitMask mask = new BitMask(size);
    Assert.Equal(size, mask.Size());
    for (int i = 0; i < size; ++i) {
      Assert.False(mask.Get(i));
    }

    mask.Set(3);
    for (int i = 0; i < size; ++i) {
      if (i == 3) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }

    mask.Set(250);
    for (int i = 0; i < size; ++i) {
      if (i == 3 || i == 250) {
        Assert.True(mask.Get(i));
        continue;
      }
      Assert.False(mask.Get(i));
    }
  }
}

public class RemovableFilterTest {
  [Fact]
  public void Test() {
    RemovableFilter filter = new RemovableFilter(32);
    Assert.False(filter.IsValue("foo"));
    Assert.False(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));

    filter.Add("foo");
    Assert.True(filter.IsValue("foo"));
    Assert.False(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));

    filter.Add("bar");
    Assert.True(filter.IsValue("foo"));
    Assert.True(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));

    filter.Remove("foo");
    Assert.False(filter.IsValue("foo"));
    Assert.True(filter.IsValue("bar"));
    Assert.False(filter.IsValue("hello, world!"));
  }
}

public class BloomFilterToolsTest {
  [Fact]
  public void TestRestore() {
    BloomFilter filter = new BloomFilter(32);
    filter.Add("foo");
    filter.Add("bar");
    Assert.Equal(
        new List<string> {"foo", "bar"},
        BloomFilterTools.Restore(
          filter, new List<string> {"foo", "boo", "bar", "baz"}));
  }
}
