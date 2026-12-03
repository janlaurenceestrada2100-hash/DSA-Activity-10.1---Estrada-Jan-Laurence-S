using System.Collections.Generic;
using System.Security.Cryptography;
namespace dsa101
{
    class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                int a;
                int b;
                Console.Write("Enter first number: ");
                a = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter second number: ");
                b = Convert.ToInt32(Console.ReadLine());

                int[] A = new int[a];
                int[] B = new int[b];

                for (int i = 0; i < a; i++)
                    A[i] = RandomNumberGenerator.GetInt32(0, 10); 

                for (int i = 0; i < b; i++)
                    B[i] = RandomNumberGenerator.GetInt32(0, 10); 

                string choice = "A";
                while (choice != "5")
                {
                    var first = new HashSet<int>(A);
                    var second = new HashSet<int>(B);

                    Console.Write("SET A: ");
                    foreach (var i in first)
                        Console.Write($"{i} ");

                    Console.WriteLine(" ");

                    Console.Write("SET B: ");
                    foreach (var i in second)
                        Console.Write($"{i} ");

                    Console.WriteLine(" ");

                    Console.WriteLine("-- CHOOSE OPERATION --");
                    Console.WriteLine("[1] Union ");
                    Console.WriteLine("[2] Intersection");
                    Console.WriteLine("[3] Difference");
                    Console.WriteLine("[4] Symmetric Difference");
                    Console.WriteLine("[5] Exit");
                    Console.Write("Enter your choice: ");
                    choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":

                            first.UnionWith(second);
                            Console.Write("UNION{");
                            foreach (var i in first)
                            {
                                Console.Write($"{i} ");
                            }
                            Console.Write("}");

                            Console.WriteLine("");
                            Console.WriteLine("========================");
                            break;
                        case "2":
                            first.IntersectWith(second);
                            Console.Write("INTERSECTION{");
                            foreach (var i in first)
                            {
                                Console.Write($"{i} ");
                            }
                            Console.Write("}");

                            Console.WriteLine("");
                            Console.WriteLine("========================");
                            break;
                        case "3":
                            first.ExceptWith(second);
                            Console.Write("DIFFERENCE{");
                            foreach (var i in first)
                            {
                                Console.Write($"{i} ");
                            }
                            Console.Write("}");

                            Console.WriteLine("");
                            Console.WriteLine("========================");
                            break;
                        case "4":
                            first.SymmetricExceptWith(second);
                            Console.Write("SYMMETRIC DIFFERENCE{");
                            foreach (var i in first)
                            {
                                Console.Write($"{i} ");
                            }
                            Console.Write("}");

                            Console.WriteLine("");
                            Console.WriteLine("========================");

                            break;
                        case "5":
                            Console.WriteLine("Left");

                            break;
                    }


                    }
            }



            catch (Exception e)
            {
                Console.WriteLine("Error Encountered " + e.ToString());
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}