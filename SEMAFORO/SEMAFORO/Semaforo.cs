using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMAFORO
{
    internal class Semaforo
    {
        private byte _estado;

        public Semaforo()
        {
            // CORREÇÃO: Estado inicial "Rua 1 Verde" e "Rua 2 Vermelha"
            // Rua 1 Verde (4) + Rua 2 Vermelha (32) = 36
            this._estado = 36;
        }

        public byte getEstado()
        {
            return this._estado;
        }

        // Recupera qual luz está acesa na rua (1=Vm, 2=Am, 3=Vd)
        public int getEstado(int rua)
        {
            if (rua == 1)
            {
                if ((_estado & 1) > 0) return 1; // Vermelho
                if ((_estado & 2) > 0) return 2; // Amarelo
                if ((_estado & 4) > 0) return 3; // Verde
            }
            else if (rua == 2)
            {
                if ((_estado & 32) > 0) return 1; // Vermelho
                if ((_estado & 64) > 0) return 2; // Amarelo
                if ((_estado & 128) > 0) return 3; // Verde
            }
            return 0;
        }

        // --- MÉTODOS DE CONTROLE ---
        // A lógica de "quem fica vermelho" será controlada no Form para dar flexibilidade,
        // aqui focamos em manipular os bits corretamente.

        public void setVerde(int rua)
        {
            if (rua == 1)
            {
                _estado = (byte)(_estado & 248); // Apaga tudo da Rua 1
                _estado = (byte)(_estado | 4);   // Acende Verde R1
            }
            else
            {
                _estado = (byte)(_estado & 31);  // Apaga tudo da Rua 2
                _estado = (byte)(_estado | 128); // Acende Verde R2
            }
        }

        public void setAmarelo(int rua)
        {
            if (rua == 1)
            {
                _estado = (byte)(_estado & 248);
                _estado = (byte)(_estado | 2);   // Acende Amarelo R1
            }
            else
            {
                _estado = (byte)(_estado & 31);
                _estado = (byte)(_estado | 64);  // Acende Amarelo R2
            }
        }

        public void setVermelho(int rua)
        {
            if (rua == 1)
            {
                _estado = (byte)(_estado & 248);
                _estado = (byte)(_estado | 1);   // Acende Vermelho R1
            }
            else
            {
                _estado = (byte)(_estado & 31);
                _estado = (byte)(_estado | 32);  // Acende Vermelho R2
            }
        }
    }
}
