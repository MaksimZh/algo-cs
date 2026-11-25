// Рефлексия
//
// 4. Проверка строки на палиндром
// На первый взгляд, для строк это выглядит избыточно - проще пробежаться в 
// цикле по строке с двух концов, но есть нюансы. Во-первых, у нас может не быть
// всей строки как массива - это может быть поток символов или байтов. Во-вторых
// символы и байты - не одно и то же, а декодировать условный UTF-8 с конца
// трудновато. Поэтому действительно может быть проще перевести строку в очередь
// из символов (не байтов), а потом работать уже с ней. Тут и архитектурный
// момент: мы хотим забирать данные именно с концов, а не random-access. Это
// двусторонняя очередь, а не массив.
//
// 5. Минимальный элемент деки за O(1)
// Тут я взял решение похожей задачи - сделал деку на основе двух стеков, а для
// них решение с минимумом за O(1) уже было. Потом просто сравнивал минимумы из
// стеков - а это то же O(1).
// Решение со второй очередью так и не понял.
// Добавим 5: основная [5], дополнительная [5]
// Добавим 2: основная [5, 2], дополнительная [2]
// Тут мы потеряли 5 в дополнительной деке
// Удалим 2: основная [5], дополнительная []
// А 5 мы уже потеряли - нет минимума?
//
// 6. Двусторонняя очередь на базе динамического массива
// Я взял стандартный динамический массив, так что логика не смешалась.
// Очередь начинает расти от середины массива, чтобы снизить вероятность
// перехода через край и обратно.
// Если делать свою реализацию массива, то было бы интересно сделать такой
// вариант: массив растёт по мере необходимости, при реаллокации копируются
// только один или два блока - элементы очереди.

namespace AlgorithmsDataStructures;

using System;
using System.Collections.Generic;

using HashFunc = Func<string, int>;

public class HashTableX {

  private int[] prime_list;
  private LinkedList<int> size_list;
  private string?[] slots;
  private Random rng;
  private HashFunc hash_func_1;
  private HashFunc hash_func_2;

  public HashTableX() {
    prime_list = new int[] {67, 71, 73, 79, 83, 89, 97, 101};
    size_list = new LinkedList<int>([17, 31, 61, 127, 257, 509, 1021, 2053,
                                     4093, 8191, 16381, 32771, 65537]);
    slots = NewSlots(size_list.First!.Value);
    rng = new Random();
    ResetHashFuncs();
  }

  public int Size { get { return slots.Length; }}

  public int? Put(string value) {
    int? index = SeekSlot(value);
    if (index != null) {
      slots[index!.Value] = value;
      return index;
    }
    if (!Extend()) {
      return null;
    }
    return Put(value);
  }

  // 3.* Use next prime number as size
  private bool Extend() {
    if (size_list.Count == 1) {
      return false;
    }
    size_list.RemoveFirst();
    string?[] old_slots = slots;
    slots = NewSlots(size_list.First!.Value);
    ResetHashFuncs();
    foreach (string? s in old_slots) {
      if (s != null) {
        Put(s);
      }
    }
    return true;
  }

  private static string?[] NewSlots(int size) {
    string?[] s = new string?[size];
    for (int i = 0; i < s.Length; ++i) {
      s[i] = null;
    }
    return s;
  }

  // 4.* Using two hash functions to seek the slot. First wins.
  private int? SeekSlot(string value) {
    int a = hash_func_1(value);
    int b = hash_func_2(value);
    for (int i = 0; i < Size; ++i) {
      int x = (a + b * i) % Size;
      int y = (b + a * i) % Size;
      if (x >= slots.Length || x < 0) {
        Console.WriteLine(x);
      }
      if (y >= slots.Length || y < 0) {
        Console.WriteLine(y);
      }
      if (slots[x] == null) {
        return x;
      }
      if (slots[y] == null) {
        return y;
      }
    }
    return null;
  }

  private void ResetHashFuncs() {
    hash_func_1 = MakeRandomHashFunc();
    hash_func_2 = MakeRandomHashFunc();
  }

  // 5.* Random coefficients are kind of salt to make the hash function
  // unpredictable.
  private HashFunc MakeRandomHashFunc() {
    int p = prime_list[rng.Next(0, prime_list.Length)];
    int a = rng.Next(1, p);
    int b = rng.Next(0, p);
    return x => Hash(a, b, p, Size, x);
  }

  private static int Hash(int a, int b, int p, int m, string value) {
    int x = 0;
    foreach (char c in value) {
      x = (x + c) % 997;
    }
    return ((a * x + b) % p) % m;
  }
}
