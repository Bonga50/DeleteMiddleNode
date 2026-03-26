using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace DeleteMiddleNode
{
    internal class DeleteMiddleSolution
    {
        public ListNode DeleteMiddle(ListNode head)
        {
            int n = DILF(head, 1);
            if (n == 1)
            {
                return null;
            }
            return head;
        }
        public int DILF(ListNode current,int n)
        {
            if (current==null)
            {
                return n - 1;
            }

            int x = DILF(current.next, n+1);

            if ((x/2 = n) == n )
            {
                current.next = current.next.next;
            }
            return x;
        }

    }

    
  public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
}
