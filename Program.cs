using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Mysqlx.Connection;
using System.Security.Cryptography;

namespace Aula_banco
{
    internal class Program
    {
        static string conexaobd = "server=localhost;user=root;pwd=root;database=escola;port=3308";

        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.WriteLine(" Selecione uma Opção");
                Console.WriteLine("1. Cadastrar aluno");
                Console.WriteLine("2. Listar todos os alunos");
                Console.WriteLine("3. Listar alunos com matricula ativa");
                Console.WriteLine("4. Buscar alunos");
                Console.WriteLine("5. Atualizar aluno");
                Console.WriteLine("6. Excluir matricula de um aluno");
                Console.WriteLine("7. Excluir aluno");
                Console.WriteLine("8. Sair");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        CadastrarAluno(); break;
                    case 2:
                        ListarAlunos(); break;
                    case 3:
                        ListarAlunosCad();break;
                    case 4:
                        BuscarAlunoPorNome(); break;
                    case 5:
                        AtualizarAluno(); break;
                    case 6:
                        ExcluirMatricula(); break;
                    case 7:
                        ExcluirAluno(); break;
                    case 8:
                        Console.WriteLine("Fechanndo."); return;
                    default:
                        Console.WriteLine("Escolha uma opção valida");
                        break;
                }

            } while (opcao != 7);
        }

        static void CadastrarAluno()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Idade: ");
            string idade = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Curso: ");
            string curso = Console.ReadLine();


            //em todos eu crio objeto de conexao para usar na query
            //pra enviar a query uso o MySqlCommand (prepara a query para ser enviada)
            //quando vou enviar (inserir) uso o objeto criado com MySqlCommand junto de Parameters.AddWithValue para informar os valores;
            //uso o int.Parse para converte para numeros inteiros
            //todos tenho q abrir conexao
            //catch para tratar caso de erro (MySqlException);
            // so select trata o retorno com ( MySqlDataReader reader = cmd.ExecuteReader();) e lopp while (reader.read())
            // quando eu abrir um loop(whilw) tenho q fechar pra parar a verificação
            //update,delete,e insert me tras um retorno da quantidade de linhas alteradas com o (ExecuteNonQuery())


            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();

                string sql = "INSERT INTO alunos (nome,idade,email curso,matriculado) VALUES (@nome,@idade,@email,@curso,@matriculado)";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@idade", idade);
                cmd.Parameters.AddWithValue("@email",email);
                cmd.Parameters.AddWithValue("@curso", curso);
                cmd.Parameters.AddWithValue("@matriculado", 1);

                int linhas = cmd.ExecuteNonQuery();
                Console.WriteLine($"alunos cadastrados {linhas}");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
    
        }



        static void ListarAlunos()
        {
            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();
                

                string sql = "SELECT id_aluno,nome,idade,email,curso,matriculado FROM alunos";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();
             

                Console.WriteLine("Lista De Alunos");
                while (reader.Read())
                {
                    string status;
                    if (reader["matriculado"].ToString() == "1")
                    {
                        status = "Matricula Ativa";
                    }
                    else
                    {
                        status = "matricula Inativa";
                    }
                        Console.WriteLine($"ID: {reader["id_aluno"]}, Nome: {reader["nome"]}, Idade: {reader["idade"]}, Email: {reader["email"]}, Curso: {reader["curso"]}," + $"\n{status}");
                }

                reader.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
    
        }

        static void ListarAlunosCad()
        {
            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();

                string sql = "SELECT id_aluno,nome,idade,email,curso FROM alunos where matriculado = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("Lista Alunos com Matricula ativa");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id_aluno"]}, Nome: {reader["nome"]}, Idade: {reader["idade"]}, Email: {reader["email"]}, Curso: {reader["curso"]}");
                }

                reader.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("ERRO:" + ex.Message);
            }
        }




        static void BuscarAlunoPorNome()
        {
            Console.Write("Digite o nome para buscar o aluno: ");
            string inicial = Console.ReadLine();

            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();

                string sql = "SELECT * FROM alunos WHERE nome LIKE @inicial";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@inicial", "%" + inicial + "%");

                MySqlDataReader reader = cmd.ExecuteReader();
                Console.WriteLine("Aluno Encotrado:");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id_aluno"]}, Nome: {reader["nome"]}, Idade: {reader["idade"]}, Email: {reader["email"]}");
                }

                reader.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
      
        }
        static void ExcluirAluno()
        {
            Console.Write("ID do aluno para excluir: ");
            int id = int.Parse(Console.ReadLine());

            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();
                string sql = "DELETE FROM alunos WHERE id_aluno=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@id", id);
                int deletados = cmd.ExecuteNonQuery();
                Console.WriteLine($"{deletados} aluno excluído.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
          
        }

        static void ExcluirMatricula()
        {
            Console.WriteLine("ID do Aluno para excluir matricula: ");
            int id = int.Parse(Console.ReadLine());
            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();
                string sql = "UPDATE alunos SET matriculado = 0 where id_aluno = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@id", id);
                int semMatricula = cmd.ExecuteNonQuery();
                Console.WriteLine($"{semMatricula} Matricula Removida.");



            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
   

        }
        static void AtualizarAluno()
        {
            Console.Write("ID do aluno para atualizar: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Novo nome: ");
            string nome = Console.ReadLine();
            Console.Write("Nova idade: ");
            string idade = Console.ReadLine();
            Console.Write("Novo email: ");
            string email = Console.ReadLine();

            MySqlConnection conexao = new MySqlConnection(conexaobd);
            try
            {
                conexao.Open();
                string sql = "UPDATE alunos SET nome=@nome, idade=@idade, email=@email WHERE id_aluno=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@idade", idade);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@id", id);
                int alterados = cmd.ExecuteNonQuery();
                Console.WriteLine($" aluno atualizado. {alterados}");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
           
        }

      
    }
}
