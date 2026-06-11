// Task 1

// int n = Convert.ToInt32(Console.ReadLine());

// void number(int n)
// {
//     if (n == 0)
//     {
//         return;
//     }
//     number(n - 1);
//     Console.Write(n + " ");
// }
// number(n);

// Task 2

// int n = Convert.ToInt32(Console.ReadLine());

// void number(int n)
// {
//     if(n == 0)
//     {
//         return;
//     }
//     Console.Write(n + " ");
//     number(n-1);
// }
// number(n);

// Task 3

// int n = Convert.ToInt32(Console.ReadLine());

// int sum(int n)
// {
//     if (n == 0)
//     {
//         return 0;
//     }
//     return n + sum(n-1);
// }
// Console.WriteLine(sum(n));

// Task 4

// int n = Convert.ToInt32(Console.ReadLine());

// void number(int n)
// {
//     if (n == 0)
//     {
//         return;
//     }
//     number(n/10);
//     Console.Write(n%10 + " ");  
// }
// number(n);

// Task 5

// int n = Convert.ToInt32(Console.ReadLine());

// int count(int n)
// {
//     if (n == 0)
//     {
//         return 0;
//     }
//     return 1 + count(n / 10);
// }
// Console.Write(count(n));

// Task 6

// int start = Convert.ToInt32(Console.ReadLine());
// int end = Convert.ToInt32(Console.ReadLine());

// void even(int start, int end)
// {
//     if (start > end)
//     {
//         return;
//     }
//     if (start % 2 == 0)
//     {
//         Console.Write(start + " ");
//     }

//     even(start + 1, end);
// }

// void odd(int start, int end)
// {
//     if (start > end)
//     {
//         return;
//     }

//     if (start % 2 != 0)
//     {
//         Console.Write(start + " ");
//     }

//     odd(start + 1, end);
// }

// Console.WriteLine("All even numbers are :");
// even(start, end);

// Console.WriteLine();

// Console.WriteLine("All odd numbers are :");
// odd(start, end);