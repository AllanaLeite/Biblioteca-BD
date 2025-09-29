using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using MySql.Data; // Import my sql
using MySql.Data.MySqlClient; //Import do mysql - com metados crud

namespace Biblioteca
{
    class DAOCategoria
    {
        public MySqlConnection conexao; // criando uma chave para classe mysqlconnection
        public string dados;
        public string comando;
        public int[] codigo; //  1 vetor para cada coluna
        public string[] descricao;
        public int i; //declarando o contador
        public int contador;
        public string msg; //vareavel que uni os dados da consulta
        public DAOCategoria()
        {
            //Conectar com o banco
            conexao = new MySqlConnection("server=localhost;dataBase=biblioteca;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open(); //tenta abrir a conexão com o banco de dados
                Console.WriteLine("Conectado com Sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
                conexao.Close(); //fecha a conexão
            }// fim try_catch

        }// dim do construtor

        public void Inserir(string descricao)
        {
            try
            {
                dados = $"('','{descricao}')";
                comando = $"Insert into categoria(codigo, descricao) values{dados}";
                //Lancar os dados do banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery(); //comando de inserção
                Console.WriteLine($"Inserido com Sucesso! {resultado}"); //visualização do resultado

            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }
        } 

        //metodo para preencher o vetor
        public void PreencherVetor()
        {
            string query = "select * from categoria"; // comando sql para acesso aos dados

            //instanciar os vetores
            codigo = new int[100];
            descricao = new string[100];

            // reafirmar que quero preencher com 0 e "" os vetores

            
            for (i=0; i < 100; i++)
            {
                codigo[i] = 0;
                descricao[i] = "";
            }

            // executar o comando no BD

            MySqlCommand coletar = new MySqlCommand(query, conexao);

            //leitura dos dados do banco

            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            // Buscar os dados do banco e preencher o vetor

            while ( leitura.Read())
           
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                descricao[i] = leitura["descricao"] + "";

                i++; // ande pelo vetor 
                contador ++; //contar quantos dados foram inseridos

            }

            // fechar a leitura dos dados com o banco de dados

            leitura.Close();

        } // fim do preencher

        public string ConsultarTudo()
        {
            //Preencher o vetor
            PreencherVetor();
            msg = ""; // instanciando a vareavel

            for(i=0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigo[i]} \nDescrição: {descricao[i]}\n";
            }

            //mostrar todos os dados do BD
            return msg;

        }

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for(i=0; i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"Código: {this.codigo[i]} \nDescrição: {descricao[i]}\n";
                    return msg;

                }

            }

            return "Código informado não foi encontrado!";
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update categoria set {campo} = '{novoDado}' where codigo = '{codigo}'";
                    MySqlCommand sql = new MySqlCommand(query, conexao);
                    string resultado = ""+ sql.ExecuteNonQuery();
                    return resultado + " dado atualizado com sucesso!";

            }
             catch (Exception erro)
            {

                return "\nAlgo deu errado!\n\n {erro}";

            }

        }

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from categoria where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand( query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + "dado excluido!";

            }
             catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";

            }

        }

    } //fim classe
}// fim projeto
