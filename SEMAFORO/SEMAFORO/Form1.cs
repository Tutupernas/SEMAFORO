using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SEMAFORO
{
    public partial class Form1 : Form
    {
        private Semaforo controleTransito;
        const int ENDERECO_PORTA = 888; // Confirme se sua porta é 888 (LPT1) ou 0x378

        public Form1()
        {
            InitializeComponent();
            controleTransito = new Semaforo();
            AtualizarVisual(); // Já vai começar R1 Verde / R2 Vermelho
        }

        private void AtualizarVisual()
        {
            // Envia para a porta
            try { Paralela.EnviarSinal(ENDERECO_PORTA, controleTransito.getEstado()); } catch { }

            // Debug texto
            lblByteDebug.Text = "Valor Decimal: " + controleTransito.getEstado().ToString();

            // Atualiza cores RUA 1
            int e1 = controleTransito.getEstado(1);
            picR1_Vm.BackColor = (e1 == 1) ? Color.Red : Color.Gray;
            picR1_Am.BackColor = (e1 == 2) ? Color.Yellow : Color.Gray;
            picR1_Vd.BackColor = (e1 == 3) ? Color.Lime : Color.Gray;

            // Atualiza cores RUA 2
            int e2 = controleTransito.getEstado(2);
            picR2_Vm.BackColor = (e2 == 1) ? Color.Red : Color.Gray;
            picR2_Am.BackColor = (e2 == 2) ? Color.Yellow : Color.Gray;
            picR2_Vd.BackColor = (e2 == 3) ? Color.Lime : Color.Gray;
        }

        // ==========================================================
        // LÓGICA RUA 1 (Direita)
        // ==========================================================

        private void btnR1_Verde_Click(object sender, EventArgs e)
        {
            // Se R1 fica Verde, R2 TEM QUE ficar Vermelho
            controleTransito.setVermelho(2);
            controleTransito.setVerde(1);
            AtualizarVisual();
        }

        private void btnR1_Amarelo_Click(object sender, EventArgs e)
        {
            // Se R1 fica Amarelo, R2 continua Vermelho (Atenção antes de fechar)
            controleTransito.setVermelho(2);
            controleTransito.setAmarelo(1);
            AtualizarVisual();
        }

        private void btnR1_Vermelho_Click(object sender, EventArgs e)
        {
            // CORREÇÃO: Se eu fecho a Rua 1 (Vermelho), eu OBRIGATORIAMENTE abro a Rua 2 (Verde)
            // Isso impede que os dois fiquem vermelhos juntos.
            controleTransito.setVermelho(1);
            controleTransito.setVerde(2);
            AtualizarVisual();
        }

        // ==========================================================
        // LÓGICA RUA 2 (Esquerda)
        // ==========================================================

        private void btnR2_Verde_Click(object sender, EventArgs e)
        {
            // Se R2 fica Verde, R1 TEM QUE ficar Vermelho
            controleTransito.setVermelho(1);
            controleTransito.setVerde(2);
            AtualizarVisual();
        }

        private void btnR2_Amarelo_Click(object sender, EventArgs e)
        {
            // Se R2 fica Amarelo, R1 continua Vermelho
            controleTransito.setVermelho(1);
            controleTransito.setAmarelo(2);
            AtualizarVisual();
        }

        private void btnR2_Vermelho_Click(object sender, EventArgs e)
        {
            // CORREÇÃO: Se eu fecho a Rua 2 (Vermelho), eu OBRIGATORIAMENTE abro a Rua 1 (Verde)
            controleTransito.setVermelho(2);
            controleTransito.setVerde(1);
            AtualizarVisual();
        }
    }
}
