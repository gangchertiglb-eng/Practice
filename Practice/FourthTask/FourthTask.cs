using System;
using System.Collections;
using System.Collections.Generic;

namespace Practice.FourthTask
{
    internal class SmartStack<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;

        private T[] _items;
        private int _count;

        public SmartStack()
            : this(DefaultCapacity)
        {
        }

        public SmartStack(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentException(
                    "Ёмкость не может быть отрицательной.",
                    nameof(capacity));
            }

            _items = new T[capacity];
        }

        public SmartStack(IEnumerable<T> collection)
            : this()
        {
            if (collection == null)
            {
                throw new ArgumentNullException(
                    nameof(collection));
            }

            foreach (var item in collection)
            {
                Push(item);
            }
        }

        public int Count => _count;

        public int Capacity => _items.Length;

        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                var newCapacity = _items.Length == 0
                    ? DefaultCapacity
                    : _items.Length * 2;

                Array.Resize(ref _items, newCapacity);
            }

            _items[_count] = item;
            _count++;
        }

        public void PushRange(IEnumerable<T> collection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(
                    nameof(collection));
            }

            foreach (var item in collection)
            {
                Push(item);
            }
        }

        public T Pop()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException(
                    "Стек пуст.");
            }

            _count--;

            var item = _items[_count];

            _items[_count] = default!;

            return item;
        }

        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException(
                    "Стек пуст.");
            }

            return _items[_count - 1];
        }

        public bool Contains(T item)
        {
            for (var i = 0; i < _count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(
                    _items[i],
                    item))
                {
                    return true;
                }
            }

            return false;
        }

        public T this[int depth]
        {
            get
            {
                if (depth < 0 || depth >= _count)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(depth),
                        "Глубина должна быть от 0 до Count - 1.");
                }

                return _items[_count - 1 - depth];
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (var i = _count - 1; i >= 0; i--)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void PrintStack()
        {
            Console.Write(
                "Стек (вершина -> основание): ");

            foreach (var item in this)
            {
                Console.Write($"{item} ");
            }

            Console.WriteLine(
                $"(Count: {Count}, Capacity: {Capacity})");
        }
    }

    internal class FourthTask
    {
        public static void Main()
        {
            Console.WriteLine(
                "Тестирование SmartStack<T>\n");

            Console.WriteLine(
                "1. Создание стека с ёмкостью по умолчанию:");

            var stack1 = new SmartStack<int>();

            stack1.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "2. Создание стека с ёмкостью 3:");

            var stack2 = new SmartStack<string>(3);

            stack2.Push("Первый");
            stack2.Push("Второй");
            stack2.Push("Третий");

            stack2.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "3. Создание стека из коллекции:");

            var numbers = new[] { 10, 20, 30, 40 };

            var stack3 = new SmartStack<int>(numbers);

            stack3.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "4. Метод Push и автоматическое расширение:");

            var stack4 = new SmartStack<int>(2);

            stack4.Push(1);
            stack4.Push(2);

            stack4.PrintStack();

            stack4.Push(3);
            stack4.Push(4);

            stack4.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "5. Метод PushRange:");

            var stack5 = new SmartStack<string>();

            stack5.Push("A");
            stack5.Push("B");

            stack5.PrintStack();

            var range = new[] { "C", "D", "E" };

            stack5.PushRange(range);

            stack5.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "6. Метод Pop:");

            var stack6 = new SmartStack<int>();

            stack6.Push(100);
            stack6.Push(200);
            stack6.Push(300);

            stack6.PrintStack();

            var popped = stack6.Pop();

            Console.WriteLine(
                $"Извлечено: {popped}");

            stack6.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "7. Метод Peek:");

            var stack7 = new SmartStack<int>();

            stack7.Push(10);
            stack7.Push(20);

            var peeked = stack7.Peek();

            Console.WriteLine(
                $"Вершина: {peeked}");

            stack7.PrintStack();

            Console.WriteLine();

            Console.WriteLine(
                "8. Метод Contains:");

            var stack8 = new SmartStack<int>();

            stack8.Push(5);
            stack8.Push(10);
            stack8.Push(15);

            stack8.PrintStack();

            Console.WriteLine(
                $"Содержит 10: {stack8.Contains(10)}");

            Console.WriteLine(
                $"Содержит 99: {stack8.Contains(99)}");

            Console.WriteLine();

            Console.WriteLine(
                "9-10. Свойства Count и Capacity:");

            var stack9 = new SmartStack<string>(10);

            stack9.Push("A");
            stack9.Push("B");

            Console.WriteLine(
                $"Count: {stack9.Count}");

            Console.WriteLine(
                $"Capacity: {stack9.Capacity}");

            Console.WriteLine();

            Console.WriteLine(
                "11. Итерация от вершины к основанию:");

            var stack10 = new SmartStack<int>();

            stack10.Push(1);
            stack10.Push(2);
            stack10.Push(3);
            stack10.Push(4);
            stack10.Push(5);

            Console.Write("Элементы: ");

            foreach (var item in stack10)
            {
                Console.Write($"{item} ");
            }

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("12. Индексатор:");

            var stack11 = new SmartStack<string>();

            stack11.Push("Основание");
            stack11.Push("Середина");
            stack11.Push("Вершина");

            stack11.PrintStack();

            Console.WriteLine(
                $"stack11[0]: {stack11[0]}");

            Console.WriteLine(
                $"stack11[1]: {stack11[1]}");

            Console.WriteLine(
                $"stack11[2]: {stack11[2]}");

            Console.WriteLine();
            Console.WriteLine(
                "Попытка доступа к неверному индексу:");

            try
            {
                Console.WriteLine(stack11[5]);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine(
                    $"Ошибка: {exception.Message}");
            }

            Console.WriteLine();
            Console.WriteLine(
                "Попытка Pop из пустого стека:");

            var emptyStack = new SmartStack<int>();

            try
            {
                emptyStack.Pop();
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(
                    $"Ошибка: {exception.Message}");
            }
        }
    }
}