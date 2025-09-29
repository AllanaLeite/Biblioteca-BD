using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Biblioteca
{
    class ControlAutor
    {
        private Autor autor;
        private DAOAutor dao;

        public ControlAutor()
        {
            autor = new Autor();
        }// fim construtor

        public ControlAutor(string nome, string nacionalidade)
        {
            this.dao = new DAOAutor();
            this.dao.Inserir(nome, nacionalidade);
        }// fim construtor

        public void Imprimir()
        {
            this.dao = new DAOAutor();
            Console.WriteLine(this.dao.ConsultarTudo());
        }// fim imprimir

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOAutor();
            Console.WriteLine("Informe o código que deseja buscar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }// fim consulta por código

        public void Atualizar()
        {
            this.dao = new DAOAutor();
            Console.WriteLine("Escolha o que deseja atualizar: " +
                              "\n1. Nome" +
                              "\n2. Nacionalidade");

            int escolha = Convert.ToInt32(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar nome");
                    Console.WriteLine("Informe o código que deseja atualizar:");
                    int codigo1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Informe o novo nome: ");
                    string nome = Console.ReadLine();

                    Console.WriteLine(this.dao.Atualizar(codigo1, "nome", nome));
                    break;

                case 2:
                    Console.WriteLine("\n\nAtualizar nacionalidade");
                    Console.WriteLine("Informe o código que deseja atualizar:");
                    int codigo2 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Informe a nova nacionalidade: ");
                    string nacionalidade = Console.ReadLine();

                    Console.WriteLine(this.dao.Atualizar(codigo2, "nacionalidade", nacionalidade));
                    break;

                default:
                    Console.WriteLine("Impossível atualizar, escolha inválida!");
                    break;
            }
        }// fim atualizar

        public void Excluir()
        {
            this.dao = new DAOAutor();
            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim excluir
    }// fim classe
}// fim projeto
