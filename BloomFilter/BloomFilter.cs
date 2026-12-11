using System.Collections.Generic;
using System;
using System.IO;

namespace AlgorithmsDataStructures
{
  public class BloomFilter
  {
    public int filter_len;
    private BitMask mask;

    public BloomFilter(int f_len)
    {
      filter_len = f_len;
      mask = new BitMask(f_len);
    }

    // хэш-функции
    public int Hash1(string str1)
    {
      return Hash(0, 17, str1);
    }

    public int Hash2(string str1)
    {
      return Hash(0, 223, str1);
    }

    private int Hash(int seed, int factor, string str1) {
      int hash = seed;
      for(int i = 0; i < str1.Length; ++i) {
        int code = (int)str1[i];
        hash = (hash * factor + code) % mask.Size();
      }
      return hash;
    }

    public void Add(string str1)
    {
      mask.Set(Hash1(str1));
      mask.Set(Hash2(str1));
    }

    public bool IsValue(string str1)
    {
      return mask.Get(Hash1(str1)) && mask.Get(Hash2(str1));
    }

    // 2.*
    // False positive probability for merged filter is higher because more bits
    // are set.
    public BloomFilter Merge(BloomFilter other) {
      BloomFilter result = new BloomFilter(filter_len);
      if (other.filter_len != filter_len) {
        return result;
      }
      result.mask = mask.Merge(other.mask);
      return result;
    }
  }

  public class BitMask {
    private ulong[] mask_;
    private const int chunk_size_ = sizeof(ulong) * 8;
    private int len_;

    public BitMask(int len) {
      len_ = len;
      mask_ = new ulong[(len - 1) / chunk_size_ + 1];
      for (int i = 0; i < mask_.Length; ++i) {
        mask_[i] = 0;
      }
    }

    public int Size() {
      return len_;
    }

    public void Set(int shift) {
      (int i, ulong m) = IndexMask(shift);
      mask_[i] |= m;
    }

    public bool Get(int shift) {
      (int i, ulong m) = IndexMask(shift);
      return (mask_[i] & m) > 0;
    }

    public BitMask Merge(BitMask other) {
      BitMask result = new BitMask(len_);
      if (len_ != other.len_) {
        return result;
      }
      for (int i = 0; i < mask_.Length; ++i) {
        result.mask_[i] = mask_[i] | other.mask_[i];
      }
      return result;
    }

    private (int, ulong) IndexMask(int shift) {
      int i = 0;
      int s = shift;
      for (; s >= chunk_size_; s -= chunk_size_) {
        ++i;
      }
      return (i, 1ul << s);
    }
  }
}
