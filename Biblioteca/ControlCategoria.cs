using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlCategoria
    {
        private Categoria categoria;
        private DAOCategoria dao;
        public ControlCategoria()
        {
            categoria = new Categoria();
        }//fim do construtor

        public ControlCategoria( string descricao)
        {
            this.dao = new DAOCategoria();
            this.dao.Inserir(descricao);
        }//fim do construtor

        //metado que consulta tudo
        public void Imprimir()
        {
            this.dao = new DAOCategoria();
            Console.WriteLine(this.dao.ConsultarTudo());

        }//fim do imprimir

        // metado para consulta por codigo
        public void ConsultarPorCodigo()
        {
            this.dao = new DAOCategoria();
            Console.WriteLine("Informe o código que deseja buscar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));

        }
        public void Atualizar()
        {
            // criar a instancia 
            this.dao = new DAOCategoria();
            Console.WriteLine("Escolha o que deseja atualizar: " +
                               "\n1. Descricao ");

            int escolha = Convert.ToInt32(Console.ReadLine());

            //Pequeno escolha

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar descrição");
                    Console.WriteLine("Informe o código de onde vai atualizar");

                    int codigo = Convert.ToInt32(Console.ReadLine());

                    //nova descrição

                    Console.WriteLine("Informe a nova descrição: ");
                    string descricao = Console.ReadLine();

                    //Atualizar

                    Console.WriteLine(this.dao.Atualizar(codigo, "descricao", descricao));

                break;

                    default:
                    Console.WriteLine("Impossivel atualizar, algo deu errado! ");
                    break;
            }
        }//fim do atualizar

        public void Excluir()
        {
            this.dao = new DAOCategoria();
            Console.WriteLine("Informe o codigo que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //chamo o metado excluir

            Console.WriteLine(this.dao.Deletar(codigo));

        }
    }//fim da classe
}//fim do projeto
