using System;

namespace IThubEvents
{
    class Counter
    {
        public event Action? ThresholdReached;

        public int count = 0;
        public int threshold = 5;

        public void Increment()
        {
            count++;
            Console.WriteLine("Счет: " + count);

            if (count >= threshold)
            {
                if (ThresholdReached != null)
                {
                    ThresholdReached();
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Counter counter = new Counter();

            counter.ThresholdReached += OnReached;

            while (true)
            {
                string? input = Console.ReadLine();

                if (input == "end")
                {
                    break;
                }

                counter.Increment();
            }
        }

        static void OnReached()
        {
            Console.WriteLine("Порог достигнут!");
        }
    }
}
