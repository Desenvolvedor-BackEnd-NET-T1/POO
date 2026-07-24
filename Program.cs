
//using é utilzador para refereneciar os namespaces que estão em outros arquivos, para que possamos utilizar as classes que estão dentro deles
using poo;
//namespace é utilizado para organizar o código, evitando conflitos de nomes entre classes, métodos e variáveis. Ele cria um escopo para os elementos que estão dentro dele.
Aluno aluno1 = new Aluno();

aluno1.Nome= "Arthur";
aluno1.Endereco = "rua x ";
aluno1.Telefone = "454546";

aluno1.RealizarMatricula();
aluno1.ConsultarNotas();
aluno1.ExibirAluno();


Aluno aluno2 = new Aluno();
aluno2.Nome= "jorge";
aluno2.Endereco = "rua x ";
aluno2.Telefone = "65325";
aluno2.RealizarMatricula();
aluno2.ConsultarNotas();
aluno2.ExibirAluno();

Aluno aluno3 = new Aluno
{
    Nome = "Maria",
    Endereco = "rua x ",
    Telefone = "65325"
};

aluno3.RealizarMatricula();
aluno3.ConsultarNotas();
aluno3.ExibirAluno();


List<Aluno> alunos = new List<Aluno>();

alunos.Add(aluno1);
alunos.Add(aluno2);
alunos.Add(aluno3);

CadastrarAluno(); 
// CadastrarAluno(); 
// CadastrarAluno(); 


foreach(var aluno in alunos)
{
    aluno.ExibirAluno();
}

Turma turma = new Turma();
turma.Nome = "T1 .net";

turma.MatricularAluno(aluno1);
turma.MatricularAluno(aluno3);

turma.VerTurma();

void CadastrarAluno()
{
    Aluno aluno = new Aluno();
    Console.WriteLine("Digite o nome do aluno: ");
    aluno.Nome = Console.ReadLine();
    Console.WriteLine("Digite o Endereco do aluno: ");
    aluno.Endereco = Console.ReadLine();
    Console.WriteLine("Digite o Telefone do aluno: ");
    aluno.Telefone = Console.ReadLine();
    aluno.RealizarMatricula();
    alunos.Add(aluno);
}