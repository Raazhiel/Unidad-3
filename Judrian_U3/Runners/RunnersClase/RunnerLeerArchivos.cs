using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U3.Utilidades;

namespace Judrian_U3.Runners.RunnersClase
{
    public class RunnerLeerArchivos
    {
        public RunnerLeerArchivos()
        {

            LeerArchivos.Leer();

            LeerArchivos archivo;
            archivo = new LeerArchivos();
            //archivo.Leer();
            archivo.LeerV2();


        }
    }
}
