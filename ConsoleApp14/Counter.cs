using System.Collections;

namespace ConsoleApp14
{
    public class Counter : IEnumerator<int>
    {
        private int currentNumber = 0;
        private int upperLimit = 5;
        // Текущия елемент - това е бонбонът, който държим в ръка
        public int Current => currentNumber;
        // Стар метод за съвместимост
        object IEnumerator.Current => currentNumber;
        // Преминава към следващия елемент - взимаме следващия бонбон
        public bool MoveNext()
        {
            if (currentNumber < upperLimit)
            {
                currentNumber++;
                return true; // Успешно преминахме към следващ елемент
            }
            return false; // Няма повече елементи - торбата е празна
        }
        // Връща брояча в начална позиция - слагаме всички бонбони обратно
        public void Reset()
        {
            currentNumber = 0;
        }
        // Почистване на ресурси
        public void Dispose()
        {
            // В този пример нямаме ресурси за почистване
            // Но ако имахме отворени файлове или връзки, щяхме да ги затворим тук
        }
    }
}
