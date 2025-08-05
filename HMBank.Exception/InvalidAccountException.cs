using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMBank.Exception
{
    public class InvalidAccountException : ApplicationException
    {
        public InvalidAccountException(string message) : base(message) { }
    }
}
