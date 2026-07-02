using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delhivery.Data.Exceptions
{
    public class DuplicateAwbException : Exception
    {
        public DuplicateAwbException()
            : base("AWB Number already exists.")
        {
        }

        public DuplicateAwbException(string message)
            : base(message)
        {
        }
    }
}
