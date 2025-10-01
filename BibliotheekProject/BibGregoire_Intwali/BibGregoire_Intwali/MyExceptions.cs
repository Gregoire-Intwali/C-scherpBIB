using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibGregoire_Intwali
{
    internal class MyExceptions: Exception
    {
        public MyExceptions(string message) : base(message)
        {
        }
    }
    internal class WrongInputException: MyExceptions 
    {
        public WrongInputException(string message) : base(message)
        {
        }
    }
    internal class EmptyException: MyExceptions
    {
        public EmptyException(string message) : base(message)
        {
        }
    }
    internal class LimitException: MyExceptions
    {
        public LimitException(string message) : base(message)
        {
        }
    }
   
}
