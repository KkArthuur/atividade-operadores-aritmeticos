public static class exercicio4
{
    public static void Executar()
    {
        Console.Clear();
        Console.Write("Digite o valor de x: ");
        double x = double.Parse(Console.ReadLine()!);
        
        Console.Write("Digite o valor de y: ");
        double y = double.Parse(Console.ReadLine()!);
        
        Console.WriteLine($"O Valor antigo de x é {x} e o de y é {y}");
        (x, y) = (y, x);

        Console.WriteLine($"O Valor novo de x é {x} e o de y é {y}");
    }
}