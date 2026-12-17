using System;

namespace build3_questions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Comprehensive Execution & Test Validation Harness
            // ==========================================

            Console.WriteLine("--- Testing build3 Methods ---");

            // 1a. Test MergeSorted
            Console.WriteLine("\n1a. Testing MergeSorted:");
            Console.WriteLine($"    (0->3->9, 1->6->7): Expected = 0->1->3->6->7->9, Actual = {MergeSorted(Arr2List(new int[] { 0, 3, 9 }), Arr2List(new int[] { 1, 6, 7 }))}");
            Console.WriteLine($"    (3->4->5, 4->7):    Expected = 3->4->4->5->7,    Actual = {MergeSorted(Arr2List(new int[] { 3, 4, 5 }), Arr2List(new int[] { 4, 7 }))}");
            Console.WriteLine($"    (11->12->13, 14->15): Expected = 11->12->13->14->15, Actual = {MergeSorted(Arr2List(new int[] { 11, 12, 13 }), Arr2List(new int[] { 14, 15 }))}");
            Console.WriteLine($"    (11->12->13, null): Expected = 11->12->13,       Actual = {MergeSorted(Arr2List(new int[] { 11, 12, 13 }), null)}");
            Console.WriteLine($"    (null, null):       Expected = (empty),          Actual = {MergeSorted(null, null)}");

            // 1b. Test RemoveDups
            Console.WriteLine("\n1b. Testing RemoveDups:");
            Console.WriteLine($"    (0->3->9):           Expected = 0->3->9,     Actual = {RemoveDups(Arr2List(new int[] { 0, 3, 9 }))}");
            Console.WriteLine($"    (11->12->12->13):    Expected = 11->12->13,  Actual = {RemoveDups(Arr2List(new int[] { 11, 12, 12, 13 }))}");
            Console.WriteLine($"    (3->4->4->5->5->7):  Expected = 3->4->5->7,  Actual = {RemoveDups(Arr2List(new int[] { 3, 4, 4, 5, 5, 7 }))}");
            Console.WriteLine($"    (null):              Expected = (empty),     Actual = {RemoveDups(null)}");

            // 2. Test Ascending
            Console.WriteLine("\n2. Testing Ascending:");
            Console.WriteLine($"   (1->3->-2->-4->12->14->15->15->22): Expected = 2->4->2, Actual = {Ascending(Arr2List(new int[] { 1, 3, -2, -4, 12, 14, 15, 15, 22 }))}");
            Console.WriteLine($"   (5->4->3->2):     Expected = (empty), Actual = {Ascending(Arr2List(new int[] { 5, 4, 3, 2 }))}");
            Console.WriteLine($"   (10):             Expected = (empty), Actual = {Ascending(Arr2List(new int[] { 10 }))}");
            Console.WriteLine($"   (null):           Expected = (empty), Actual = {Ascending(null)}");
            Console.WriteLine($"   (1->2->3->0):     Expected = 3,       Actual = {Ascending(Arr2List(new int[] { 1, 2, 3, 0 }))}");
            Console.WriteLine($"   (5->1->2->3->4):  Expected = 4,       Actual = {Ascending(Arr2List(new int[] { 5, 1, 2, 3, 4 }))}");
        }

        // Unified Array to List
        public static Node<T> Arr2List<T>(T[] arr)
        {
            if (arr == null || arr.Length == 0) return null;

            Node<T> head = new Node<T>(arr[0]);
            Node<T> last = head;

            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<T>(arr[i]));
                last = last.GetNext();
            }

            return head;
        }

        // 1a
        // Receives two lists of integers sorted in strictly ascending order (each list has distinct values,
        // though the same value may appear in both lists). Returns a new list sorted in non-decreasing order
        // containing all values from both lists (duplicates kept).
        // param1 : Node<int> (l1)
        // param2 : Node<int> (l2)
        // return : Node<int>
        // examples:
        //   l1: ->0->3->9,    l2: ->1->6->7   => ->0->1->3->6->7->9
        //   l1: ->3->4->5,    l2: ->4->7      => ->3->4->4->5->7
        //   l1: ->11->12->13, l2: ->14->15    => ->11->12->13->14->15
        //   l1: ->11->12->13, l2: null        => ->11->12->13
        //   l1: null,         l2: null        => null
        public static Node<int> MergeSorted(Node<int> l1, Node<int> l2)
        {
            return null;
        }

        // 1b
        // Receives a list of integers sorted in non-decreasing order that may contain consecutive duplicate pairs.
        // Returns a new list with those duplicates removed.
        // param : Node<int> (l)
        // return : Node<int>
        // examples:
        //   l: ->0->3->9         => ->0->3->9
        //   l: ->11->12->12->13  => ->11->12->13
        //   l: ->3->4->4->5->5->7 => ->3->4->5->7
        //   l: null              => null
        public static Node<int> RemoveDups(Node<int> l)
        {
            return null;
        }

        // 2
        // An "ascending run" is a consecutive sequence of values where each is strictly greater than the previous.
        // The minimum length of an ascending run is 2.
        // Returns a new list containing the lengths of all ascending runs in l, in order.
        // Returns null if l is empty, has only 1 element, or contains no ascending runs.
        // param : Node<int> (l)
        // return : Node<int>
        // examples:
        //   l: ->1->3->-2->-4->12->14->15->15->22 => ->2->4->2
        //   l: ->5->4->3->2                       => null (no ascending runs)
        //   l: ->10                               => null (single element)
        //   l: null                               => null (empty list)
        //   l: ->1->2->3->0                       => ->3  (starts with run)
        //   l: ->5->1->2->3->4                    => ->4  (ends with run)
        public static Node<int> Ascending(Node<int> l)
        {
            return null;
        }
    }
}