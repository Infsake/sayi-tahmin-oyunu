Random random = new Random();
int randomNumber = random.Next(1, 101);
int tahmin = 0;
int can = 5;
while ((can > 0) &&(tahmin != randomNumber))
{
        Console.WriteLine("1 ile 100 arasında bir sayı tahmin edin:");
        tahmin = Convert.ToInt32(Console.ReadLine());
    if (tahmin < randomNumber)
    {
        Console.WriteLine("Yukarı!");
        can--;
    }
    else if (tahmin > randomNumber)
    {
        Console.WriteLine("Aşağı!");
        can--;
    }

}

if (tahmin == randomNumber)
{
    Console.WriteLine("Tebrikler! Doğru tahmin ettiniz.");
}
else if (can == 0)
{
    Console.WriteLine("Maalesef, hakkınız bitti. Doğru sayı: " + randomNumber);
}