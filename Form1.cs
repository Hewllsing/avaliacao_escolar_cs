using System.Windows.Forms;

namespace AvaliacaoEscolar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // Inicializa todos os componentes criados pelo Designer (construtor)
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Evento executado quando o formulário é carregado
        }

        private void criaGridToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // -------------------------------------------------
            // Cria o DataGridView e TODAS as colunas do sistema
            // -------------------------------------------------

            dgv = new DataGridView();

            // Criando as colunas
            colN = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colFreguesia = new DataGridViewTextBoxColumn();
            colAno = new DataGridViewTextBoxColumn();
            colSexo = new DataGridViewTextBoxColumn();
            colPOR = new DataGridViewTextBoxColumn();
            colING = new DataGridViewTextBoxColumn();
            colFIL = new DataGridViewTextBoxColumn();
            colMAT = new DataGridViewTextBoxColumn();
            colFIS = new DataGridViewTextBoxColumn();
            colQUI = new DataGridViewTextBoxColumn();
            colGEO = new DataGridViewTextBoxColumn();
            colHIS = new DataGridViewTextBoxColumn();
            colEF = new DataGridViewTextBoxColumn();
            colMOR = new DataGridViewTextBoxColumn();
            colMedia = new DataGridViewTextBoxColumn();
            colNegativas = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            // Configurações do DataGridView
            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Adiciona todas as colunas criadas
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                colN, colNome, colFreguesia, colAno, colSexo,
                colPOR, colING, colFIL, colMAT, colFIS, colQUI, colGEO, colHIS,
                colEF, colMOR, colMedia, colNegativas, colEstado
            });

            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 30);
            dgv.Name = "dgv";
            dgv.Size = new Size(1188, 646);

            // Configuração individual de cada coluna
            colN.HeaderText = "N:"; colN.Width = 100;
            colNome.HeaderText = "Nome"; colNome.Width = 100;
            colFreguesia.HeaderText = "Freguesia"; colFreguesia.Width = 100;
            colAno.HeaderText = "Ano"; colAno.Width = 100;
            colSexo.HeaderText = "Sexo"; colSexo.Width = 100;

            colPOR.HeaderText = "POR"; colPOR.Width = 100;
            colING.HeaderText = "ING"; colING.Width = 100;
            colFIL.HeaderText = "FIL"; colFIL.Width = 100;
            colMAT.HeaderText = "MAT"; colMAT.Width = 100;
            colFIS.HeaderText = "FÍS"; colFIS.Width = 100;
            colQUI.HeaderText = "QUI"; colQUI.Width = 100;
            colGEO.HeaderText = "GEO"; colGEO.Width = 100;
            colHIS.HeaderText = "HIS"; colHIS.Width = 100;
            colEF.HeaderText = "EF"; colEF.Width = 100;
            colMOR.HeaderText = "MOR"; colMOR.Width = 100;

            colMedia.HeaderText = "Média"; colMedia.Width = 100;
            colNegativas.HeaderText = "Negativas"; colNegativas.Width = 100;
            colEstado.HeaderText = "Estado"; colEstado.Width = 100;

            // Finalização da montagem do formulário
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1183, 580);
            Controls.Add(dgv);
            Text = "Form1";

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        private void colunasDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------
            // Cria somente as colunas de identificação do aluno
            // -----------------------------------------------------

            dgv = new DataGridView();
            colN = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colFreguesia = new DataGridViewTextBoxColumn();
            colAno = new DataGridViewTextBoxColumn();
            colSexo = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 30);
            dgv.Name = "dgv";
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                colN, colNome, colFreguesia, colAno, colSexo
            });

            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 30);

            // Configuração das colunas
            colN.HeaderText = "N:"; colN.Width = 100;
            colNome.HeaderText = "Nome"; colNome.Width = 100;
            colFreguesia.HeaderText = "Freguesia"; colFreguesia.Width = 100;
            colAno.HeaderText = "Ano"; colAno.Width = 100;
            colSexo.HeaderText = "Sexo"; colSexo.Width = 100;

            // Atualiza formulário
            ClientSize = new Size(1183, 580);
            Controls.Add(dgv);

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        private void larguraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Ajuste de largura das colunas já criadas
            // ------------------------------------------------------

            colN.Width = 30;
            colNome.Width = 200;
            colFreguesia.Width = 150;
            colAno.Width = 50;
            colSexo.Width = 50;

            colPOR.Width = 40; colING.Width = 40; colFIL.Width = 40;
            colMAT.Width = 40; colFIS.Width = 40; colQUI.Width = 40;
            colGEO.Width = 40; colHIS.Width = 40; colEF.Width = 40; colMOR.Width = 40;

            colMedia.Width = 80;
            colNegativas.Width = 80;
            colEstado.Width = 100;
        }

        private void calcularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Processa as notas: tira média e conta negativas
            // ------------------------------------------------------

            Equipa formando = new Equipa();
            int qtdFormando = 20;
            int valorTotal = 0;

            // Carrega vetor auxiliar de notas
            materia[] notas = new materia[20];
            formando.InicializaArrayDeNotas(notas);

            // ------------------------------
            // Calcular média
            // ------------------------------
            for (int i = 0; i < qtdFormando; i++)
            {
                for (int col = 5; col <= 14; col++)
                    valorTotal += Convert.ToInt32(dgv.Rows[i].Cells[col].Value);

                dgv.Rows[i].Cells[15].Value = formando.TiraMediaV2(valorTotal);
                valorTotal = 0;
            }

            // ------------------------------
            // Contar negativas
            // ------------------------------
            int valorNegativo = 0;
            int contadorNegativas = 0;

            for (int i = 0; i < qtdFormando; i++)
            {
                for (int col = 5; col <= 14; col++)
                {
                    valorNegativo = Convert.ToInt32(dgv.Rows[i].Cells[col].Value);
                    contadorNegativas += formando.ContaNegativasV2(valorNegativo);
                }

                dgv.Rows[i].Cells[16].Value = contadorNegativas;
                contadorNegativas = 0;
            }
            // ------------------------------
            // Dizer estado
            // ------------------------------
            int maxNegativas = 3;

            for (int i = 0; i < qtdFormando; i++)
            {
                if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) < maxNegativas)
                {
                    dgv.Rows[i].Cells[17].Value = "Aprovado! <3";
                }
                else
                {
                    dgv.Rows[i].Cells[17].Value = "REPROVADO!";
                }
            }

            // evento para calcular novamente ao trocar o valor de celula
            this.dgv.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellValueChanged);


        }

        private void colunasNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Cria somente as colunas das disciplinas
            // ------------------------------------------------------

            colPOR = new DataGridViewTextBoxColumn();
            colING = new DataGridViewTextBoxColumn();
            colFIL = new DataGridViewTextBoxColumn();
            colMAT = new DataGridViewTextBoxColumn();
            colFIS = new DataGridViewTextBoxColumn();
            colQUI = new DataGridViewTextBoxColumn();
            colGEO = new DataGridViewTextBoxColumn();
            colHIS = new DataGridViewTextBoxColumn();
            colEF = new DataGridViewTextBoxColumn();
            colMOR = new DataGridViewTextBoxColumn();

            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                colPOR, colING, colFIL, colMAT, colFIS,
                colQUI, colGEO, colHIS, colEF, colMOR
            });

            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 30);
            dgv.Name = "dgv";
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // Configuração de cada coluna
            colPOR.HeaderText = "POR"; colING.HeaderText = "ING"; colFIL.HeaderText = "FIL";
            colMAT.HeaderText = "MAT"; colFIS.HeaderText = "FÍS"; colQUI.HeaderText = "QUI";
            colGEO.HeaderText = "GEO"; colHIS.HeaderText = "HIS"; colEF.HeaderText = "EF";
            colMOR.HeaderText = "MOR";
        }

        private void lançaDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Insere os dados dos formandos no DataGrid
            // ------------------------------------------------------

            Equipa formando = new Equipa();
            int qtdFormando = 20;

            ficha[] f = new ficha[20];
            formando.InicializarArrayDeFichas(f);

            // Adiciona linha por linha com os dados pessoais
            for (int i = 0; i < qtdFormando; i++)
            {
                dgv.Rows.Add();

                dgv.Rows[i].Cells[0].Value = f[i].numero;
                dgv.Rows[i].Cells[1].Value = f[i].nome;
                dgv.Rows[i].Cells[2].Value = f[i].freguesia;
                dgv.Rows[i].Cells[3].Value = f[i].ano;
                dgv.Rows[i].Cells[4].Value = f[i].sexo;
            }
        }

        private void colunasRestoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Cria colunas de resultado final: média, negativas, estado
            // ------------------------------------------------------

            colMedia = new DataGridViewTextBoxColumn();
            colNegativas = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();

            dgv.Columns.AddRange(new DataGridViewColumn[] { colMedia, colNegativas, colEstado });

            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 30);
            dgv.Name = "dgv";
            dgv.Size = new Size(1175, 646);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            colMedia.HeaderText = "Média"; colMedia.Width = 100;
            colNegativas.HeaderText = "Negativas"; colNegativas.Width = 100;
            colEstado.HeaderText = "Estado"; colEstado.Width = 100;
        }

        private void lançaNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // ------------------------------------------------------
            // Preenche as notas dos alunos nas colunas 5 a 14
            // ------------------------------------------------------

            Equipa formando = new Equipa();
            int qtdFormando = 20;

            materia[] notas = new materia[20];
            formando.InicializaArrayDeNotas(notas);

            for (int i = 0; i < qtdFormando; i++)
            {
                dgv.Rows.Add();

                dgv.Rows[i].Cells[5].Value = notas[i].por;
                dgv.Rows[i].Cells[6].Value = notas[i].ing;
                dgv.Rows[i].Cells[7].Value = notas[i].fil;
                dgv.Rows[i].Cells[8].Value = notas[i].mat;
                dgv.Rows[i].Cells[9].Value = notas[i].fis;
                dgv.Rows[i].Cells[10].Value = notas[i].qui;
                dgv.Rows[i].Cells[11].Value = notas[i].geo;
                dgv.Rows[i].Cells[12].Value = notas[i].his;
                dgv.Rows[i].Cells[13].Value = notas[i].ef;
                dgv.Rows[i].Cells[14].Value = notas[i].mor;
            }
        }

        private void pintarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int qtdFormando = 20;

            // Percorre a linha
            for (int i = 0; i < qtdFormando; i++)
            {   // Percorre a coluna notas 5 a 15
                for (int col = 5; col <= 15; col++)
                {
                    if (Convert.ToInt32(dgv.Rows[i].Cells[col].Value) < 9)
                    {
                        // Pinta a celula com a cor vermelho
                        dgv.Rows[i].Cells[col].Style.ForeColor = Color.Red;
                    }
                    if (Convert.ToInt32(dgv.Rows[i].Cells[col].Value) == 10)
                    {   // Pinta a celula com a cor laranja
                        dgv.Rows[i].Cells[col].Style.ForeColor = Color.Orange;
                    }

                    // Se reprovar pinta de amarelo claro
                    if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) >= 3)
                    {
                        for (int j = 0; j < 15; j++)
                        {
                            dgv.Rows[i].Cells[j].Style.BackColor = Color.OrangeRed;
                        }
                    }
                    // Se passar pinta de azul claro
                    if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) < 3)
                    {
                        for (int j = 0; j < 15; j++)
                        {
                            dgv.Rows[i].Cells[j].Style.BackColor = Color.LightSkyBlue;
                        }
                    }

                }
            }
        }

        private void reprovadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int contadorMasc = 0;
            int contadorFem = 0;

            for (int i = 0; i < 20; i++)
            {
                if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) >= 3) // celula das negativas
                {
                    if (Convert.ToString(dgv.Rows[i].Cells[4].Value) == "M") // celula do sexo
                    {
                        //escrever contador na messagebox (masculino)

                        contadorMasc = contadorMasc + 1;
                    }
                    else
                    {
                        contadorFem = contadorFem + 1;
                    }

                }
            }

            MessageBox.Show($"Contador masculino: {contadorMasc}\n");
            MessageBox.Show($"Contador feminino: {contadorFem}\n");
        }

        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            // ------------------------------------------------------
            // Processa as notas: tira média e conta negativas
            // ------------------------------------------------------

            Equipa formando = new Equipa();
            int qtdFormando = 20;
            int valorTotal = 0;

            // Carrega vetor auxiliar de notas
            materia[] notas = new materia[20];
            formando.InicializaArrayDeNotas(notas);

            // ------------------------------
            // Calcular média
            // ------------------------------
            for (int i = 0; i < qtdFormando; i++)
            {
                for (int col = 5; col <= 14; col++)
                    valorTotal += Convert.ToInt32(dgv.Rows[i].Cells[col].Value);

                dgv.Rows[i].Cells[15].Value = formando.TiraMediaV2(valorTotal);
                valorTotal = 0;
            }

            // ------------------------------
            // Contar negativas
            // ------------------------------
            int valorNegativo = 0;
            int contadorNegativas = 0;

            for (int i = 0; i < qtdFormando; i++)
            {
                for (int col = 5; col <= 14; col++)
                {
                    valorNegativo = Convert.ToInt32(dgv.Rows[i].Cells[col].Value);
                    contadorNegativas += formando.ContaNegativasV2(valorNegativo);
                }

                dgv.Rows[i].Cells[16].Value = contadorNegativas;
                contadorNegativas = 0;
            }
            // ------------------------------
            // Dizer estado
            // ------------------------------
            int maxNegativas = 3;

            for (int i = 0; i < qtdFormando; i++)
            {
                if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) < maxNegativas)
                {
                    dgv.Rows[i].Cells[17].Value = "Aprovado! <3";
                }
                else
                {
                    dgv.Rows[i].Cells[17].Value = "REPROVADO!";
                }
            }



        }

        private void listarReprovadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 2) Listar os nomes dos reprovados numa messagebox
            // colocando entre parêntesis o número de negativas e a média de cada um

            for (int i = 0; i < 20; i++)
            {
                if (Convert.ToInt32(dgv.Rows[i].Cells[16].Value) >= 3) // celula das negativas
                {
                    MessageBox.Show($"{Convert.ToString(dgv.Rows[i].Cells[1].Value)} " +
                        $"({Convert.ToInt32(dgv.Rows[i].Cells[16].Value)})"); // lista nome e quantidade de notas reprovadas na messagebox
                }
            }

        }

        private void listarFormandosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //3) listar numa messagebox, todos os formandos, da seguinte forma:
            //apelido, primeiro nome (freguesia, média)"

            for (int i = 0; i < 20; i++)
            {
                string texto = Convert.ToString(dgv.Rows[i].Cells[1].Value);
                string[] lista = texto.Split(' ');

                try
                {
                    MessageBox.Show(lista[2] + ", " + lista[0] + "\n" // Apelido, Nome
                        + $" ({Convert.ToString(dgv.Rows[i].Cells[2].Value)}," // Freguesia
                        + $" {Convert.ToString(dgv.Rows[i].Cells[15].Value)})"); // Media
                }
                catch
                {
                    MessageBox.Show(lista[1] + ", " + lista[0] + "\n" // Apelido, Nome
                        + $" ({Convert.ToString(dgv.Rows[i].Cells[2].Value)}," // Freguesia
                        + $" {Convert.ToString(dgv.Rows[i].Cells[15].Value)})"); // Media
                }
            }
        }

        private void btnSupremo_Click(object sender, EventArgs e)
        {
            criaGridToolStripMenuItem1_Click(sender, e);
            larguraToolStripMenuItem_Click(sender, e);
            lançaDadosToolStripMenuItem_Click(sender, e);
            lançaNotasToolStripMenuItem_Click(sender, e);
            calcularToolStripMenuItem_Click(sender, e);
            btnSupremo.Visible = false;
        }

        private void btnProducao_Click(object sender, EventArgs e)
        {   // executa o btnSupremo para inicializar a grid e os dados, depois esconder o botao
            btnSupremo_Click(sender, e);
            btnProducao.Visible = false;
            // ----------------------------------------------------

            Producao obj = new Producao();
            MessageBox.Show($"Nome: {obj.EncontrarMelhorFormando(dgv)}"); // metodo para verificar a melhor nota e retornar o nome em string

        }
    }
}
