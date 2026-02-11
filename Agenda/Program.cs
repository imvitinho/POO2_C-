using Agenda;

namespace Agenda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AgendaTelefonica ag = new();

            ag.Inserir("Victor", new("Vinicius", "123", 20));
            ag.Inserir("Machado", new("Machado", "456", 21));
            ag.Inserir("Martins", new Contato("Martins", "456", 22));

            Console.WriteLine($"Total de contatos: {ag.Qtd()}");
            Console.WriteLine($"Total de contatos: {ag.Buscar("Machado")}";
        }
    }
}
