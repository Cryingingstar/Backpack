using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Program
    {
        static void Main()
        {
            string str = Console.ReadLine();
            ParenthesesMatchCheck.Run(str);

            List<int> nums1 = Console.ReadLine().Split().Select(int.Parse).ToList();
            List<int> nums2 = Console.ReadLine().Split().Select(int.Parse).ToList();
            MergeSortedArrays.Run(nums1, nums2);
        }
    }
}
