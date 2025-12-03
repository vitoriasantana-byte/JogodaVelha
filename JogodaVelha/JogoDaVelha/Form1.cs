using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace JogoDaVelha
{
    public partial class Form1 : Form
    {
        // Estado do jogo
        private char currentSymbol; // 'X' ou 'O'
        private bool firstPlayerIsX = true; // jogador1 é X?
        private int roundCount = 0;

        // Placar
        private int scorePlayer1 = 0;
        private int scorePlayer2 = 0;
        private int draws = 0;

        public Form1()
        {
            InitializeComponent();
            // opcional: ligar eventos programaticamente caso não estejam ligados no Designer
            // (Se já estiverem ligados no Designer, estas linhas não fazem mal)
            this.Load += Form1_Load;

            // Se quiser, pode ligar os botões do tabuleiro aqui (caso não tenha ligado no Designer)
            btn1.Click += btn_Click;
            btn2.Click += btn_Click;
            btn3.Click += btn_Click;
            btn4.Click += btn_Click;
            btn5.Click += btn_Click;
            btn6.Click += btn_Click;
            btn7.Click += btn_Click;
            btn8.Click += btn_Click;
            btn9.Click += btn_Click;

            btnIniciar.Click += btnIniciar_Click;
            btnReiniciar.Click += btnReiniciar_Click;
            btnSair.Click += btnSair_Click;
        }

        private void InicializarEstado()
        {
            // Desativa tabuleiro até clicar Iniciar
            EnableBoard(false);

            // Inicializa placares (mantém valores se já houveram partidas)
            lblPlacar1.Text = scorePlayer1.ToString();
            lblPlacar2.Text = scorePlayer2.ToString();
            lblEmpates.Text = draws.ToString();

            // Padrão: selecionar X se existir rbX
            if (rbX != null) rbX.Checked = true;

            // Define símbolo inicial conforme seleção
            firstPlayerIsX = (rbX != null && rbX.Checked);
            currentSymbol = firstPlayerIsX ? 'X' : 'O';
        }

        private void EnableBoard(bool enable)
        {
            btn1.Enabled = enable;
            btn2.Enabled = enable;
            btn3.Enabled = enable;
            btn4.Enabled = enable;
            btn5.Enabled = enable;
            btn6.Enabled = enable;
            btn7.Enabled = enable;
            btn8.Enabled = enable;
            btn9.Enabled = enable;
        }

        private void ResetBoard()
        {
            Button[] buttons = {
                btn1, btn2, btn3,
                btn4, btn5, btn6,
                btn7, btn8, btn9
            };
            foreach (Button b in buttons)
            {
                b.Text = "";
                b.Enabled = true;
            }
            roundCount = 0;
            // atualiza quem começa conforme radio buttons
            firstPlayerIsX = rbX.Checked;
            currentSymbol = firstPlayerIsX ? 'X' : 'O';
        }

        // Evento comum dos 9 botões do tabuleiro
        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (!string.IsNullOrEmpty(btn.Text)) return; // já preenchido

            btn.Text = currentSymbol.ToString();
            roundCount++;

            if (VerificarVencedor())
            {
                MessageBox.Show($"Vitória do {currentSymbol}!", "Fim de Partida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarPlacar(currentSymbol);
                EnableBoard(false);
            }
            else if (roundCount == 9)
            {
                draws++;
                lblEmpates.Text = draws.ToString();
                MessageBox.Show("Empate!", "Fim de Partida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EnableBoard(false);
            }
            else
            {
                currentSymbol = (currentSymbol == 'X') ? 'O' : 'X';
            }
        }

        private bool VerificarVencedor()
        {
            string a1 = btn1.Text;
            string a2 = btn2.Text;
            string a3 = btn3.Text;
            string b1 = btn4.Text;
            string b2 = btn5.Text;
            string b3 = btn6.Text;
            string c1 = btn7.Text;
            string c2 = btn8.Text;
            string c3 = btn9.Text;

            // Linhas
            if (!string.IsNullOrEmpty(a1) && a1 == a2 && a2 == a3) return true;
            if (!string.IsNullOrEmpty(b1) && b1 == b2 && b2 == b3) return true;
            if (!string.IsNullOrEmpty(c1) && c1 == c2 && c2 == c3) return true;

            // Colunas
            if (!string.IsNullOrEmpty(a1) && a1 == b1 && b1 == c1) return true;
            if (!string.IsNullOrEmpty(a2) && a2 == b2 && b2 == c2) return true;
            if (!string.IsNullOrEmpty(a3) && a3 == b3 && b3 == c3) return true;

            // Diagonais
            if (!string.IsNullOrEmpty(a1) && a1 == b2 && b2 == c3) return true;
            if (!string.IsNullOrEmpty(a3) && a3 == b2 && b2 == c1) return true;

            return false;
        }

        private void AtualizarPlacar(char vencedor)
        {
            // Se firstPlayerIsX == true => jogador1 = X, jogador2 = O
            if (vencedor == 'X')
            {
                if (firstPlayerIsX)
                {
                    scorePlayer1++;
                    lblPlacar1.Text = scorePlayer1.ToString();
                }
                else
                {
                    scorePlayer2++;
                    lblPlacar2.Text = scorePlayer2.ToString();
                }
            }
            else // vencedor == 'O'
            {
                if (firstPlayerIsX)
                {
                    scorePlayer2++;
                    lblPlacar2.Text = scorePlayer2.ToString();
                }
                else
                {
                    scorePlayer1++;
                    lblPlacar1.Text = scorePlayer1.ToString();
                }
            }
        }

        // btnIniciar: valida nomes, define quem começa e habilita tabuleiro
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtJogador1.Text))
                txtJogador1.Text = "Jogador 1";
            if (string.IsNullOrWhiteSpace(txtJogador2.Text))
                txtJogador2.Text = "Jogador 2";

            firstPlayerIsX = rbX.Checked;
            currentSymbol = firstPlayerIsX ? 'X' : 'O';

            ResetBoard();
            EnableBoard(true);

            lblPlacar1.Text = scorePlayer1.ToString();
            lblPlacar2.Text = scorePlayer2.ToString();
            lblEmpates.Text = draws.ToString();
        }

        // btnReiniciar: limpa tabuleiro (mantém placar)
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ResetBoard();
            EnableBoard(true);
        }

        // btnSair
        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ------------------------------
        // Métodos que o Designer já tinha (mantive para não gerar erro)
        // ------------------------------

        private void Form1_Load(object sender, EventArgs e)
        {
            // Garantir estado inicial
            InicializarEstado();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            // deixei vazio de propósito (Designer referencia este handler)
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            // vazio (Designer referencia este handler) - se não usa BackgroundWorker, pode remover a ligação no Designer
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // vazio (Designer referencia este handler). Se este TextBox foi renomeado, esse handler pode não ser chamado.
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // vazio (Designer referencia este handler)
        }

        private void btn1_Click(object sender, EventArgs e)
        {

        }


        private void btnSair_Click_1(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show(
                "Deseja realmente sair do jogo?",
                "Confirmar saída",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtJogador2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtJogador1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEmpates_Click(object sender, EventArgs e)
        {

        }
    }
}


