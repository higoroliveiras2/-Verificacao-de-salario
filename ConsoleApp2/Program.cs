using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\t\t VERIFICAÇÃO DE FAIXA SALARIAL E ELEGIBILIDADE PARA CRÉDITO \n");

        // Solicita o salário do usuário
        Console.Write("Digite seu salário (R$): ");
        string input = Console.ReadLine();

        // Valida a entrada
        if (decimal.TryParse(input, NumberStyles.Currency, CultureInfo.GetCultureInfo("pt-BR"), out decimal salario) ||
            decimal.TryParse(input, out salario))
        {
            // Verifica se o salário é válido (maior que 0)
            if (salario <= 0)
            {
                Console.WriteLine("Salário inválido! Digite um valor maior que zero.");
            }
            else
            {
                Console.WriteLine($"\nSeu salário: {salario:C}");

                // Classificação por faixa salarial
                string faixaSalarial = ClassificarFaixaSalarial(salario);
                Console.WriteLine($"Faixa salarial: {faixaSalarial}");

                // Verificação de elegibilidade para crédito
                VerificarElegibilidadeCredito(salario);

                // Informações adicionais baseadas no salário
                ExibirInformacoesAdicionais(salario);
            }
        }
        else
        {
            Console.WriteLine("\t\nEntrada inválida! Digite apenas números (use vírgula para decimais).");
        }

        // Pausa para ver o resultado no console
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static string ClassificarFaixaSalarial(decimal salario)
    {
        decimal salarioMinimo = 1412.00m; // Salário mínimo 2024

        if (salario <= salarioMinimo)
            return "Até 1 salário mínimo";
        else if (salario <= salarioMinimo * 2)
            return "Entre 1 e 2 salários mínimos";
        else if (salario <= salarioMinimo * 5)
            return "Entre 2 e 5 salários mínimos";
        else if (salario <= salarioMinimo * 10)
            return "Entre 5 e 10 salários mínimos";
        else if (salario <= salarioMinimo * 20)
            return "Entre 10 e 20 salários mínimos";
        else
            return "Acima de 20 salários mínimos";
    }

    static void VerificarElegibilidadeCredito(decimal salario)
    {
        Console.WriteLine("\n\t ELEGIBILIDADE PARA CRÉDITO");

        if (salario >= 5000)
        {
            Console.WriteLine(" Elegível para crédito pessoal Premium");
            Console.WriteLine(" Elegível para financiamento imobiliário");
            Console.WriteLine(" Elegível para cartão de crédito Platinum");
        }
        else if (salario >= 3000)
        {
            Console.WriteLine(" Elegível para crédito pessoal");
            Console.WriteLine(" Elegível para financiamento de veículos");
            Console.WriteLine(" Elegível para cartão de crédito Gold");
        }
        else if (salario >= 1500)
        {
            Console.WriteLine(" Elegível para crédito básico");
            Console.WriteLine(" Elegível para cartão de crédito básico");
            Console.WriteLine("Financiamentos sujeitos à análise mais rigorosa");
        }
        else
        {
            Console.WriteLine("Crédito limitado");
            Console.WriteLine("Apenas produtos básicos disponíveis");
        }
    }

    static void ExibirInformacoesAdicionais(decimal salario)
    {
        Console.WriteLine("\n\t INFORMAÇÕES ADICIONAIS");

        // Cálculo de limite sugerido para cartão de crédito (30% do salário)
        decimal limiteCartao = salario * 0.30m;
        Console.WriteLine($"Limite sugerido para cartão: {limiteCartao:C}");

        // Valor máximo recomendado para financiamento (30% do salário)
        decimal parcelaMaxima = salario * 0.30m;
        Console.WriteLine($"Parcela máxima recomendada: {parcelaMaxima:C}");

        // Classificação socioeconômica simplificada
        if (salario <= 1412)
            Console.WriteLine("Classe: E (Baixa renda)");
        else if (salario <= 2824)
            Console.WriteLine("Classe: D (Baixa-média renda)");
        else if (salario <= 7062)
            Console.WriteLine("Classe: C (Média renda)");
        else if (salario <= 14124)
            Console.WriteLine("Classe: B (Média-alta renda)");
        else
            Console.WriteLine("Classe: A (Alta renda)");
    }
}