using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGPS.Exceptions
{
    // Exception déclenchée lorsqu'une donnée fournie est invalide
    public class DonneeInvalideException : SGPSException
    {
        public DonneeInvalideException(string message) : base(message)
        {
        }
    }
}
