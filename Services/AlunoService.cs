using System;
using System.Collections.Generic;
using SistemaAlunos.Model;

namespace SistemaAlunos.AlunoService
{
    public class AlunoService
    {
        private List<Aluno> alunos = new List<Aluno>();


        public void AdicionarAluno(Aluno aluno){
                alunos.Add(aluno);
        }

        public void ListarAlunos()
        {
            for(int i=0; i<alunos.Count; i++)
            {
                alunos[i].Apresentar();
            }
        }

        public void AtualizarIdade(int num, int idade)
        {
            alunos[num].Idade = idade;
        }

        public void ExcluirAluno(int num)
        {
            alunos.RemoveAt(num);
        }
    }
}

