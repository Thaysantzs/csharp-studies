using System;
namespace CodeQuestion.AddTwoNumbers;


public class AddTwo
{
    public static void Main(string[] args)
    {
        var l1 = new LinkedList<int>();
        l1.AddLast(9);
        l1.AddLast(9);
        l1.AddLast(9);
        l1.AddLast(9);
        l1.AddLast(9);
        l1.AddLast(9);
        l1.AddLast(9);

        var l2 = new LinkedList<int>();
        l2.AddLast(9);
        l2.AddLast(9);
        l2.AddLast(9);
        l2.AddLast(9);

        Solution(l1.First, l2.First);
    }

    private static void Solution(LinkedListNode<int>? l1, LinkedListNode<int>? l2)
    {
        var Tail = new LinkedList<int>();
        bool overflow = false;

        while(l1 != null && l2 != null)
        {
            int number1 = l1 != null ? l1.Value : 0;
            int number2 = l2 != null ? l2.Value : 0;
            int digit = number1 + number2;

            if (overflow)
            {
                digit++;
            }

            int term = digit % 10;
            
            Tail.AddLast(term);
            l1 = l1!.Next;
            l2 = l2!.Next;

            if(digit > 9)
            {
                overflow = true;
            }
        }

        var l = l1;
        if(l1 == null)
        {
            l = l2;
        }

        while(l != null)
        {
            int number1 = l != null ? l.Value : 0;
            int number2 = l2 != null ? l2.Value : 0;
            int digit = number1 + number2;

            if (overflow)
            {
                digit++;
            }

            int term = digit % 10;

            Tail.AddLast(term);
            l = l!.Next;

            if(digit > 9)
            {
                overflow = true;
            }
        }

        if (overflow)
        {
            Tail.AddLast(1);
        }
    }
}