using System;
using System.Collections.Generic;

namespace AlgorithmsDataStructures
{

  public class NativeDictionary<T>
  {
    public int size;
    public string [] slots;
    public T [] values;
    private int step;
    private int salt;

    public NativeDictionary(int sz)
    {
      size = sz;
      step = StepForSize(size);
      salt = new Random().Next(0, size);
      slots = new string[size];
      values = new T[size];
    }

    public int HashFun(string key)
    {
      return System.Linq.Enumerable.Aggregate(key, salt, (acc, c) => acc + c) % size;
    }

    public bool IsKey(string key)
    {
      // возвращает true если ключ имеется,
      // иначе false
      int index = Find(key);
      return Find(key) >= 0 && slots[index] == key;
    }

    public void Put(string key, T value)
    {
      // гарантированно записываем 
      // значение value по ключу key
      int index = Find(key);
      if (index < 0) {
        throw new IndexOutOfRangeException("Dict is full");
      }
      slots[index] = key;
      values[index] = value;
    }

    public T Get(string key)
    {
      // возвращает value для key, 
      // или null если ключ не найден
      int index = Find(key);
      if (index < 0 || slots[index] == null) {
        return default(T);
      }
      return values[index];
    }

    private int Find(string key)
    {
      int index = HashFun(key);
      for (int i = 0; i < size; ++i) {
        if (slots[index] == null || slots[index] == key) {
          return index;
        }
        index = NextIndex(index);
      }
      return -1;
    }

    private int NextIndex(int index) {
      return (index + step) % size;
    }

    private static int StepForSize(int x) {
      for (int d = 2; d < x / 2; ++d) {
        if (x % d != 0) {
          return d;
        }
      }
      return 1;
    }
  }
}
