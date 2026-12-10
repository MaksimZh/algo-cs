using System;
using System.Collections.Generic;

namespace AlgorithmsDataStructures
{
  // наследуйте этот класс от HashTable
  // или расширьте его методами из HashTable
  public class PowerSet<T>
  {
    private HashTable<T> hash_table;

    public PowerSet()
    {
      hash_table = new HashTable<T>(
          x => x is null ? 0 : EqualityComparer<T>.Default.GetHashCode(x));
    }

    public int Size()
    {
        return hash_table.Count;
    }

    public void Put(T value)
    {
      hash_table.Put(value);
    }

    public bool Get(T value)
    {
      return hash_table.Find(value) != null;
    }

    public bool Remove(T value)
    {
      return hash_table.Remove(value);
    }

    public PowerSet<T> Intersection(PowerSet<T> set2)
    {
      PowerSet<T> result = new PowerSet<T>();
      foreach (T x in hash_table.GetAll()) {
        if (set2.Get(x)) {
          result.Put(x);
        }
      }
      return result;
    }

    public PowerSet<T> Union(PowerSet<T> set2)
    {
      PowerSet<T> result = new PowerSet<T>();
      foreach (T x in hash_table.GetAll()) {
        result.Put(x);
      }
      foreach (T x in set2.hash_table.GetAll()) {
        result.Put(x);
      }
      return result;
    }

    public PowerSet<T> Difference(PowerSet<T> set2)
    {
      PowerSet<T> result = new PowerSet<T>();
      foreach (T x in hash_table.GetAll()) {
        if (!set2.Get(x)) {
          result.Put(x);
        }
      }
      return result;
    }

    public bool IsSubset(PowerSet<T> set2)
    {
      if (set2.Size() > Size()) {
        return false;
      }
      foreach (T x in set2.hash_table.GetAll()) {
        if (!Get(x)) {
          return false;
        }
      }
      return true;
    }

    public bool Equals(PowerSet<T> set2)
    {
      return Size() == set2.Size() && IsSubset(set2);
    }

    public List<T> GetAll() {
      return hash_table.GetAll();
    }
  }

  public class HashTable<T> {

    public enum Flag {
      Empty,
      Full,
      Removed
    }

    private int[] prime_list;
    private LinkedList<int> size_list;
    private T[] slots;
    private Flag[] flags;
    private Random rng;
    private Func<T, int> pre_hash;
    private Func<T, int> hash_func_1;
    private Func<T, int> hash_func_2;
    private int count;

    public HashTable(Func<T, int> pre_hash_) {
      pre_hash = pre_hash_;
      prime_list = new int[] {67, 71, 73, 79, 83, 89, 97, 101};
      size_list = new LinkedList<int>(new int[] {
          17, 31, 61, 127, 257, 509, 1021, 2053,
          4093, 8191, 16381, 32771, 65537
      });
      NewTable(size_list.First!.Value);
      count = 0;
      rng = new Random();
      ResetHashFuncs();
    }

    public int Size { get { return slots.Length; }}
    public int Count { get { return count; }}

    public int? Put(T value) {
      int? index = SeekSlot(value);
      if (index == null) {
        return Extend() ? Put(value) : null;
      }
      if (flags[index!.Value] == Flag.Full) {
        return null;
      }
      slots[index!.Value] = value;
      flags[index.Value] = Flag.Full;
      ++count;
      return index;
    }

    public int? Find(T value) {
      int? index = SeekSlot(value);
      if (index == null) {
        return null;
      }
      return flags[index!.Value] == Flag.Full ? index : null;
    }

    public T Get(int index) {
      return slots[index];
    }

    public bool Remove(T value) {
      int? maybe_index = SeekSlot(value);
      if (maybe_index == null) {
        return false;
      }
      int index = maybe_index!.Value;
      if (flags[index] != Flag.Full) {
        return false;
      }
      slots[index] = default(T);
      flags[index] = Flag.Removed;
      --count;
      return true;
    }

    public List<T> GetAll() {
      List<T> result = new List<T>(count);
      for (int i = 0; i < Size; ++i) {
        if (flags[i] == Flag.Full) {
          result.Add(slots[i]);
        }
      }
      return result;
    }

    private bool Extend() {
      if (size_list.Count == 1) {
        return false;
      }
      size_list.RemoveFirst();
      T[] old_slots = slots;
      Flag[] old_flags = flags;
      NewTable(size_list.First!.Value);
      ResetHashFuncs();
      for (int i = 0; i < old_flags.Length; ++i) {
        if (old_flags[i] == Flag.Full) {
          Put(old_slots[i]);
        }
      }
      return true;
    }

    private void NewTable(int size) {
      count = 0;
      slots = new T[size];
      flags = new Flag[size];
      for (int i = 0; i < size; ++i) {
        flags[i] = Flag.Empty;
      }
    }

    private int? SeekSlot(T value) {
      int a = hash_func_1(value);
      int b = 1 + hash_func_2(value) % (Size - 1);
      for (int i = 0; i < Size; ++i) {
        int x = (int)((a + (long)b * i) % Size);
        if (flags[x] == Flag.Empty ||
            (flags[x] == Flag.Full &&
             EqualityComparer<T>.Default.Equals(value, slots[x]))) {
          return x;
        }
      }
      return null;
    }

    private void ResetHashFuncs() {
      hash_func_1 = MakeRandomHashFunc();
      hash_func_2 = MakeRandomHashFunc();
    }

    private Func<T, int> MakeRandomHashFunc() {
      int p = prime_list[rng.Next(0, prime_list.Length)];
      int a = rng.Next(1, p);
      int b = rng.Next(0, p);
      return x => Hash(a, b, p, Size, x);
    }

    private int Hash(int a, int b, int p, int m, T value) {
      int x = pre_hash(value);
      long h = ((long)a * x + b) % p;
      return (int)((h + p) % p % m);
    }
  }
}
