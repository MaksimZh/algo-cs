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
      for (int i = 0; i < hash_table.slots.Length; ++i) {
        if (hash_table.flags[i] == HashTable<T>.Flag.Full &&
            set2.Get(hash_table.slots[i])) {
          result.Put(hash_table.slots[i]);
        }
      }
      return result;
    }

    public PowerSet<T> Union(PowerSet<T> set2)
    {
      PowerSet<T> result = new PowerSet<T>();
      for (int i = 0; i < hash_table.slots.Length; ++i) {
        if (hash_table.flags[i] == HashTable<T>.Flag.Full) {
          result.Put(hash_table.slots[i]);
        }
      }
      for (int i = 0; i < set2.hash_table.slots.Length; ++i) {
        if (set2.hash_table.flags[i] == HashTable<T>.Flag.Full) {
          result.Put(set2.hash_table.slots[i]);
        }
      }
      return result;
    }

    public PowerSet<T> Difference(PowerSet<T> set2)
    {
      PowerSet<T> result = new PowerSet<T>();
      for (int i = 0; i < hash_table.slots.Length; ++i) {
        if (hash_table.flags[i] == HashTable<T>.Flag.Full &&
            !set2.Get(hash_table.slots[i])) {
          result.Put(hash_table.slots[i]);
        }
      }
      return result;
    }

    public bool IsSubset(PowerSet<T> set2)
    {
      for (int i = 0; i < set2.hash_table.slots.Length; ++i) {
        if (set2.hash_table.flags[i] == HashTable<T>.Flag.Full &&
            !Get(set2.hash_table.slots[i])) {
          return false;
        }
      }
      return true;
    }

    public bool Equals(PowerSet<T> set2)
    {
      if (Size() != set2.Size()) {
        return false;
      }
      for (int i = 0; i < hash_table.slots.Length; ++i) {
        if (hash_table.flags[i] == HashTable<T>.Flag.Full &&
            !set2.Get(hash_table.slots[i])) {
          return false;
        }
      }
      return true;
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
    public T[] slots;
    public Flag[] flags;
    private Random rng;
    private Func<T, int> pre_hash;
    private Func<T, int> hash_func_1;
    private Func<T, int> hash_func_2;
    private int count;

    public HashTable(Func<T, int> pre_hash_) {
      pre_hash = pre_hash_;
      prime_list = new int[] {67, 71, 73, 79, 83, 89, 97, 101};
      size_list = new LinkedList<int>([17, 31, 61, 127, 257, 509, 1021, 2053,
                                      4093, 8191, 16381, 32771, 65537]);
      NewTable(size_list.First!.Value);
      count = 0;
      rng = new Random();
      ResetHashFuncs();
    }

    public int Size { get { return slots.Length; }}
    public int Count { get { return count; }}

    public int? Put(T value) {
      int? index = SeekSlot(value, for_insert: true);
      if (index == null) {
        return Extend() ? Put(value) : null;
      }
      if (EqualityComparer<T>.Default.Equals(value, slots[index!.Value])) {
        return null;
      }
      slots[index!.Value] = value;
      flags[index.Value] = Flag.Full;
      ++count;
      return index;
    }

    public int? Find(T value) {
      int? index = SeekSlot(value, for_insert: false);
      if (index == null) {
        return null;
      }
      return EqualityComparer<T>.Default.Equals(value, slots[index!.Value])
        ? index : null;
    }

    public bool Remove(T value) {
      int? maybe_index = SeekSlot(value, for_insert: false);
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
      slots = new T[size];
      flags = new Flag[size];
      for (int i = 0; i < size; ++i) {
        flags[i] = Flag.Empty;
      }
    }

    private int? SeekSlot(T value, bool for_insert) {
      Flag skip_flag = for_insert ? Flag.Full : Flag.Empty;
      int a = hash_func_1(value);
      int b = hash_func_2(value);
      for (int i = 0; i < Size; ++i) {
        int x = (a + b * i) % Size;
        int y = (b + a * i) % Size;
        if (flags[x] != skip_flag ||
            (flags[x] == Flag.Full &&
             EqualityComparer<T>.Default.Equals(value, slots[x]))) {
          return x;
        }
        if (flags[y] != skip_flag ||
            (flags[y] == Flag.Full &&
             EqualityComparer<T>.Default.Equals(value, slots[y]))) {
          return y;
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
      return ((a * x + b) % p) % m;
    }
  }
}
