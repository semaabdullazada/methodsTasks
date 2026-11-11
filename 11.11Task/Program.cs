//Console.WriteLine("Hello, World!");


//-------------------------------TASK1

// void PrintBookLabel(string name, string author)
//{
//    Console.WriteLine($"Kitabin adi {name}, Kitabin muellifi {author}");
//}

//PrintBookLabel("Bir gencin manifesti" , "C.Memmedquluzada");


//string CreateBookLabel(string name, string author)
//{
//    return name+"\n"+author;
//}
//Console.WriteLine(CreateBookLabel( "Bir gencin manifesti", "C.Memmedquluzada"));

//-------------------------------TASK2

//void PrintOrderTotal(int price,int count)
//{
//    Console.WriteLine($"Umumi mebleg {price * count} azndir");
//}
//PrintOrderTotal(12, 2);


//int CalculateTotal(int price,int count)
//{
//    return price * count;
//}
//int result = CalculateTotal(12, 4);
//Console.WriteLine($"Toplam mebleg - {result}");


//-------------------------------TASK3


//PrintSavingsPlan(4);
//void PrintSavingsPlan(int dayCount)
//{

//    int sum = 0;
//    for (int i = 1; i <= dayCount; i++)
//    {
//        Console.Write($"{i}-ci gun yigilan meblegi daixl edin: ");
//        int dailySaving = int.Parse(Console.ReadLine());
//        sum += dailySaving;
//        Console.WriteLine($"{i}-ci gun ucun mebleg {dailySaving} azndir");
//    }
//    Console.WriteLine($"Umumi mebleg {sum} azndir");
//}

//Console.WriteLine(CreateSavingsPlan(2));
//string CreateSavingsPlan(int dayCount)
//{
//    int sum = 0;

//    string result = " ";

//    for (int i = 1; i <= dayCount; i++)
//    {
//        Console.Write($"{i}-ci gun yigilan mebleg: ");
//        int amount = int.Parse( Console.ReadLine() );


//        result += $"{i}-ci gun: {amount} AZN\n";
//    }
//    return result;
//}


//-------------------------------TASK4 
////Task 4 - void


//bool IsValidPass(string password)
//{
//    return (password.Length >= 8 && password.Any(char.IsDigit));

//}

//GetPassword("1212121");
//GetPassword("12121212@");
//void GetPassword(string password)
//{
//    if (IsValidPass(password))
//    {
//        Console.WriteLine("Sifre uygundur");
//    }
//    else
//    {
//        Console.WriteLine("Sifre uygun deyil");
//    }
//}


////Task 4 - return

//bool IsValidPassword(string password)
//{ if(IsValidPass(password) == true)
//    {
//        Console.WriteLine("True");
//        return true;

//    }
//    else
//    {
//        Console.WriteLine("False");
//        return false;
//    }
//}

//IsValidPassword("1232312@1");



//-------------------------------TASK5
////Task 5 - void

//int[] ages = { 10, 25, 70, 15 };

//PrintReceipt(ages);


//decimal GetTicketPrice(int age)
//{
//    if (age < 12)
//        return 4;
//    else if (age <= 64)
//        return 8;
//    else
//        return 6;
//}


//decimal CalculateGroupTotal(int[] ages)
//{
//    decimal total = 0;

//    foreach (int age in ages)
//    {
//        total += GetTicketPrice(age);
//    }

//    return total;
//}


//void PrintReceipt(int[] ages)
//{
//    Console.WriteLine($"Bilet sayi: {ages.Length}");
//    Console.WriteLine($"Umumi mebleg: {CalculateGroupTotal(ages)} AZN");
//}