using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlLivro
    {
        //Variáveis que se conectam
        private Livro livro;
        private DAOLivro dao;

        public ControlLivro()
        {
            this.livro = new Livro();//Conecta as classes
        }//fim do construtor

        public ControlLivro(long ISBN, string titulo,
                            DateTime ano, string editora, int codigoCategoria)
        {
            this.dao = new DAOLivro();//Construtor vazio - Abertura de conexão com o BD
            dao.Inserir(ISBN, titulo, ano, editora, codigoCategoria);//insere o dado no banco
        }//fim do construtor

        public void Imprimir()
        {
            this.dao = new DAOLivro();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do método

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOLivro();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        //Método Atualizar
        public void Atualizar()
        {
            //Criar a instância do BD
            this.dao = new DAOLivro();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. ISBN " +
                              "\n2. Título" +
                              "\n3. Ano" +
                              "\n4. Editora" +
                              "\n5. Código Categoria");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Coletar o código
            Console.WriteLine("Informe o código de onde vai atualizar");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //Pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar ISBN");
                    //Nova descrição
                    Console.WriteLine("Informe o novo ISBN: ");
                    int isbn = Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "isbn", isbn));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar Título");
                    //Nova descrição
                    Console.WriteLine("Informe o novo Título: ");
                    string titulo = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "titulo", titulo));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar Ano");
                    //Nova descrição
                    Console.WriteLine("Informe o novo Ano: ");
                    DateTime ano = Convert.ToDateTime(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "ano", ano));
                    break;
                case 4:
                    Console.WriteLine("\n\nAtualizar Editora");
                    //Nova descrição
                    Console.WriteLine("Informe a nova editora: ");
                    string editora = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "editora", editora));
                    break;
                case 5:
                    Console.WriteLine("\n\nAtualizar Código Categoria");
                    //Nova descrição
                    Console.WriteLine("Informe o novo Código de Categoria: ");
                    int codCategoria = Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "categoriaCodigo", codCategoria));
                    break;
                default:
                    Console.WriteLine("Impossível atualizar, algo deu errado!");
                    break;
            }//fim do método
        }//fim do atualizar

        public void Excluir()
        {
            this.dao = new DAOLivro();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //Chamo o método para excluir
            Console.WriteLine(this.dao.Deletar(codigo));
        }//fim do excluir
    }//fim do classe
}//fim do projeto Biblioteca