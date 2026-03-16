using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace behavioraldesignpattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortingContext context = new SortingContext(new QuickSortStategy());
           
            context.PerformSort(new int[] {1,2,4,});

            SortingContext context2 = new SortingContext(new QuickSortStategy());

            context2.SetSortingStrategy(new BubbleSortStrategy());
            context.PerformSort(new int[] { 1, 2, 4, });
        }
    }
}
