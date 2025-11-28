using System;

namespace AvaliacaoEscolar
{   
    /// <summary>
    /// Classe feita para criar um methodo chamado EncontrarMelhorFormando, ele encontra o melhor formando comparando as médias, depois devolve o nome dele.
    /// </summary>
    public class Producao
    {
        public string EncontrarMelhorFormando(DataGridView dgv)
        {
            int qtdFormando = 20;
            int posFormando = 0;
            double maiorMedia = Convert.ToDouble(dgv.Rows[0].Cells[15].Value);
            string nomeMelhorFormando = "";

            for (int i = 0; i < qtdFormando-1; i++)
            {   
                if (maiorMedia < Convert.ToDouble(dgv.Rows[i+1].Cells[15].Value))
                {
                    maiorMedia = Convert.ToDouble(dgv.Rows[i+1].Cells[15].Value);
                    posFormando = i+1;
                }
            } 
            nomeMelhorFormando = Convert.ToString(dgv.Rows[posFormando].Cells[1].Value);

            return nomeMelhorFormando;
        }
    }
     



    // Estrutura do formando
    public struct ficha
    {
        public int numero;
        public string nome;
        public string freguesia;
        public int ano;
        public char sexo;
    };
    // Estrutura das notas
    public struct materia
    {
        public int por;
        public int ing;
        public int fil;
        public int mat;
        public int fis;
        public int qui;
        public int geo;
        public int his;
        public int ef;
        public int mor;
    };

    internal class Equipa
    {   
        // Construtor do random
        private Random r = new Random();


        // -------------------------------------------------------
        // Tira a média das notas
        // -------------------------------------------------------
        /// <summary>
        /// Recebe uma struct do tipo "materia" e a posição da row na grid, e devolve a média desses valores
        /// </summary>
        /// <param name="notas"></param>
        /// <param name="pos"></param>
        /// <returns></returns>
        public double TiraMedia(materia[] notas, int pos)
        {
            {
                double resMedia = 0;

                resMedia = Convert.ToDouble(notas[pos].por + notas[pos].ing + notas[pos].fil + notas[pos].mat + notas[pos].fis + notas[pos].qui + notas[pos].geo + notas[pos].his + notas[pos].ef + notas[pos].mor) / 10;
               

                return resMedia;
            }
        }

        public double TiraMediaV2(int valorTotal)
        {
            {
                double resMedia = 0;

                resMedia = Convert.ToDouble(valorTotal) / 10;


                return resMedia;
            }
        }


        // -------------------------------------------------------
        // Verifica as notas, e conta quantas são negativas
        // -------------------------------------------------------

        /// <summary>
        /// Recebe uma struct do tipo "materia" que envolve todas as notas do formando, e a posição da row na grid. e devolve o numero de negativas (qtd de notas abaixo de 9)
        /// </summary>
        /// <param name="notas"></param>
        /// <param name="pos"></param>
        /// <returns></returns>
        public int ContaNegativa(materia[] notas, int pos)
        {
            {   // contador
                int resNegativas = 0;

                if (notas[pos].por < 9) 
                { 
                    resNegativas++; 
                }
                if (notas[pos].ing < 9) 
                { 
                    resNegativas++; 
                }
                if (notas[pos].fil < 9) 
                {
                    resNegativas++; 
                }
                if (notas[pos].mat < 9) 
                { 
                    resNegativas++; 
                }
                if (notas[pos].fis < 9) 
                { 
                    resNegativas++; 
                }
                if (notas[pos].qui < 9) 
                {
                    resNegativas++;
                }
                if (notas[pos].geo < 9) 
                {
                    resNegativas++;
                }
                if (notas[pos].his < 9) 
                { 
                        resNegativas++; 
                }
                if (notas[pos].ef  < 9) 
                { 
                    resNegativas++;
                }
                if (notas[pos].mor < 9) 
                { 
                    resNegativas++; 
                }

                return resNegativas;
            }
        }

        public int ContaNegativasV2(int dgv)
        {
            {
                // contador
                int resNegativas = 0;

                if (dgv < 9)
                {
                    resNegativas++;
                }

                return resNegativas;
            }
        }


        // -------------------------------------------------------
        // Inicializa o array de FICHAS
        // -------------------------------------------------------

