using System;
using System.Collections.Generic;

#nullable enable

namespace CalculatorApp
{
    class Calculator
    {
        private List<string> history = new List<string>();

        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new ArgumentException("Divisor não pode ser zero.");
            return a / b;
        }

        public void AddToHistory(string operation)
        {
            history.Add($"[{DateTime.Now:HH:mm:ss}] {operation}");
        }

        public void ShowHistory()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("Nenhuma operação no histórico.");
                return;
            }
            Console.WriteLine("\n--- Histórico de Operações ---");
            foreach (var record in history)
                Console.WriteLine(record);
            Console.WriteLine("------------------------------\n");
        }
    }

    class Program
    {
        private static Calculator calculator = new Calculator();

        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════╗");
            Console.WriteLine("║     CALCULADORA C# - Menu Principal       ║");
            Console.WriteLine("╚═══════════════════════════════════════════╝\n");

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string? choice = GetMenuChoice();

                switch (choice)
                {
                    case "1":
                        ExecuteOperation("Adição", (a, b) => calculator.Add(a, b), "+");
                        break;
                    case "2":
                        ExecuteOperation("Subtração", (a, b) => calculator.Subtract(a, b), "-");
                        break;
                    case "3":
                        ExecuteOperation("Multiplicação", (a, b) => calculator.Multiply(a, b), "×");
                        break;
                    case "4":
                        ExecuteOperationWithError("Divisão", (a, b) => calculator.Divide(a, b), "÷");
                        break;
                    case "5":
                        calculator.ShowHistory();
                        break;
                    case "6":
                        exit = true;
                        Console.WriteLine("\n Saindo da calculadora. Até mais!\n");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Escolha entre 1 e 6.\n");
                        break;
                }

                if (!exit && choice != "5")
                {
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("┌─────────────────────────────────────────┐");
            Console.WriteLine("│ Escolha uma operação:                   │");
            Console.WriteLine("│ 1 - Adição       (+)                    │");
            Console.WriteLine("│ 2 - Subtração    (-)                    │");
            Console.WriteLine("│ 3 - Multiplicação (×)                   │");
            Console.WriteLine("│ 4 - Divisão      (÷)                    │");
            Console.WriteLine("│ 5 - Ver Histórico                       │");
            Console.WriteLine("│ 6 - Sair                                │");
            Console.WriteLine("└─────────────────────────────────────────┘");
            Console.Write("\nOpção: ");
        }

        static string? GetMenuChoice()
        {
            string? choice = Console.ReadLine();
            return string.IsNullOrWhiteSpace(choice) ? null : choice;
        }

        static void ExecuteOperation(string operationName, Func<double, double, double> operation, string symbol)
        {
            Console.Clear();
            Console.WriteLine($"=== {operationName} ===\n");

            double num1 = GetNumber("Primeiro número: ");
            double num2 = GetNumber("Segundo número: ");

            double result = operation(num1, num2);
            string operationRecord = $"{num1} {symbol} {num2} = {result}";

            Console.WriteLine($"\n Resultado: {result}\n");
            calculator.AddToHistory(operationRecord);
        }

        static void ExecuteOperationWithError(string operationName, Func<double, double, double> operation, string symbol)
        {
            Console.Clear();
            Console.WriteLine($"=== {operationName} ===\n");

            double num1 = GetNumber("Primeiro número: ");
            double num2 = GetNumber("Segundo número: ");

            try
            {
                double result = operation(num1, num2);
                string operationRecord = $"{num1} {symbol} {num2} = {result}";
                Console.WriteLine($"\n Resultado: {result}\n");
                calculator.AddToHistory(operationRecord);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n Erro: {ex.Message}\n");
            }
        }

        static double GetNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double number))
                    return number;
                Console.WriteLine(" Entrada inválida. Digite um número válido.");
            }
        }
    }
}
