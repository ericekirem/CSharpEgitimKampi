using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_ForeachLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Foreach Döngüsü

            //Foreach(1;2;3;4)

            //1:Değişken Türü
            //2:Değişken Adı
            //3:In
            //4:Liste, Koleksiyon, Dizi

            //string[] cities = { "Milano", "Roma", "Budapeşte", "Ankara", "İzmir", "Varşova" };

            //foreach(string x in cities)
            //{
            //    Console.WriteLine(x);
            //}

            //int[] numbers = { 3, 5, 7, 9, 11, 13, 15, 17, 19, 21 };

            //foreach(int n in numbers)
            //{
            //    Console.WriteLine(n);
            //}


            //int[] numbers = { 3, 5, 7, 9, 11, 13, 15, 18, 190, 2150 };

            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }

            //}




            //int[] numbers = { 3, 5, 7, 49, 121, 13, 315, 718, 1990, 2150 };

            //int total = 0;

            //foreach(int i in numbers)
            //{
            //    total += i;
            //}

            //Console.WriteLine(total);



            //List<int> numbers = new List<int>()
            //{
            //    1,2,3,4,5,8
            //};

            //foreach(int number in numbers)
            //{

            //   Console.WriteLine(number);
            //}

            //string word = "Merhaba";

            //foreach(char c in word)
            //{
            //    Console.WriteLine(c);
            //}


            #endregion

            #region Örnek Sınav Sistemi

            Console.Write("***** C# Eğitim Kampı Sınav Uygulaması *****");

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();


            //Sınıftaki öğrenci sayısını kullanıcıdan alınız.
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Sınıfınızda Kaç Öğrenci Var: ");
            int studentCount = int.Parse(Console.ReadLine());
            Console.WriteLine("------------------------------------");


            //Öğrenci isimleri ve not ortalamalarını saklayacak diziler.
            string[] studentsNames = new string[studentCount];
            double[] studentExamAvg = new double[studentCount];

            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"Lütfen {i + 1}. Öğrencinin Adını Giriniz: ");
                studentsNames[i] = Console.ReadLine();

                double totalExamResult = 0;

                //Her öğrenci için 3 sınav notu al.

                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"Lütfen {studentsNames[i]} isimli öğrencinin {j + 1}. Sınav Notunu Giriniz: ");
                    double value = double.Parse(Console.ReadLine());
                    totalExamResult += value;
                }
                Console.WriteLine();
                studentExamAvg[i] = totalExamResult / 3;
            }

            //Öğrencilerin ortalaması ve geçip geçmeme durumlarını göster.
            for(int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"{studentsNames[i]} adlı öğrencinin not ortalaması: {studentExamAvg[i]}");

                if (studentExamAvg[i] >= 50)
                {
                    Console.WriteLine("Tebrikler, Sınıfı Geçtiniz!");
                }
                else
                {
                    Console.WriteLine("Üzgünüz, Sınıfta Kaldınız!");
                }

                Console.WriteLine("------------------------------------");

            }



            #endregion

            Console.Read();
        }
    }
}
