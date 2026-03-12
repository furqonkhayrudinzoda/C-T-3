// //1
// int FindMid(int a, int b, int c)
// {
//     int normal = 0;
//     if(a>b && a<c || a<b && a>c )normal = a;
//     if(b>a && b<c || b<a && b>c )normal = b;
//     if(c>a && c<b || c<a && c>b )normal = c;
//     return normal;

// }
// System.Console.WriteLine(FindMid(7, 4, 5));


// //2
// bool Add(int a,int b)
// {
// if(a>0 && b>0 || a<0 && b<0)return true;

// else return false;
// }
// Console.WriteLine(Add(-7,10));


// //3
// int n = Convert.ToInt32(Console.ReadLine());
// int cnt = 0;
// for(int i = n; i > 0;i/=10)
// {
//     cnt++;
// }
// int mid = cnt / 2;
// for(int i=1; i<=mid;i++)
// {
//     n/=10;
// }
// Console.WriteLine(n%10);


// //4
// bool Palindrome(string strin,int sarwavi,int tamomwavi)
// {
//     if(sarwavi>=tamomwavi)return true;
//     else if (strin[sarwavi] != strin[tamomwavi])return false;

//     return Palindrome(strin,sarwavi+1,tamomwavi-1);
// }
// string text = "RADAR";
// bool result =Palindrome(text, 0, text.Length - 1);

// if(result)
// {
//     Console.WriteLine("In Palindrom hast");
// }
// else
// {
//     Console.WriteLine("In Palindrom nest");
// }


// //5
// int Jam(int a)
// {
//     if(a < 10)return a;
//     else
//     {
//         return a % 10 + Jam(a/10);
//     }
// }
// Console.WriteLine(Jam(123));


// //6
// void Return(string a,int oxir)
// {
//     if(oxir == -1)return;
//     Console.Write(a[oxir]);
//     Return(a,oxir-1);
// }
// string text = "Hello";
// Return(text,text.Length - 1);


// //7
// int Daraja(int a, int b)
// {
//     if (b == 0)
//     {
//         return 1;
//     }
//     if (b < 0)
//     {
//         return 1;
//     }
// return a*Daraja(a,b-1);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// Console.Write(Daraja(a,b));


// //8
// int Fibonacci(int f)
// {
//     if (f == 0) return 0;
//     if (f == 1) return 1;
//     return Fibonacci(f - 1) + Fibonacci(f - 2);
// }

// Console.Write("Input number of terms for the Fibonacci series: ");
// int f = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine();

// Console.WriteLine("The Fibonacci series of " + f + " terms is :");

// for (int i = 0; i < f; i++)
// {
//     Console.Write(Fibonacci(i) + " ");
// }