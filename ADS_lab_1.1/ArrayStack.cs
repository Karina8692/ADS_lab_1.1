using System;

namespace ADS_lab_1_1
{
    class ArrayStack
    {
        private double[] items; 
        private int count;     
        private int top;      

        public ArrayStack(int capacity)
        {
            items = new double[capacity];
            count = 0;
            top = -1;
        }

        public bool IsFull()
        {
            return count == items.Length;
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public bool Push(double item)
        {
            if (IsFull())
            {
                return false; 
            }

            top++;
            items[top] = item;
            count++;
            return true; 
        }

        public double Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Помилка: Стек порожній!");
            }

            double poppedItem = items[top];
            top--;
            count--;
            return poppedItem;
        }

        public void Print()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Стек порожній.");
                return;
            }
            Console.Write("Стек (від вершини до дна): ");
            for (int i = top; i >= 0; i--)
            {
                Console.Write(items[i] + " ");
            }
            Console.WriteLine();
        }
    }
}