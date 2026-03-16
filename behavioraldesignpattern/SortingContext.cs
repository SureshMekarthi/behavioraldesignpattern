using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace behavioraldesignpattern
{

        public class SortingContext
        {
            private ISortingStrategy sortingStrategy;

            public SortingContext(ISortingStrategy sortingStrategy)
            {
                this.sortingStrategy = sortingStrategy;
            }

            public void SetSortingStrategy(ISortingStrategy sortingStrategy)
            {
                this.sortingStrategy = sortingStrategy;
            }

            public void PerformSort(int[] array)
            {
                sortingStrategy.Sort(array);
            }
        }
    }

