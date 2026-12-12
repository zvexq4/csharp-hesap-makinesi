double sayi1;
double sayi2;
string? islem;
List<string> gecmis = new List<string>();

while (true)
{
    Console.WriteLine("---------------------------------");
    Console.WriteLine("hangi işlem yapılıcak +,-,*,/ veya çıkmak için q geçmiş için g");
    Console.WriteLine("---------------------------------");
    islem = Console.ReadLine();
    if (islem == "q")
    {
        break;
    }
    else if (islem == "g")
    {
        foreach (string kayit in gecmis)
        {
            Console.WriteLine(kayit);
        }
        Console.WriteLine("geçmişi silmek için t");
        string? kont = Console.ReadLine();
        if (kont == "t")
        {
            if (gecmis.Count == 0)
            {
                Console.WriteLine("henüz işlem yok (silinecek bişey de yok ) ");
                continue;
            }
            gecmis.Clear();
            Console.WriteLine("geçmiş başarıyla temizlendi ");
        }
        continue; //sayı sormadan başa dön 
    }
    sayi1 = SayiOku("Bir sayı giriniz");
    sayi2 = SayiOku("bir sayı daha giriniz");
    switch (islem)
    {
        case "+":
            Console.WriteLine($"Toplam {sayi1 + sayi2}");
            gecmis.Add($"{sayi1} + {sayi2} = {sayi1 + sayi2}");
            break;
        case "-":
            Console.WriteLine($"Fark {sayi1 - sayi2}");
            gecmis.Add($"{sayi1} - {sayi2} = {sayi1 - sayi2}");
            break;
        case "*":
            Console.WriteLine($"Çarpım {sayi1 * sayi2}");
            gecmis.Add($"{sayi1} * {sayi2} = {sayi1 * sayi2}");
            break;
        case "/":
            if (sayi2 == 0)
            {
                Console.WriteLine("sıfıra bölümez");
            }
            else
            {
                Console.WriteLine($"Bölüm {sayi1 / sayi2}");
                gecmis.Add($"{sayi1} / {sayi2} = {sayi1 / sayi2}");
            }
            break;
        default:
            Console.WriteLine("geçersiz işlem girdiniz");
            break;
    }
}
Console.WriteLine("Program kapandı, görüşürüzz");
static double SayiOku(string Mesaj)
{
    double sayi;
    Console.WriteLine(Mesaj);
    while (!double.TryParse(Console.ReadLine(), out sayi))
    {
        Console.WriteLine("geçersiz sayı girdiniz tekrar deneyiniz");
    }
    return (sayi);
}