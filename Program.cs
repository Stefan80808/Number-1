int[] chests = { 10, 50, 0, 120, 35, 5 };
int total_amount = 0;
int max_amount = 0;
foreach (int chest in chests)
{
    total_amount += chest;

    Console.WriteLine(total_amount);
    max_amount = chest;
}
Console.WriteLine(total_amount);
Console.WriteLine(max_amount);