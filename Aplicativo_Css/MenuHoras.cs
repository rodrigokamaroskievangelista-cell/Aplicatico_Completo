namespace aula01
{
    internal class CronogramaHoras
    {
        internal static void Iniciar()
        {
            MenuOpcoesExibir();
        }

        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();
            Console.WriteLine("### Cronograma de Horas ###");
            Console.WriteLine("");

            Console.WriteLine("Digite a hora desejada (0-23):");
            string entrada = Console.ReadLine();

            Console.WriteLine();

            if (TimeSpan.TryParse(entrada, out TimeSpan horario) && horario.Days == 0)
            {
                string periodo = ObterPeriodo(horario.Hours);
                Console.WriteLine($"O Horário {horario:hh\\:mm} é {periodo}");
            }
            else
            {
                Console.WriteLine("Erro: Horario Invalido! Digite Apenas no Formato HH:mm (ex: 13:35)");
            }

            return Console.ReadKey(intercept: true);
        }

        private static string ObterPeriodo(int hora)
        {
            return hora switch
            {
                >= 0 and < 6 => "Madrugada",
                >= 6 and < 12 => "Matutino - Manhã",
                >= 12 and < 18 => "Vespertino - Tarde",
                _ => "Noturno - Noite"
            };
        }
    }
}