        /// <summary>
        /// Inicializa todo o array de formandos, com seus devidos dados. (Numero, Nome, Freguesia, Ano de nascimento e sexo.
        /// </summary>
        /// <param name="A"></param>
        public void InicializarArrayDeFichas(ficha[] A)
        {
            A[0].numero = 1; A[0].nome = "Ana Rita Cunha"; A[0].freguesia = "Gualtar"; A[0].ano = 1997; A[0].sexo = 'F';
            A[1].numero = 2; A[1].nome = "Bela Costa Silva"; A[1].freguesia = "Maximinos"; A[1].ano = 1999; A[1].sexo = 'F';
            A[2].numero = 3; A[2].nome = "Carlos Alberto Costa"; A[2].freguesia = "Aveleda"; A[2].ano = 2000; A[2].sexo = 'M';
            A[3].numero = 4; A[3].nome = "Carlos Daniel Ferreira"; A[3].freguesia = "Gualtar"; A[3].ano = 2000; A[3].sexo = 'M';
            A[4].numero = 5; A[4].nome = "Daniel Bastos Gomes"; A[4].freguesia = "Maximinos"; A[4].ano = 2001; A[4].sexo = 'M';
            A[5].numero = 6; A[5].nome = "Daniel Silva Ferraz"; A[5].freguesia = "Ferreiros"; A[5].ano = 1997; A[5].sexo = 'M';

            A[6].numero = 7; A[6].nome = "Elvira Gomes Pendes"; A[6].freguesia = "Maximinos"; A[6].ano = 2002; A[6].sexo = 'F';
            A[7].numero = 8; A[7].nome = "Fernanda Maria Silva"; A[7].freguesia = "Aveleda"; A[7].ano = 2001; A[7].sexo = 'F';
            A[8].numero = 9; A[8].nome = "Fernando Gomes Barros"; A[8].freguesia = "Gualtar"; A[8].ano = 1997; A[8].sexo = 'M';
            A[9].numero = 10; A[9].nome = "Guilherme Alexandre Barros"; A[9].freguesia = "Aveleda"; A[9].ano = 1997; A[9].sexo = 'M';
            A[10].numero = 11; A[10].nome = "Hilda Fonseca Silva"; A[10].freguesia = "Maximinos"; A[10].ano = 1997; A[10].sexo = 'F';

            A[11].numero = 12; A[11].nome = "José Manuel Carvalho"; A[11].freguesia = "Sé"; A[11].ano = 2001; A[11].sexo = 'M';
            A[12].numero = 13; A[12].nome = "José Alberto Gomes"; A[12].freguesia = "Maximinos"; A[12].ano = 2002; A[12].sexo = 'M';
            A[13].numero = 14; A[13].nome = "Maria Silvéria Bastos"; A[13].freguesia = "Lovios"; A[13].ano = 2001; A[13].sexo = 'F';
            A[14].numero = 15; A[14].nome = "Anabela Bastos Torres"; A[14].freguesia = "Ferreiros"; A[14].ano = 1997; A[14].sexo = 'F';
            A[15].numero = 16; A[15].nome = "Rui Vasco Santos"; A[15].freguesia = "Maximinos"; A[15].ano = 2001; A[15].sexo = 'M';

            A[16].numero = 17; A[16].nome = "Otávio Ferreira"; A[16].freguesia = "Gualtar"; A[16].ano = 2002; A[16].sexo = 'M';
            A[17].numero = 18; A[17].nome = "Silvério Silva Teixeira"; A[17].freguesia = "Ferreiros"; A[17].ano = 1997; A[17].sexo = 'M';
            A[18].numero = 19; A[18].nome = "Teodoro Armando Matos"; A[18].freguesia = "Maximinos"; A[18].ano = 2004; A[18].sexo = 'M';
            A[19].numero = 20; A[19].nome = "Zacarias Alexandre Sampaio"; A[19].freguesia = "Sequeira"; A[19].ano = 1995; A[19].sexo = 'M';
        }

        // -------------------------------------------------------
        // Inicializa o array de NOTAS
        // -------------------------------------------------------
        /// <summary>
        /// Inicializa o array de notas com o método "GeraValor", gerando valores aleatórios
        /// </summary>
        /// <param name="N"></param>
        public void InicializaArrayDeNotas(materia[] N)
        {
            for (int i = 0; i < 20; i++)
            {
                N[i].por = GeraValor();
                N[i].ing = GeraValor();
                N[i].fil = GeraValor();
                N[i].mat = GeraValor();
                N[i].fis = GeraValor();
                N[i].qui = GeraValor();
                N[i].geo = GeraValor();
                N[i].his = GeraValor();
                N[i].ef  = GeraValor();
                N[i].mor = GeraValor();
            }
        }

        // -------------------------------------------------------
        // Gera valores 
        // -------------------------------------------------------

        /// <summary>
        /// Gera valores aleatórios entre 6 a 20
        /// </summary>
        /// <returns></returns>
        private int GeraValor()
        {
            int avaliacao = r.Next(6, 21);

            if (avaliacao < 10 || avaliacao > 18)
                avaliacao = r.Next(6, 21);

            return avaliacao;
        }
    }
}
