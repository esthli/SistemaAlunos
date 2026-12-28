

namespace SistemaAlunos.Model
{
    public class Aluno{

            public string Nome{get; set;}
            public int Idade{get; set;}
            public string Curso{get ; set;}

            public Aluno(string nome, int idade, string Curso){
                this.Nome = nome;
                this.Idade = idade;
                this.Curso = Curso;
            }

            public void Apresentar()
            {
                Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Curso: {Curso}");
            }
        }
}
        
