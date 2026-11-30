namespace AlgorithmsDataStructures;

public class PowerSetTest {
  [Fact]
  public void Test() {
    PowerSet<int> s = new PowerSet<int>();
    Assert.Equal(0, s.Size());
    Assert.False(s.Get(42));

    s.Put(1);
    Assert.Equal(1, s.Size());
    Assert.True(s.Get(1));
    Assert.False(s.Get(42));

    s.Put(2);
    s.Put(3);
    Assert.Equal(3, s.Size());
    Assert.True(s.Get(1));
    Assert.True(s.Get(2));
    Assert.True(s.Get(3));
    Assert.False(s.Get(42));

    s.Put(2);
    Assert.Equal(3, s.Size());
    Assert.True(s.Get(2));

    s.Remove(2);
    Assert.Equal(2, s.Size());
    Assert.True(s.Get(1));
    Assert.False(s.Get(2));
    Assert.True(s.Get(3));
    Assert.False(s.Get(42));
  }

  [Fact]
  public void TestCombo() {
    PowerSet<int> a = new PowerSet<int>();
    PowerSet<int> b = new PowerSet<int>();
    PowerSet<int> c;
    a.Put(1);
    a.Put(2);
    a.Put(3);
    a.Put(4);
    a.Put(5);
    b.Put(4);
    b.Put(5);
    b.Put(6);
    b.Put(7);

    c = a.Intersection(b);
    Assert.Equal(2, c.Size());
    Assert.True(c.Get(4));
    Assert.True(c.Get(5));

    c = a.Union(b);
    Assert.Equal(7, c.Size());
    Assert.True(c.Get(1));
    Assert.True(c.Get(2));
    Assert.True(c.Get(3));
    Assert.True(c.Get(4));
    Assert.True(c.Get(5));
    Assert.True(c.Get(6));
    Assert.True(c.Get(7));

    c = a.Difference(b);
    Assert.Equal(3, c.Size());
    Assert.True(c.Get(1));
    Assert.True(c.Get(2));
    Assert.True(c.Get(3));

    Assert.False(a.IsSubset(b));
    Assert.False(b.IsSubset(a));
    b.Remove(6);
    b.Remove(7);
    Assert.True(a.IsSubset(b));
    Assert.False(b.IsSubset(a));
  }
}
