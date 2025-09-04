using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace Задание_пары
//{
//    internal class Program                    //1.1
//    {
//        static void PrintName(string name)
//        {
//            Console.WriteLine($"Привет,{name}!");

//        }
//        static void Main()
//        {
//            PrintName("Иван");
//        }
//    }
//}
//class Program                                 //1.1
//{
//    static void PrintName(string name)
//    {
//        Console.WriteLine($"Привет,{name}!");

//    }
//    static void Main()
//    {
//        Console.Write("Введите ваше имя:");
//        string userName = Console.ReadLine();
//        PrintName(userName);
//    }
//}

//class Program                                 //1.2
//{
//    static int Square(int number)
//    {
//        return number * number;
//    }

//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        string inputString = Console.ReadLine();

//        // Пробуем преобразовать строку в число
//        if (int.TryParse(inputString, out int inputNumber))
//        {
//            int result = Square(inputNumber);
//            Console.WriteLine($"Квадрат числа {inputNumber} равен {result}");
//        }
//        else
//        {
//            Console.WriteLine("Ошибка: нужно ввести целое число!");
//        }
//    }
//}


//class Program                                 //1.3
//{
//    static void PrintName(string name)
//    {
//        Console.WriteLine($"Привет, {name}!");
//    }

//    static int Square(int number)
//    {
//        return number * number;
//    }
//    static void Main()
//    {

//        Console.Write("Введите имя: ");
//        string userName = Console.ReadLine();
//        PrintName(userName);

//        Console.Write("Введите число: ");
//        string inputString = Console.ReadLine();

//        if (int.TryParse(inputString, out int inputNumber))
//        {
//            int result = Square(inputNumber);
//            Console.WriteLine($"Квадрат числа {inputNumber} равен {result}");
//        }
//        else
//        {
//            Console.WriteLine("Ошибка: нужно ввести целое число!");
//        }
//    }
//}

//class Program                                //2.1
//{

//    static int MaxNumber(int a, int b)
//    {
//        if (a > b)
//            return a;
//        else
//            return b;
//    }

//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = int.Parse(Console.ReadLine());

//        int max = MaxNumber(a, b);
//        Console.WriteLine($"Большее число: {max}");
//    }
//}



//class Program                                 //2.2
//{

//    static bool IsEven(int n)
//    {
//        return n % 2 == 0;
//    }

//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        int number = int.Parse(Console.ReadLine());

//        bool result = IsEven(number);

//        if (result)
//            Console.WriteLine($"{number} — чётное число");
//        else
//            Console.WriteLine($"{number} — нечётное число");
//    }
//}




//class Program                                //2.3
//{

//    static int MaxNumber(int a, int b)
//    {
//        if (a > b)
//            return a;
//        else
//            return b;
//    }


//    static bool IsEven(int n)
//    {
//        return n % 2 == 0;
//    }

//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = int.Parse(Console.ReadLine());


//        int max = MaxNumber(a, b);
//        Console.WriteLine($"Большее число: {max}");


//        bool isEven = IsEven(max);

//        if (isEven)
//            Console.WriteLine($"Число {max} является чётным.");
//        else
//            Console.WriteLine($"Число {max} является нечётным.");
//    }
//}


//class Program                     //3.1
//{

//    static long Factorial(int n)
//    {
//        long result = 1;

//        for (int i = 1; i <= n; i++)
//        {
//            result *= i;
//        }

//        return result;
//    }

//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        int number = int.Parse(Console.ReadLine());

//        if (number < 0)
//        {
//            Console.WriteLine("Ошибка: факториал определён только для неотрицательных чисел!");
//        }
//        else
//        {
//            long fact = Factorial(number);
//            Console.WriteLine($"Факториал числа {number} равен {fact}");
//        }
//    }
//}



//class Program                   // domachka 2
//{

//    static string ReverseString(string s)
//    {
//        char[] chars = s.ToCharArray();
//        Array.Reverse(chars);
//        return new string(chars);
//    }

//    static void Main()
//    {
//        Console.Write("Введите строку: ");
//        string input = Console.ReadLine();

//        string reversed = ReverseString(input);
//        Console.WriteLine($"Перевёрнутая строка: {reversed}");
//    }
//}



//class Program                         //domachka 1
//{
//    static int SumArray(int[] arr)
//    {
//        int sum = 0;
//        for (int i = 0; i < arr.Length; i++)
//        {
//            sum += arr[i];
//        }
//        return sum;
//    }

//    static void Main()
//    {
//        int[] numbers = { 1, 2, 3, 4, 5 };
//        int result = SumArray(numbers);
//        Console.WriteLine("Сумма элементов массива: " + result);
//    }
//}



//class Program                    // domachka 3
//{
//    static bool IsPrime(int n)
//    {
//        if (n <= 1) return false; 
//        if (n == 2) return true;  
//        if (n % 2 == 0) return false; 

//        // Проверяем делители от 3 до √n
//        for (int i = 3; i * i <= n; i += 2)
//        {
//            if (n % i == 0)
//                return false;
//        }

//        return true;
//    }

//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        int number = int.Parse(Console.ReadLine());

//        if (IsPrime(number))
//            Console.WriteLine($"{number} — простое число");
//        else
//            Console.WriteLine($"{number} — не простое число");
//    }
//}
