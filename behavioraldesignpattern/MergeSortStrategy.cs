using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace behavioraldesignpattern
{
    internal class MergeSortStrategy : ISortingStrategy
    {
        public void Sort(int[] array)
        {
            Console.WriteLine("Sorting using Merge Sort");
        }
    }
}
