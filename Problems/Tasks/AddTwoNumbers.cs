using System.Xml;

namespace SumTwo;

public class AddTwoNumbers
{
    // public static ListNode Run(ListNode l1, ListNode l2) 
    // {   
    //     List<int> ints1 = [];
    //     do
    //     {
    //         ints1.Add(l1.val);
    //         l1 = l1.next;
    //     }
    //     while(l1 != null);

    //     List<int> ints2 = [];
    //     do
    //     {
    //         ints2.Add(l2.val);
    //         l2 = l2.next;           
    //     }
    //     while(l2 != null);

    //     // sum
    //     var count = Math.Max(ints1.Count, ints2.Count);
    //     List<int> ints = [];

    //     int nextValue = 0;
    //     for (var i = 0; i < count; i++)
    //     {
    //         var value = nextValue + ints1.ElementAtOrDefault(i) + ints2.ElementAtOrDefault(i);
    //         if (value > 9)
    //         {
    //             nextValue = value / 10;
    //             value %= 10;
    //         }
    //         else nextValue = 0;

    //         ints.Add(value);
    //     }

    //     if (nextValue > 0)
    //     {
    //         ints.Add(nextValue);
    //     }

    //     ListNode node = null;
    //     for (int i = ints.Count - 1; i>= 0; i-- )
    //     {
    //         node = new ListNode(ints[i], node);
    //     }

    //     return node ?? new();
    // }

    public static ListNode Run(ListNode l1, ListNode l2)
    {
        return Run(l1, l2, carry:0);
    }

    public static ListNode Run(ListNode l1, ListNode l2, int carry) 
    {
        if(l1 == null && l2 == null && carry == 0) return null;

        int total = (l1 != null ? l1.val : 0) + (l2 != null ? l2.val : 0) + carry;
        carry = total / 10;
        return new ListNode(total % 10,  Run(l1?.next, l2?.next, carry));
    }
}


// Definition for singly-linked list.
public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int val=0, ListNode next=null) {
        this.val = val;
        this.next = next;
    }
}
