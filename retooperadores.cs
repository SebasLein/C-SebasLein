using System;

class Program
{
    static void Main()
    {
        // 1. Variables iniciales
        int width = 7;
        int height = 5;

        // 2 y 3. Área y perímetro inicial
        int area = width * height;
        int perimeter = 2 * width + 2 * height;

        // 4. Incrementar width en 3
        width += 3;

        // 5. Decrementar height en 2
        height -= 2;

        // 6. Recalcular área y perímetro
        area = width * height;
        perimeter = 2 * width + 2 * height;

        // 7. Mostrar resultados finales
        Console.WriteLine($"Width final: {width}");
        Console.WriteLine($"Height final: {height}");
        Console.WriteLine($"Area final: {area}");
        Console.WriteLine($"Perimeter final: {perimeter}");
    }
}
