// Рефлексия
//
// 5. Словарь с использованием упорядоченного списка по ключу
// Предлагаемое решение тут слегка напоминает то, что я делал для собственной
// реализации ECS в своём pet-проекте (в итоге я всё-же перешёл на порты с
// адаптерами и вместо своей реализации подключил EnTT). Там важна была плотная
// упаковка данных, чтобы сделать структуру cache-friendly.
// Моя реализация в этом задании использовала упорядоченный (по первому элементу
// кортежа) список кортежей (key, value). Реализация упорядоченного списка
// перекочевала из предыдущего задания и напоминает дерево, что даёт
// логарифмическую сложность операций в худшем случае.

namespace AlgorithmsDataStructures;

public class RemovableFilter {
  private int[] counters_;
  private Func<string, int>[] hashes_;

  public RemovableFilter(int f_len) {
    counters_ = new int[f_len];
    for (int i = 0; i < counters_.Length; ++i) {
      counters_[i] = 0;
    }
    hashes_ = new Func<string, int> [] {
      (s) => Hash(f_len, 0, 17, s),
      (s) => Hash(f_len, 0, 223, s)
    };
  }

  public void Add(string str1) {
    foreach (Func<string, int> h in hashes_) {
      ++counters_[h(str1)];
    }
  }

  public bool IsValue(string str1) {
    foreach (Func<string, int> h in hashes_) {
      if (counters_[h(str1)] == 0) {
        return false;
      }
    }
    return true;
  }

  // 3.*
  public void Remove(string str1) {
    foreach (Func<string, int> h in hashes_) {
      int i = h(str1);
      if (counters_[i] > 0) {
        --counters_[i];
      }
    }
  }

  private static int Hash(int size, int seed, int factor, string str1) {
    int hash = seed;
    for(int i = 0; i < str1.Length; ++i) {
      int code = (int)str1[i];
      hash = (hash * factor + code) % size;
    }
    return hash;
  }
}

// 4.*
// Normally we cannot inverse the hash functions even in limited key space.
// I see only brute-force way, and still it can give false-positives.
public static class BloomFilterTools {
  public static List<string> Restore(BloomFilter filter, List<string> guess) {
    return guess.Where(s => filter.IsValue(s)).ToList();
  }
}
