using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class MergeSortedArrays
    {
        public static List<int> Run(List<int> nums1, List<int> nums2)
        {
            for(int i = 0, j = 0; i < nums1.Count || j < nums2.Count;)
            {
                if(i >= nums1.Count)
                {
                    nums1.Add(nums2[j]);
                    ++j;
                }
                else if(j >= nums2.Count)
                {
                    break;
                }
                else
                {
                    if (nums1[i] < nums2[j])
                    {
                        ++i;
                    }
                    else if(nums1[i] > nums2[j])
                    {
                        nums1.Insert(i, nums2[j]);
                        ++j;
                        ++i;
                    }
                    else
                    {
                        ++j;
                        ++i;
                    }
                }
            }
            return nums1;
        }
    }
}
