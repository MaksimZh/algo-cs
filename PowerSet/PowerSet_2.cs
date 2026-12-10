// Рефлексия
//
// 3. Динамическая хэш-таблица
// Тут я не использовал реаллокацию с перераспределением. Вместо этого я создавал
// новый массив и заполнял его элементами старой хэш-таблицы так, как будто они
// вставляются в неё. Это избавляет от проблемы, когда в нужном месте уже есть
// старый неперемещённый элемент (а если его потом убрать, и ячейка станет пустой,
// то поиск сломается).
//
// 5. ddos хэш-таблицы и соль
// Я сделал именно статическую соль. Она генерировалась случайно при каждом
// изменении размера таблицы (и при создании), но была общей для всех элементов.
// Про нестатическую соль так и не понял. Если одинаковые значения хешируются
// по-разному, то мы не можем осуществить поиск быстрее, чем за O(N), ведь
// нужно будет сравнить хэш с каждым значением с учётом его индивидуальной соли.

namespace AlgorithmsDataStructures;

public static class PowerSetTools {
  public static PowerSet<(T, U)> Cartesian<T, U>(
      PowerSet<T> a, PowerSet<U> b) {
    PowerSet<(T, U)> result = new PowerSet<(T, U)>();
    foreach (T x in a.GetAll()) {
      foreach (U y in b.GetAll()) {
        result.Put((x, y));
      }
    }
    return result;
  }

  public static PowerSet<T> Intersection<T>(List<PowerSet<T>> s) {
    List<PowerSet<T>> sorted = s.OrderBy(x => x.Size()).ToList();
    PowerSet<T> result = new PowerSet<T>();
    foreach (T x in sorted[0].GetAll()) {
      bool keep = true;
      for (int i = 1; i < sorted.Count; ++i) {
        if (!sorted[i].Get(x)) {
          keep = false;
          break;
        }
      }
      if (keep) {
        Console.WriteLine(x);
        result.Put(x);
      }
    }
    return result;
  }
}


public class Bag<T> {
  private class Entry : IEquatable<Entry> {
    public T value;
    public int count;

    public Entry(T value) {
      this.value = value;
      count = 1;
    }

    public bool Equals(Entry? other) {
      return other != null &&
          EqualityComparer<T>.Default.Equals(value, other.value);
    }

    public override bool Equals(object? obj) {
      return obj is Entry other && Equals(other);
    }

    public override int GetHashCode() {
      return value is null ? 0 : EqualityComparer<T>.Default.GetHashCode(value);
    }
  }

  private HashTable<Entry> hash_table;
  private int count_;

  public Bag() {
    hash_table = new HashTable<Entry>(x => x.GetHashCode());
    count_ = 0;
  }

  public int Size() {
    return count_;
  }

  public void Put(T value) {
    Entry entry = new Entry(value);
    int? index = hash_table.Find(entry);
    ++count_;
    if (index != null) {
      ++hash_table.Get(index.Value).count;
      return;
    }
    hash_table.Put(entry);
  }

  public bool Get(T value) {
    return hash_table.Find(new Entry(value)) != null;
  }

  public bool Remove(T value) {
    Entry entry = new Entry(value);
    int? index = hash_table.Find(entry);
    if (index == null) {
      return false;
    }
    Entry existing = hash_table.Get(index.Value);
    --count_;
    if (--existing.count == 0) {
      return hash_table.Remove(existing);
    }
    return true;
  }

  public List<(T value, int count)> GetAll() {
    return hash_table.GetAll().Select(x => (x.value, x.count)).ToList();
  }
}
