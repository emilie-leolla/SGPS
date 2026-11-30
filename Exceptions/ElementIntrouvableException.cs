using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGPS.Exceptions
{
    public class ElementIntrouvableException : SGPSException
    {
        public ElementIntrouvableException(string message) : base(message)
        {
        }
    }
}


