using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları
            /*
            Console.Write("Merhaba Dünya");
            Console.WriteLine("Hello");

            Console.WriteLine("***** Yemek Kategorileri *****");
            Console.WriteLine();
            Console.WriteLine("1-Çorbalar");
            Console.WriteLine("2-Ana Yemekler");
            Console.WriteLine("3-Soğuk Başlangıçlar");
            Console.WriteLine("4-Salatalar");
            Console.WriteLine("5-Tatlılar");
            Console.WriteLine("6-İçecekler");
            Console.WriteLine();
            Console.WriteLine("***** Yemek Kategorileri *****");
            */
            #endregion


            #region String  Değişkenler

            //string name;
            //name = "İrem";
            //Console.Write(name);

            string customerName;
            string customerSurname;
            string customerPhone;
            string customerEmail, district, city;

            customerName = "Umut";
            customerSurname = "Yüksel";
            customerPhone = "+90 500 400 30 20";
            customerEmail = "deneme@gmail.com";
            district = "Konak";
            city = "İzmir";

            Console.WriteLine("**** Rezervasyon Kartı ****");
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            Console.WriteLine("İletişim: " + customerPhone);
            Console.WriteLine("Email Adresi: " + customerEmail);
            Console.WriteLine("Adres: " + district + "/" + city);
            Console.WriteLine("------------------------------------------------");

            Console.WriteLine();

            customerName = "İrem";
            customerSurname = "Yüksel";
            customerPhone = "400 500 70 80";
            customerEmail = "test@gmail.com";
            district = "Konak";
            city = "İzmir";

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            Console.WriteLine("İletişim: " + customerPhone);
            Console.WriteLine("Email Adresi: " + customerEmail);
            Console.WriteLine("Adres: " + district + "/" + city);
            Console.WriteLine("------------------------------------------------");




            #endregion


            #region Int Değişkenler

            //int number = 24;
            //Console.WriteLine(number);

            int hamburgerPrice = 200;
            int cokePrice = 50;
            int waterPrice = 15;
            int friesPrice = 70;
            int pizzaPrice = 300;
            int lemonadePrice = 60;



            Console.WriteLine("**** Restoran Menü Fiyatı ****");
            Console.WriteLine();
            Console.WriteLine("----Hamburger: " + hamburgerPrice + " TL ");
            Console.WriteLine("----Pizza: " + pizzaPrice + " TL ");
            Console.WriteLine("----Kola: " + cokePrice + " TL ");
            Console.WriteLine("----Kızartma: " + friesPrice + " TL ");
            Console.WriteLine("----Su: " + waterPrice + " TL ");
            Console.WriteLine("----Limonata: " + lemonadePrice + " TL ");
            Console.WriteLine();
            Console.WriteLine("**** Restoran Menü Fiyatı ****");

            Console.WriteLine();
            int hamburgerCount;
            int pizzaCount;
            int cokeCount;
            int friesCount;
            int waterCount;
            int lemonadeCount;

            int totalHamburgerPrice = 0;
            int totalCokePrice = 0;
            int totalFriesPrice = 0;
            int totalPizzaPrice = 0;
            int totalLemonadePrice = 0;
            int totalWaterPrice = 0;

            hamburgerCount = 3;
            waterCount = 3;
            lemonadeCount = 0;
            pizzaCount = 0;
            friesCount = 1;
            cokeCount = 0;

            totalHamburgerPrice = hamburgerCount * hamburgerPrice;
            totalCokePrice = cokeCount * cokePrice;
            totalFriesPrice = friesCount * friesPrice;
            totalPizzaPrice = pizzaCount * pizzaPrice;
            totalWaterPrice = waterCount * waterPrice;
            totalLemonadePrice = lemonadeCount * lemonadePrice;


            Console.WriteLine("-------------------------------");
            Console.WriteLine("Hamburger Tutarı: " + totalHamburgerPrice + " TL ");
            Console.WriteLine("Pizza Tutarı: " + totalPizzaPrice + " TL ");
            Console.WriteLine("Kızartma Tutarı: " + totalFriesPrice + " TL ");
            Console.WriteLine("Su Tutarı: " + totalWaterPrice + " TL ");
            Console.WriteLine("Limonata Tutarı: " + totalLemonadePrice + " TL ");
            Console.WriteLine("Kola Tutarı: " + totalCokePrice + " TL ");

            Console.WriteLine();

            int totalPrice = totalCokePrice + totalFriesPrice + totalPizzaPrice + totalWaterPrice + totalLemonadePrice + totalHamburgerPrice;

            Console.WriteLine("Toplam Ödenecek Tutar: " + totalPrice + " TL ");

            #endregion
        }
    }
}
