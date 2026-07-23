
namespace poo
{
    public class Turma
    {
        public string Nome { get; set; }
        public List<Aluno> Alunos { get; set; } = new List<Aluno>();

        public void MatricularAluno( Aluno aluno)
        {
            Alunos.Add(aluno);
        }

        public void VerTurma()
        {
            Console.WriteLine("A turma "+ Nome);
            foreach(var aluno in Alunos)
            {
                Console.WriteLine($"{aluno.Matricula} - {aluno.Nome}");
            }

        }
    }
}