using System;
using System.Collections.Generic;
using SistemaAlunos.Model;
using SistemaAlunos.AlunoService;

class Program
{

    static List<Aluno> alunos = new List<Aluno>();
    static void Main(){
        
        AlunoService service = new AlunoService();

        int opcao;

        do
        {
        
            Console.Clear();

            string e = "--------";

            Console.WriteLine(e + "Sistema de Cadrasto de Alunos" + e);
            Console.WriteLine("Escolha uma opção");
            Console.WriteLine("1 - Cadastrar Aluno");
            Console.WriteLine("2 - Listar Aluno");
            Console.WriteLine("3 - Atualizar Aluno");
            Console.WriteLine("4 - Excluir Aluno");
            Console.WriteLine("0 - Sair");
            

            opcao = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcao)
        {
            case 1:
            {
                Console.WriteLine(e + "Cadastrar Aluno" + e);

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Idade: ");
                int idade = int.Parse(Console.ReadLine());

                Console.Write("Curso: ");
                string curso = Console.ReadLine();
                
                Aluno aluno = new Aluno(nome, idade, curso);
                service.AdicionarAluno(aluno);

                Console.WriteLine("\nAluno cadastrado com sucesso!\n");

                break;
            }
            case 2:
                    {

                         Console.WriteLine(e + "Listar Aluno" + e );

                            service.ListarAlunos();
                        
                         break;
                    }
            case 3:
                    {
                        Console.WriteLine(e + "Atualizar Aluno" + e);
                        
                        service.ListarAlunos();

                        
                        Console.WriteLine("Digite o numero do Aluno que deseja atualizar: ");
                        int num = int.Parse(Console.ReadLine());

                         if(num<0 || num > alunos.Count)
                            {
                                Console.WriteLine("Aluno não encontrado");
                                break;
                            }

                        alunos[num -1].Apresentar();

                        Console.WriteLine("Digite o numero do que deseja alterar? (1)NOME (2)IDADE (3)CURSO");

                        int alt = int.Parse(Console.ReadLine());

                       

                        if(alt == 1)
                        {
                            
                            alunos[num-1].Nome = Console.ReadLine();
                            Console.WriteLine("Nome atualizado com sucesso!");
                        }
                        else if(alt == 2)
                        {
                            Console.WriteLine("Digite a nova idade: ");
                            int idade;
                            if(int.TryParse(Console.ReadLine(), out idade) && idade>0 && idade<150){
                                    
                            alunos[num-1].Idade = idade;
                            Console.WriteLine("Idade atualizada com sucesso!");
                                }
                                else
                                {
                                    Console.WriteLine("Idade Inválida");
                                }
                        }
                        else if(alt == 3)
                        {
                            alunos[num-1].Curso = Console.ReadLine();
                            Console.WriteLine("Curso atualizado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Número inválido");
                        }
                        
                       
                        break;
                    }
            case 4:
                    {
                        Console.WriteLine(e + "Excluir Aluno" + e);
                        if(alunos.Count == 0)
                        {
                            Console.WriteLine("Não há nenhum aluno cadastrado!");

                        }
                        else
                        {
                             Console.WriteLine(e + "Lista atual de alunos"+ e);

                        for(int i = 0; i<alunos.Count; i++)
                        {
                           Console.WriteLine("\n"+(i+1) +" - "+ alunos[i].Nome + "\n");
                        }

                        Console.WriteLine("-----------------------------");
                        }

                        Console.WriteLine("Digite o numero do aluno que deseja excluir: ");
                        int num = int.Parse(Console.ReadLine());

                        if(num<1 || num>alunos.Count){
                            Console.WriteLine("Aluno não encontrado");
                        }

                        else
                        {
                            
                            alunos.RemoveAt(num-1);
                        }

                        break;
                    }
            case 0:
                    {
                        Console.WriteLine("Encerrando o Programa ");
                        break;
                    }
            
            default:

            Console.WriteLine("Opção Inválida");

            break;      

        }

        if (opcao != 0)
            {
                Console.WriteLine("\nDigite qualquer tecla para continuar");
                Console.ReadKey();
            }
  
        } while(opcao != 0);
        
        

    }
}