using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Tapşırıq nömrəsini daxil edin (1-10): ");
        int secim = int.Parse(Console.ReadLine());

        switch (secim)
        {
            case 1: Tapsiriq1(); break;
            case 2: Tapsiriq2(); break;
            case 3: Tapsiriq3(); break;
            case 4: Tapsiriq4(); break;
            case 5: Tapsiriq5(); break;
            case 6: Tapsiriq6(); break;
            case 7: Tapsiriq7(); break;
            case 8: Tapsiriq8(); break;
            case 9: Tapsiriq9(); break;
            case 10: Tapsiriq10(); break;
            default: Console.WriteLine("Belə tapşırıq yoxdur"); break;
        }
    }

    // 1. 1-100 arasındakı cüt ədədlərin cəmi
    static void Tapsiriq1()
    {
        int cem = 0;
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
                cem += i;
        }
        Console.WriteLine("Cüt ədədlərin cəmi: " + cem);
    }

    // 2. Sadə yoxsa mürəkkəb
    static void Tapsiriq2()
    {
        Console.Write("Ədəd: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 2)
        {
            Console.WriteLine("Nə sadə, nə mürəkkəbdir");
            return;
        }

        bool sadedir = true;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                sadedir = false;
                break;
            }
        }

        if (sadedir) Console.WriteLine("Sadədir");
        else Console.WriteLine("Mürəkkəbdir");
    }

    // 3. Ədədin mərtəbələri
    static void Tapsiriq3()
    {
        Console.Write("Ədəd: ");
        int n = int.Parse(Console.ReadLine());

        int mertebe = 1;
        while (n > 0)
        {
            int reqem = n % 10;
            Console.WriteLine(mertebe + " mərtəbəsi: " + reqem);
            n = n / 10;
            mertebe *= 10;
        }
    }

    // 4. 2-nin qüvvətidirmi
    static void Tapsiriq4()
    {
        Console.Write("Ədəd: ");
        int n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Qüvvəti deyil");
            return;
        }

        while (n % 2 == 0)
            n = n / 2;

        if (n == 1) Console.WriteLine("Qüvvətidir");
        else Console.WriteLine("Qüvvəti deyil");
    }

    // 5. 1-dən M-ə qədər 3-ə bölünənlərin sayı
    static void Tapsiriq5()
    {
        Console.Write("M: ");
        int m = int.Parse(Console.ReadLine());

        int say = 0;
        for (int i = 1; i <= m; i++)
        {
            if (i % 3 == 0)
                say++;
        }
        Console.WriteLine("3-ə bölünənlərin sayı: " + say);
    }

    // 6. n ədədinin bölənləri
    static void Tapsiriq6()
    {
        Console.Write("n: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            if (n % i == 0)
                Console.Write(i + " ");
        }
        Console.WriteLine();
    }

    // 7. 0 ilə x arasında y-ə bölünən ən böyük ədəd
    static void Tapsiriq7()
    {
        Console.Write("x: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("y: ");
        int y = int.Parse(Console.ReadLine());

        int netice = -1;
        if (y != 0)
        {
            for (int i = x; i > 0; i--)
            {
                if (i % y == 0)
                {
                    netice = i;
                    break;
                }
            }
        }
        Console.WriteLine(netice);
    }

    // 8. 3 rəqəmli ədədin rəqəmlərinin hasili
    static void Tapsiriq8()
    {
        Console.Write("3 rəqəmli ədəd: ");
        int n = int.Parse(Console.ReadLine());

        int yuzluk = n / 100;
        int onluq = (n / 10) % 10;
        int teklik = n % 10;

        Console.WriteLine("Hasil: " + (yuzluk * onluq * teklik));
    }

    // 9. 3 məhsuldan ən ucuzu pulsuz
    static void Tapsiriq9()
    {
        Console.Write("1-ci məhsulun qiyməti: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("2-ci məhsulun qiyməti: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("3-cü məhsulun qiyməti: ");
        double c = double.Parse(Console.ReadLine());

        double enUcuz = a;
        if (b < enUcuz) enUcuz = b;
        if (c < enUcuz) enUcuz = c;

        Console.WriteLine("Ödəniləcək məbləğ: " + (a + b + c - enUcuz) + " manat");
    }

    // 10. X, Y, Z-nin ən kiçiyi
    static void Tapsiriq10()
    {
        Console.Write("X: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Y: ");
        int y = int.Parse(Console.ReadLine());
        Console.Write("Z: ");
		int z =int.Parse(Console.ReadLine());
		
		int enKicik = x;
		if (y < enKicik) enKicik = y;
		if (z < enKicik) enKicik = z;
		
		Console.WriteLine("En kicik: " + enKicik);
	}
}
