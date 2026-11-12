// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System.Security.AccessControl;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;


#region Sual1
//PrintBookLabel("Bir gəncin manifesti", "C. Məmmədquluzadə");
//Console.WriteLine(CreateBookLabel("Bir gəncin manifesti", "C. Məmmədquluzadə "));


//void PrintBookLabel(string bookName, string author)
//{
//    Console.WriteLine($"Kitabin adi - {bookName}\nkitabının müəllifi - {author}");
//}

//string CreateBookLabel(string bookName,string author)
//{
//    return "Kitabin adi - " + bookName + "\n" + "Kitabinin muellifi - " + author;
//}
#endregion

#region Sual2

//PrintOrderTotal(12.2d, 4);
//Console.WriteLine(CalculateTotal(12.3m, 4));
//void PrintOrderTotal(double priceOfProduct, int countOfProduct)
//{
//    Console.WriteLine("Mehsulun umumi meblegi - " + (priceOfProduct * countOfProduct));
//}

//string CalculateTotal(decimal priceOfProduct, int countOfProduct)
//{
//    return $"Mesulun umumi meblegi - {priceOfProduct*countOfProduct}";
//}

#endregion

#region Sual3

//PrintSavingPlan(2);

//void PrintSavingPlan(int dayOfCount)
//{
//    int[] amounts = new int[dayOfCount];

//    for (int i = 0; i < dayOfCount; i++)
//    {
//        Console.Write($"{i + 1} - ci gun ucun yigilan mebleg :");
//        amounts[i] = int.Parse(Console.ReadLine());
//    }
//    Console.WriteLine("netice");
//    for (int i = 0; i < dayOfCount; i++)
//    {
//        Console.WriteLine($"{i + 1}ci gununde yigilan mebleg {amounts[i]} qederdir");
//    }
//}

//int[] CreateSavingsPlan(int dayOfCount)
//{
//    int[] amounts = new int[dayOfCount];
//    for (int i = 0; i < dayOfCount; i++)
//    {
//        Console.Write($"{i + 1} ci gun ucun mebleg - ");
//        amounts[i] = int.Parse(Console.ReadLine());
//    }
//    return amounts;

//}


//int[] amounts = CreateSavingsPlan(3);
//for (int i = 0; i < amounts.Length; i++)
//{
//    Console.WriteLine($"{i + 1}-ci gun yigilan mebleg {amounts[i]}");
//}
#endregion

#region Sual4

//PrintPasswordResult("123789012#");

//void PrintPasswordResult(string password)
//{
//    if (password.Length > 8 && password.Any(char.IsDigit))
//    {
//        Console.WriteLine("Sifre uygundur");
//    }
//    else
//    {
//        Console.WriteLine("Uygun deyil");
//    }
//}

//Console.WriteLine(IsValidPassword("7$234"));

//bool IsValidPassword(string password)
//{
//    if (password.Length > 8 && password.Any(char.IsDigit))
//    {
//        return true;
//    }
//    else
//    {
//        return false;
//    }
//}
#endregion

#region Sual5
//void PrintReceipt (int countOfSpectator)
//{
//    int[] age = new int[countOfSpectator];
//    int totalPrice = 0;


//    for(int i = 0; i < countOfSpectator; i++)
//    {
//        Console.Write($"{i+1} -ci tamasacinin yasi - ");
//        age[i]= int.Parse(Console.ReadLine () );
//        int sum = 0;
//        int ticketPrice = 0;

//        if (age[i]<12)
//        {
//            ticketPrice = 4;

//        }else if (age[i] < 64)
//        {
//            ticketPrice = 8;
//        }
//        else 
//        { 
//            ticketPrice = 6; 
//        }    
//        totalPrice+= ticketPrice;
//    }
//        Console.WriteLine($"Bilet sayi {age.Length}");
//        Console.WriteLine($"{totalPrice}");
//}

//PrintReceipt(3);



//decimal GetTicketPrice(int age)
//{
//    decimal ticketPrice = 0;
//    if (age < 12)
//    {
//        return ticketPrice = 4;
//    }
//    else if (age < 64)
//    {
//        return ticketPrice = 8;
//    }
//    else
//    {
//        return ticketPrice = 6;
//    }
//}

//Console.WriteLine("Bileti  qiymet " + GetTicketPrice(123) +" azndir");



//int[] ages = { 12, 13, 46, 654 };
//decimal result = CalculateGroupTotal(ages);
//Console.WriteLine($"Toplam biletin cemi - {result} azndir");

//decimal CalculateGroupTotal(int[] ages)
//{
//   decimal total = 0;
//    for (int i = 0; i < ages.Length; i++)
//    {
//        total += GetTicketPrice(ages[i]);
//    }
//    return total;
//}

#endregion

#region Sual6


//void arr(int[] arr)
//{

//    double sum = 0;
//    double average = 0;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        sum += arr[i];
//    }
//        average = sum / arr.Length;
//    Console.WriteLine(average);
//}
//arr([1, 38,2,4,5]);



//double CalculateAverage(int[] arr)
//{
//    double sum = 0;
//    double average = 0;

//    for(int i = 0; i < arr.Length; i++)
//    {
//        sum += arr[i];
//        average = sum / arr.Length;
//    }
//    return average;
//}

//Console.WriteLine(CalculateAverage(new int[] {12,13,3}));
//Console.WriteLine($"{CalculateAverage(new int[] {12,13,3}):F2}");

#endregion

#region Sual7

//PrintWithNegativesReplaced(new int[] { 12,-23,42});
//void PrintWithNegativesReplaced(int[] arr)
//{
//    for(int i = 0; i < arr.Length; i++)
//    {
//        if(arr[i] < 0)
//        {
//            arr[i] = 0;

//        }
//    }

//    for (int i = 0; i < arr.Length; i++)
//    {
//        Console.Write(arr[i] + " ");
//    }
//}


//int[] result = ReplaceNegativesWithZero(new int[] { 12, -4,8,-8, 12 });
//foreach (int i in result)
//{
//    Console.Write(i+" ");
//}
//int[] ReplaceNegativesWithZero(int[] arr)
//{
//    int[] newArray = new int[arr.Length];

//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] < 0)
//        {
//            newArray[i] = 0;
//        }
//        else
//        {
//            newArray[i] += arr[i];
//        }
//    }
//    return newArray;
//}


#endregion

#region Sual8
//void PrintTemperatureChanges(int[] arr)
//{
//    int[] dayTemp = new int[arr.Length - 1];

//    for (int i = 0; i < arr.Length - 1; i++)
//    {
//        dayTemp[i] = arr[i + 1] - arr[i];
//    }

//    foreach (int day in dayTemp)
//    {
//        Console.WriteLine(day);
//    }
//}

//PrintTemperatureChanges(new int[] { 12, 23, 3});


//int[] result = GetTemperatureChanges(new int[] { 12, 23, 34 });
//foreach (int i in result)
//{
//    Console.WriteLine(i);
//}
//int [] GetTemperatureChanges(int[] temperatureChanges)
//{
//    int[] arr=new int[temperatureChanges.Length-1];

//    for(int i = 0; i < temperatureChanges.Length - 1; i++)
//    {
//        arr[i] = temperatureChanges[i+1] - temperatureChanges[i];
//    }
//    return arr;
//
#endregion