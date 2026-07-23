namespace poo
{
    public class Aluno
    {
        public int Matricula { get; set; }
        public string Nome { get; set; }
        //Se escrever prop o vs ja vai preencher pra nos a propriedade
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        
        public void RealizarMatricula()
        {
            //Todo: fazer matricula 
            Matricula = new Random().Next();
            Console.WriteLine($"Matricula de {Nome} realizada! ");
        }

        public void ConsultarNotas()
        {
            Console.WriteLine($"As notas do {Nome} são : (a implementar)");
            //todo: implementar 
        }

        public void ExibirAluno()
        {
            Console.WriteLine("\n================== ");
            Console.WriteLine("Matricula Aluno: "+ Matricula);
            Console.WriteLine("Nome Aluno: "+ Nome);
            Console.WriteLine("Telefone Aluno: "+ Telefone);
            Console.WriteLine("Endereco Aluno: "+ Endereco);
        }

    }
}