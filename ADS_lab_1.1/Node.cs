using System;

namespace ADS_lab_1_1
{
    class Node
    {
        public string Data; 
        public Node Next;  

        public Node(string data)
        {
            Data = data;
            Next = null;
        }
    }
}