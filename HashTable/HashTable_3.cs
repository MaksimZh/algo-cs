namespace AlgorithmsDataStructures;

public class HashTableTest {
  [Fact]
  public void Test1() {
    HashTable ht = new HashTable(17, 3);
    Assert.Equal(-1, ht.Find("a"));

    int x = ht.SeekSlot("G");
    Assert.True(x >= 0 && x < ht.size);
    Assert.Equal(x, ht.HashFun("G"));
    Assert.Equal(x, ht.Put("G"));
    Assert.Equal(x, ht.Find("G"));

    int y = ht.SeekSlot("H");
    Assert.True(y >= 0 && y < ht.size);
    Assert.Equal(y, ht.HashFun("H"));
    Assert.Equal(y, ht.Put("H"));
    Assert.Equal(y, ht.Find("H"));

    // Collision with "G"
    int z = ht.SeekSlot("X");
    Assert.True(z >= 0 && z < ht.size);
    Assert.Equal(z, ht.HashFun("X") + 3);
    Assert.Equal(z, ht.Put("X"));
    Assert.Equal(z, ht.Find("X"));

    Assert.Equal(ht.HashFun("I"), ht.Put("I"));
    Assert.Equal(ht.HashFun("J") + 3, ht.Put("J")); // X
    Assert.Equal(ht.HashFun("K"), ht.Put("K"));
    Assert.Equal(ht.HashFun("L"), ht.Put("L"));
    Assert.Equal(ht.HashFun("M") + 3, ht.Put("M")); // J
    Assert.Equal(ht.HashFun("Y") + 6, ht.Put("Y")); // H, K
    Assert.Equal(ht.HashFun("N") + 3, ht.Put("N")); // Y
    Assert.Equal(ht.HashFun("O"), ht.Put("O"));
    Assert.Equal(ht.HashFun("P") + 3, ht.Put("P")); // M
    Assert.Equal(ht.HashFun("Q") + 3, ht.Put("Q")); // N
    Assert.Equal(ht.HashFun("R"), ht.Put("R"));
    Assert.Equal((ht.HashFun("S") + 3) % 17, ht.Put("S")); // P
    Assert.Equal((ht.HashFun("T") + 3) % 17, ht.Put("T")); // Q

    // Occupy last slot.
    Assert.Equal(0, ht.Put("E"));

    // All 17 slots are occupied.
    Assert.Equal(-1, ht.Put("V"));
  }
}

public class HashTableXTest {
  [Fact]
  public void Test1() {
    HashTableX ht = new HashTableX();
    Random rng = new Random();
    Func<int, string> random_string = (int n) => {
      string s = "";
      for (int i = 0; i < n; ++i) {
        s += (char)('a' + rng.Next(0, 26));
      }
      return s;
    };

    for (int i = 0; i < 65537; ++i) {
      string s = random_string(10);
      int x = ht.Put(s)!.Value;
    }

    Assert.Null(ht.Put(random_string(10)));
  }
}
