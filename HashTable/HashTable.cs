using System;
using System.Collections.Generic;

namespace AlgorithmsDataStructures
{
  public class HashTable
  {
    public int size;
    public int step;
    public string [] slots; 

    public HashTable(int sz, int stp)
    {
      size = sz;
      step = stp;
      slots = new string[size];
      for(int i=0; i<size; i++) slots[i] = null;
    }

    public int HashFun(string value)
    {
      int s = 0;
      foreach (char c in value) {
        s += c;
      }
      return s % size;
    }

    public int SeekSlot(string value)
    {
      int index = HashFun(value);
      for (int i = 0; i < size; ++i) {
        if (slots[index] == null) {
          return index;
        }
        index = NextIndex(index);
      }
      return -1;
    }

    public int Put(string value)
    {
      int index = SeekSlot(value);
      if (index >= 0) {
        slots[index] = value;
      }
      return index;
    }

    public int Find(string value)
    {
      int index = HashFun(value);
      for (int i = 0; i < size; ++i) {
        if (slots[index] == null) {
          return -1;
        }
        if (slots[index] == value) {
          return index;
        }
        index = NextIndex(index);
      }
      return -1;
    }

    private int NextIndex(int index) {
      return (index + step) % size;
    }
  }
}
