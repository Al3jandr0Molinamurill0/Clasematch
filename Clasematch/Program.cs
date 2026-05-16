/*//potenciacion de un numero
int numero = 4;
double numero2 = 50.23;
Console.WriteLine("Potenciacion: "+ Math.Pow(numero, 3));//raiz cuadrada de un numero
Console.WriteLine("Raiz cuadrada: "+ Math.Sqrt(numero));//valor absoluto de un numero
Console.WriteLine("Valor absoluto: "+ Math.Abs(numero));//redondeo de un numero
Console.WriteLine("Valor redondeado: " + Math.Ceiling(numero2));
Console.WriteLine("redondeo hacia arria: "+ Math.Floor(numero2));
Console.WriteLine("redondeo normal: "+ Math.Round(numero2));
Console.WriteLine("Valor maximo: "+ Math.Max(numero, numero2));
Console.WriteLine("Valor minimo: "+ Math.Min(numero, numero2));
Console.WriteLine("Valor de PI: " + Math.PI);

Console.ReadKey();*/

Console.WriteLine("Indique el radio del circulo: ");
double radio = Convert.ToDouble(Console.ReadLine());
double area = Math.PI * Math.Pow(radio, 2);
Console.WriteLine("El area del circulo es: " + Math.Round(area));

Console.ReadKey();