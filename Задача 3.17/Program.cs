
Console.Write("Введите двузначное число: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = (y / 10);
double p = Math.Round(o, 0) - 1;
double n;
n = y % 10;
double b = Math.Round(n, 0);
double u;
u = p + b;
double r = Math.Round(u, 0);

if (y > 9 & y < 100)
{
    Console.WriteLine($"Сумма равна: {u}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}