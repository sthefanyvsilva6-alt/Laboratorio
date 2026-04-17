Console.Write("Perfil(Professor ou aluno)");
String perfil = Console.ReadLine();

Console.Write("Esta no horario de aula? (true/false): ");
bool estaNoHorario = bool.Parse(Console.ReadLine());

if (perfil == "professor" || (perfil == "Aluno" && estaNoHorario == true))
{
    Console.WriteLine("\n ACESSO LIBERADO");
}
else
{
    Console.WriteLine("\n ACESSO NEGADO");
}
