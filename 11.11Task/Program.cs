// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


//-------------------------------TASK1

// void PrintBookLabel(string name, string author)
//{
//    Console.WriteLine($"Kitabin adi {name}, Kitabin muellifi {author}");
//}

//PrintBookLabel("C.Memmedquluzada", "Bir gencin manifesti");


//string CreateBookLabel(string name, string author)
//{
//    return name+"\n"+author;
//}
//Console.WriteLine(CreateBookLabel("C.Memmedquluzada", "Bir gencin manifesti"));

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


PrintSavingsPlan(4);
void PrintSavingsPlan(int dayCount)
{

    int sum = 0;
    for (int i = 1; i <= dayCount; i++)
    {
        Console.Write($"{i}-ci gun yigilan meblegi daixl edin: ");
        int dailySaving = int.Parse(Console.ReadLine());
        sum += dailySaving;
        Console.WriteLine($"{i}-ci gun ucun mebleg {dailySaving} azndir");
    }
    Console.WriteLine($"Umumi mebleg {sum} azndir");
}

Console.WriteLine(CreateSavingsPlan(2));
string CreateSavingsPlan(int dayCount)
{
    int sum = 0;

    string result = " ";

    for (int i = 1; i <= dayCount; i++)
    {
        Console.Write($"{i}-ci gun yigilan mebleg: ");
        int amount = int.Parse( Console.ReadLine() );

        
        result += $"{i}-ci gun: {amount} AZN\n";
    }
    return result;
}
