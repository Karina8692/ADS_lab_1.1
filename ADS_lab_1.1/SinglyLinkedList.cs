using System;

namespace ADS_lab_1_1
{
    class SinglyLinkedList
    {
        private Node head; 

        public SinglyLinkedList()
        {
            head = null;
        }

        public bool IsEmpty()
        {
            return head == null; 
        }

        public bool Add(string item)
        {
            if (!int.TryParse(item, out int val) || val < -10 || val > 10)
            {
                Console.WriteLine($"Помилка: '{item}' не є цілим числом від -10 до 10.");
                return false;
            }

            Node newNode = new Node(item);

            if (IsEmpty())
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            return true;
        }

        public string Remove()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Помилка: Список порожній, видаляти нічого!");
            }

            string removedData = head.Data;
            head = head.Next; 

            return removedData;
        }

        public void Print()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            Console.Write("Вміст списку: ");
            Node current = head;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }
}