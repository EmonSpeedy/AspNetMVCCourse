using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEssential
{
    internal class TupleExample
    {
        public (string name, int age, bool ismarried) getInfo()
        {
            return ("Abdul Mannan", 45, true);
        }
    }
}
