using System;
using System.Collections.Generic;
using System.Text;

namespace ForEachTuto
{
    public class NoEnumerable
    {
        public EnumCurrent GetEnumerator()
        {
            return new EnumCurrent();
        }
    }

    public class EnumCurrent
    {
        public int Current { get; private set; } = 0;
        const int Limit = 5;

        public bool MoveNext()
        {
            if (Current < Limit)
                Current++;
            else
                return false;
            return true;
        }
    }
}




