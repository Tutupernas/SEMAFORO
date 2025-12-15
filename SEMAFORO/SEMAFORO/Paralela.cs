using System;
using System.Runtime.InteropServices;

namespace SEMAFORO
{
    internal class Paralela
    {
        // Importando a DLL que conversa com o Hardware
        [DllImport("Inpout32.dll", EntryPoint = "Out32")]
        public static extern void EnviarSinal(int enderecoPorta, byte valorParaEscrever);
    }
}
