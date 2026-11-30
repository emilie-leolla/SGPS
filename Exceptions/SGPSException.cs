using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGPS.Exceptions
{
    // Classe de base pour toutes les exceptions personnalisées du projet
    public class SGPSException : Exception
    {
        // Constructeur qui transmet le message à la classe Exception
        public SGPSException(string message) : base(message)
        {
        }
    }
}

