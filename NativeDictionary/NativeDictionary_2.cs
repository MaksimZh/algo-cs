// Рефлексия
//
// 9. Слияние двух упорядоченных списков в один.
// Слияние отсортированных последовательностей - классика. Особенно хорошо, что
// на каждом шаге достаточно головы списка, и произвольный доступ не нужен.
//
// 10. Проверка наличия заданного упорядоченного под-списка в текущем списке.
// Моё решение использовало линейный поиск по скип-листам, для этого пришлось
// построить граф-сетку из элементов, где каждая следующая строка связана с
// элементами предыдущей хотя бы через один, но не более чем через 2.
// В последней строке стоит один центральный элемент. Если число меньше - идём
// на уровень вниз перед ним, если больше - за ним. Поиск линейный вперёд и вниз,
// но работает как бинарный, потому что идёт по скип-листам.
// Чего мне не хватило - раннего выхода, если хвост подсписка длиннее хвоста
// списка.
//
// 11. Ищем наиболее часто встречающееся значение в списке.
// Да, именно так, я и сделал: один проход, два состояния (значение и количество).
//
// 12. Индекс заданного элемента в списке за O(log N).
// Вот тут со скип-листами возникли сложности. Чтобы знать индекс элемента,
// я добавил к каждому узлу расстояние до предыдущего узла. В итоге, на самом
// верхнем уровне в виртуальном концевом узле хранилась длина списка + 1.
// На каждом уровне сумма расстояний до каждого элемента включительно даёт его
// индекс + 1. При линейном поиске вперёд и вниз мы накапливаем эту сумму, и
// получаем индекс искомого элемента за O(log N).
//
// Пример, где S - sentinel node - один и тот же, замыкающий список в кольцо,
// а числа в скобках - расстояния до предыдущих узлов:
// S1 1(1) 2(1) 3(1) 4(1) 5(1) 6(1) 7(1) 8(1) S1(1)
// S2      2(2)      4(2)      6(2)           S2(3)
// S3                4(4)                     S3(5)
// S4                                         S4(9)
//
// Конечно, балансировать этот список при вставке-удалении - то ещё развлечение,
// почти как у красно-чёрных деревьев.
//

namespace AlgorithmsDataStructures;

class Node<T> {
  public T value;
  public Node<T> prev;
  public Node<T> next;
  public Node<T> parent;
  public Node<T> child;

  public Node(T value_) {
    value = value_;
  }
}

class Sentinel<T> : Node<T> {
  public Sentinel() : base(default(T)) {}
}

class OrdList<T> {

  private Func<T, T, int> compare_;
  private Node<T> top_;
  private Node<T> bottom_;

  // compare(x, y) = sign(x - y)
  public OrdList(Func<T, T, int> compare) {
    compare_ = compare;
    bottom_ = new Sentinel<T>();
    bottom_.prev = bottom_;
    bottom_.next = bottom_;
    top_ = bottom_;
  }

  public void Put(T val) {
    Node<T> prev = FindPosition(val, top_);
    if (compare_(val, prev.next.value) == 0) {
      prev.next.value = val;
      return;
    }
    InsertNode(prev, new Node<T>(val));
  }

  public Node<T> Find(T val) {
    Node<T> prev = FindPosition(val, top_);
    if (prev.next is Sentinel<T> ||
        compare_(val, prev.next.value) != 0) {
      return null;
    }
    return prev.next;
  }

  // O(log N) search in skip-list hierarchy
  private Node<T> FindPosition(T val, Node<T> start) {
    Node<T> current = start;
    for (;
         !(current.next is Sentinel<T>) &&
           compare_(val, current.next.value) > 0;
         current = current.next) {}
    if (current.child == null) {
      return current;
    }
    return FindPosition(val, current.child);
  }

  // O(log N) due to possible skip-list rebalancing
  private void InsertNode(Node<T> prev, Node<T> node) {
    node.next = prev.next;
    prev.next.prev = node;
    prev.next = node;
    node.prev = prev;
    BalanceNode(node);
  }

  private void BalanceNode(Node<T> node) {
    Node<T> left = node.prev;
    int left_count = 0;
    for (;
         left.parent == null && !(left is Sentinel<T>);
         left = left.prev) {
      ++left_count;
    }
    int right_count = 0;
    Node<T> right = node.next;
    for (;
         right.parent == null && !(right is Sentinel<T>);
         right = right.next) {
      ++right_count;
    }
    if (left.parent == null && left == right) {
      left.parent = new Sentinel<T>();
      left.parent.child = left;
      left.parent.next = left.parent;
      left.parent.prev = left.parent;
      top_ = left.parent;
      return;
    }
    if (left_count + right_count < 2) {
      return;
    }
    Node<T> mid = left.next.next;
    mid.parent = new Node<T>(mid.value);
    mid.parent.child = mid;
    InsertNode(left.parent, mid.parent);
  }
}

// 5.*
public class OrdListDictionary<T> {

  private OrdList<(string, T)> list_;

  public OrdListDictionary() {
    list_ = new OrdList<(string, T)>((left, right) =>
      string.CompareOrdinal(left.Item1, right.Item1));
  }

  // O(log N) - Find
  public bool IsKey(string key) {
    return list_.Find((key, default(T))) != null;
  }

  // O(log N) - Find + Rebalance
  public void Put(string key, T value) {
    list_.Put((key, value));
  }

  // O(log N) - Find
  public T Get(string key)
  {
    Node<(string, T)> node = list_.Find((key, default(T)));
    if (node == null) {
      return default(T);
    }
    return node.value.Item2;
  }
}

// 6.*
public class BitMaskDictionary<T> {

  private int mask_;
  private T[] slots_;
  // T? will not work: the generics in C# are not generic enough
  private bool[] flags_;

  public BitMaskDictionary(int mask_size) {
    if (mask_size < 1 || mask_size > 16) {
      throw new InvalidDataException("Unsupported or invalid mask size");
    }
    int size = 1 << mask_size;
    mask_ = size - 1;
    slots_ = new T[size];
    flags_ = new bool[size];
    for (int i = 0; i < size; ++i) {
      flags_[i] = false;
    }
  }

  public bool IsKey(int key) {
    return flags_[key];
  }

  public void Put(int key, T value) {
    slots_[key] = value;
    flags_[key] = true;
  }

  public T Get(int key) {
    return flags_[key] ? slots_[key] : default(T);
  }
}

