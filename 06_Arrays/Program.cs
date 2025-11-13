using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri
            //2.4.6.8
            //sarı,kırmızı,mavi,sarı,turuncu,beyaz
            //izmir,adana,ankara,istanbul,antalya
            //Değişken Türü [] DiziAdı = new DeğişkenTürü[ElemanSayısı];


            //string[] colors = new string[4];
            //colors[0] = "Kırmızı";
            //colors[1] = "Mavi";
            //colors[2] = "Sarı";
            //colors[3] = "Yeşil";

            //Console.WriteLine("Dizinin 2. elemanı: " + colors[1]);


            //string[] cities = new string[5];
            //cities[0] = "İzmir";
            //cities[1] = "Adana";
            //cities[2] = "Ankara";
            //cities[3] = "İstanbul";
            //cities[4] = "Antalya";

            //Console.WriteLine("Dizinin 4. elemanı: " + cities[3]);


            //int[] numbers = new int[10];
            //numbers[0] = 2;
            //numbers[1] = 4;
            //numbers[2] = 6;
            //numbers[3] = 8;
            //Console.WriteLine("Dizinin 3. elemanı: " + numbers[7]);



            //string[] cities = { "Prag", "Berlin", "Madrid", "Roma", "Paris" };
            //Console.WriteLine("Dizinin 3. elemanı: " + cities[2]);

            #endregion

            #region Dizideki Tüm Elemanları Listeleme

            //string[] colors = { "Kırmızı", "Mavi", "Sarı", "Yeşil", "Mor", "Pembe" };

            //for ( int i = 0; i < colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}

            //int[] numbers = { 4, 85, 96, 75, 125, 635, 488, 276, 819, 2725, 1120 };

            //for ( int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}


            //char[] symbols = { 'a', 'b', 'c', 'd', 'e', '*', '/', '+', '-', '&' };

            //for (int i = 0; i < symbols.Length; i++)
            //{
            //    Console.WriteLine(symbols[i]);
            //}




            //string[] persons = { "Ali Veli", "Ayşe Fatma", "Ahmet Mehmet", "Zeynep Elif", "Can Deniz" };
            //Console.WriteLine(persons.Length);

            //int[] numbers = { 12, 45, 78, 23, 56, 89, 90, 34, 67, 11, 10, 5, 3, 9, 15 };
            //Array.Sort(numbers);
            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);



            //int[] numbers = { 12, 45, 78, 23, 56, 89, 90, 34, 67, 11, 10, 5, 3, 9, 15 };
            //Array.Reverse (numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}


            #endregion

            #region Dizi Metotlar

            //string[] customers = { "Ali Veli", "Ayşe Fatma", "Ahmet Mehmet", "Zeynep Elif", "Can Deniz" };
            //int index = Array.IndexOf(customers, "Zeynep Elif");
            //Console.WriteLine(index);

            //int[] numbers = { 12, 45, 78, 23, 56, 89, 90, 34, 67, 11, 10, 5, 3, 9, 15 };
            //Console.WriteLine("Dizideki en büyük sayı: " + numbers.Max() + " Dizideki en küçük sayı: " + numbers.Min());

            #endregion

            #region Kullanıcıdan Değer Alma

            //string[] cities = new string[5];

            //for( int i = 0; i<cities.Length; i++)
            //{
            //    Console.Write($"Lütfen {i + 1}. Şehri Giriniz: ");
            //    cities[i] = Console.ReadLine();
            //}

            //Console.WriteLine();
            //Console.WriteLine("-------------------------------------------");

            //for (int i = 0; i<cities.Length; i++)
            //{
            //    Console.WriteLine(cities[i]);
            //}

            //int[] numbers = { 10, 20, 30, 40, 50 };
            //int sum = 0;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sum += numbers[i];
            //}

            //Console.WriteLine(sum);



            //int[] numbers = {21, 42,33,48,57,69,70,834,913,120};

            //Console.WriteLine("Çift sayılar");
            //Console.WriteLine();


            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            //Console.WriteLine("------------------------");
            //Console.WriteLine();

            //Console.WriteLine("Tek sayılar");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 != 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            #endregion

            Console.Read();

        }
    }
}


