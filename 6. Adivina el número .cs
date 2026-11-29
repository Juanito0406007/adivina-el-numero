using System.Globalization;

int intentosMaximos;
int rangoMaximo;
string nombreDificultad;
int opcionDificultad;
decimal secreto;
decimal numero;
bool acerto = false;
CultureInfo culturaEspanola = CultureInfo.GetCultureInfo("es-ES");

Console.WriteLine("Selecciona la dificultad:");
Console.WriteLine("1. Fácil: 50 números, 4 intentos");
Console.WriteLine("2. Medio: 100 números, 7 intentos");
Console.WriteLine("3. Difícil: 150 números, 10 intentos");
Console.WriteLine("4. Imposible: 200 números, 10 intentos");
Console.WriteLine("5. Pesadilla: 250 números, 13 intentos");
Console.WriteLine("6. Extremo: 300 números, 16 intentos");
Console.WriteLine("7. Especial: 200 números con decimales, 12 intentos");
Console.Write("Opción (1-7): ");

while (!int.TryParse(Console.ReadLine(), out opcionDificultad) ||
       opcionDificultad < 1 ||
       opcionDificultad > 7)
{
    Console.Write("Opción inválida. Elige un número del 1 al 7: ");
}

switch (opcionDificultad)
{
    case 1:
        nombreDificultad = "Fácil";
        rangoMaximo = 50;
        intentosMaximos = 4;
        break;
    case 2:
        nombreDificultad = "Medio";
        rangoMaximo = 100;
        intentosMaximos = 7;
        break;
    case 3:
        nombreDificultad = "Difícil";
        rangoMaximo = 150;
        intentosMaximos = 10;
        break;
    case 4:
        nombreDificultad = "Imposible";
        rangoMaximo = 200;
        intentosMaximos = 10;
        break;
    case 5:
        nombreDificultad = "Pesadilla";
        rangoMaximo = 250;
        intentosMaximos = 13;
        break;
    case 6:
        nombreDificultad = "Extremo";
        rangoMaximo = 300;
        intentosMaximos = 16;
        break;
    default:
        nombreDificultad = "Especial";
        rangoMaximo = 200;
        intentosMaximos = 12;
        break;
}

secreto = opcionDificultad == 7
    ? Random.Shared.Next(10, rangoMaximo * 10 + 1) / 10m
    : Random.Shared.Next(1, rangoMaximo + 1);
string rangoMostrado = opcionDificultad == 7 ? "1,0 y 200,0" : $"1 a {rangoMaximo}";
Console.WriteLine($"\nDificultad {nombreDificultad}: adivina un número entre {rangoMostrado}.");

for (int i = 1; i <= intentosMaximos; i++)
{
    string indicacion = opcionDificultad == 7
        ? "Número (usa coma decimal, por ejemplo 12,5): "
        : $"Número (1 a {rangoMaximo}): ";
    Console.Write($"Intento {i} de {intentosMaximos}. {indicacion}");

    bool numeroValido;
    if (opcionDificultad == 7)
    {
        numeroValido = decimal.TryParse(
            Console.ReadLine(),
            NumberStyles.AllowLeadingWhite |
            NumberStyles.AllowTrailingWhite |
            NumberStyles.AllowDecimalPoint,
            culturaEspanola,
            out numero);
    }
    else if (int.TryParse(Console.ReadLine(), out int numeroEntero))
    {
        numero = numeroEntero;
        numeroValido = true;
    }
    else
    {
        numero = 0;
        numeroValido = false;
    }

    if (!numeroValido || numero < 1 || numero > rangoMaximo)
    {
        string rangoError = opcionDificultad == 7 ? "1,0 a 200,0 usando coma decimal" : $"1 a {rangoMaximo}";
        Console.WriteLine($"Dato inválido. Ingresa un número de {rangoError}.");
        i--;
        continue;
    }

    if (numero == secreto)
    {
        acerto = true;
        Console.WriteLine($"¡Correcto! Lo lograste en {i} intento(s).");
        break;
    }
    else if (numero < secreto)
    {
        Console.WriteLine("Es mayor.");
    }
    else
    {
        Console.WriteLine("Es menor.");
    }
}

if (!acerto)
{
    string secretoMostrado = opcionDificultad == 7
        ? secreto.ToString("0.0", culturaEspanola)
        : secreto.ToString("0", CultureInfo.InvariantCulture);
    Console.WriteLine($"Se acabaron los intentos. El número era {secretoMostrado}.");
}
