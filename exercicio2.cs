public static class exercicio2
{
    public static void Executar()
    {
        Console.Clear();
        Console.Write("Informe a temperatura em Celsius (°C): ");
        double celsius = double.Parse(Console.ReadLine()!);

        // TODO: corrigir o cálculo abaixo (bug)
        double fahrenheit = (celsius * 9/5) + 32;

        Console.WriteLine($"Temperatura em Fahrenheit (°F): {fahrenheit:F2}");
    }
    
}