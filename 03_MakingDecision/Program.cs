using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_MakingDecision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region If Else


            //Console.Write("Lütfen şifreyi giriniz: ");
            //string password;
            //password = Console.ReadLine();
            //if(password == "abcd") 
            //{
            //    Console.WriteLine("Şifre Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Şifre Yanlış");
            //}


            //string capital, country;
            //Console.Write("Başkenti Giriniz: ");
            //capital = Console.ReadLine();

            //Console.Write("Ülkeyi Giriniz: ");
            //country = Console.ReadLine();

            //if(capital=="ankara" & country == "türkiye")
            //{
            //    Console.Write("veriler doğrulandı");
            //}
            //else
            //{
            //    Console.Write("hatalı bilgi");
            //}

            //int number;
            //Console.Write("Lütfen bir sayı giriniz: ");
            //number = int.Parse(Console.ReadLine());
            //if (number == 5)
            //{
            //    Console.WriteLine("Sayı doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı yanlış");
            //}

            //int exam1, exam2, exam3, average;
            //string result = "Hata!";

            //Console.Write("1. Sınav Notunu Giriniz: ");
            //exam1 = int.Parse(Console.ReadLine());

            //Console.Write("2. Sınav Notunu Giriniz: ");
            //exam2 = int.Parse(Console.ReadLine());

            //Console.Write("3. Sınav Notunu Giriniz: ");
            //exam3 = int.Parse(Console.ReadLine());

            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine("Sınavların Ortalaması: " + average);

            //if(average >=0 & average <= 50)
            //{
            //    result = "Sonuç vasat";
            //}
            //if(average > 50 & average <= 70)
            //{
            //    result = "Sonuç orta";
            //}
            //if(average > 70 & average <= 84)
            //{
            //    result = "Sonuç iyi";
            //}
            //if(average > 84 & average <= 100)
            //{
            //    result = "Sonuç pekiyi";
            //}
            //Console.WriteLine(result);

            //string city;
            //Console.Write("Lütfen bir şehir ismi giriniz: ");
            //city = Console.ReadLine();

            //if(city == "izmir" | city == "ankara" | city == "manisa")
            //{
            //    Console.WriteLine("şehir mevcut");
            //}
            //else
            //{
            //    Console.WriteLine("şehir mevcut değil");
            //}

            //Console.Write("Lütfen kullanıcı adınızı giriniz: ");
            //string username = Console.ReadLine(); 
            //if(username != "admin")
            //{
            //    Console.WriteLine("Bu kullanıcı kabul edilemez");
            //}
            //else
            //{
            //    Console.WriteLine("Hoş geldiniz");
            //}

            #endregion
            //
            #region Mod İşlemleri

            //int number;
            //number = 26;
            //int result = number % 5;
            //Console.WriteLine(result); // 1

            //Console.WriteLine(" Lütfen 1. Sayıyı Giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.WriteLine(" Lütfen 2. Sayıyı Giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //int result = number1 % number2;

            //Console.WriteLine("1. sayının 2. sayıya bölümünden kalan: " + result);

            //Console.Write("Lütfen sayıyı giriniz: ");
            //int number = int.Parse(Console.ReadLine());

            //if(number % 2 == 0)
            //{
            //    Console.WriteLine("Sayı çifttir");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı tektir");
            //}

            #endregion

            #region Char değişkenler ile karar yapıları
            //char team;
            //Console.Write("Lütfen takım sembolünü giriniz: ");
            //team = char.Parse(Console.ReadLine());

            //if (team == 'f' | team == 'F')
            //{
            //    Console.Write("Fenerbahçe");
            //}

            //if (team == 'g' | team == 'G')
            //{
            //    Console.Write("Galatasaray");
            //}

            //if (team == 'b' | team == 'B')
            //{
            //    Console.Write("Beşiktaş");
            //}
            #endregion

            #region Örnek Proje Uygulaması

            //Console.WriteLine("***** C# Eğitim Kampı Restoran *****");
            //Console.WriteLine();
            //Console.WriteLine("----------------------------");
            //Console.WriteLine("1-Ana Yemekler");
            //Console.WriteLine("2-Çorbalar");
            //Console.WriteLine("3-Pizzalar");
            //Console.WriteLine("4-İçecekler");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine("----------------------------");

            //string menuItem;

            //Console.WriteLine("Lütfen detayını görmek istediğiniz menü seçimi:");
            //menuItem = Console.ReadLine();

            //if (menuItem == "1")
            //{
            //    Console.WriteLine("----- Ana Yemekler -----");
            //    Console.WriteLine();
            //    Console.WriteLine("1- Kuzu Tandır");
            //    Console.WriteLine("2- İskender");
            //    Console.WriteLine("3- Adana Kebab");
            //    Console.WriteLine("4- Tavuk Şiş");
            //    Console.WriteLine("5- Fırında Somon");
            //    Console.WriteLine("----- Ana Yemekler -----");

            //    Console.WriteLine();

            //}

            //if (menuItem == "2")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("-------- Çorbalar --------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- Mercimek Çorbası");
            //    Console.WriteLine("2- Ezogelin Çorbası");
            //    Console.WriteLine("3- Beyran Çorbası");
            //    Console.WriteLine("-------- Çorbalar --------");

            //    Console.WriteLine();
            //}

            //if(menuItem == "3")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("------ Pizzalar ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- Margarita");
            //    Console.WriteLine("2- Pepperoni");
            //    Console.WriteLine("3- Dört Peynirli");
            //    Console.WriteLine("4- BBQ Tavuk");
            //    Console.WriteLine("------ Pizzalar ------");

            //    Console.WriteLine();

            //}

            //if (menuItem == "4")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("------ İçecekler ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- Kola");
            //    Console.WriteLine("2- Ayran");
            //    Console.WriteLine("3- Limonata");
            //    Console.WriteLine("4- Soda");
            //    Console.WriteLine("------ İçecekler ------");

            //    Console.WriteLine();

            //}

            //if (menuItem == "5")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("------ Tatlılar ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- Baklava");
            //    Console.WriteLine("2- Künefe");
            //    Console.WriteLine("3- Sütlaç");
            //    Console.WriteLine("4- Kazandibi");
            //    Console.WriteLine("------ Tatlılar ------");

            //    Console.WriteLine();
            //}

            #endregion

            #region Switch Case Yapısı

            //Console.Write("Lütfen ay girişi yapınız: ");
            //int monthNumber = int.Parse(Console.ReadLine());

            //switch (monthNumber)
            //{
            //    case 1:Console.Write("Ocak"); break;
            //    case 2:Console.Write("Şubat"); break;
            //    case 3:Console.Write("Mart"); break;
            //    case 4:Console.Write("Nisan"); break;
            //    case 5:Console.Write("Mayıs"); break;
            //    case 6:Console.Write("Haziran"); break;
            //    case 7:Console.Write("Temmuz"); break;
            //    case 8:Console.Write("Ağustos"); break;
            //    case 9:Console.Write("Eylül"); break;
            //    case 10:Console.Write("Ekim"); break;
            //    case 11:Console.Write("Kasım"); break;
            //    case 12:Console.Write("Aralık"); break;
            //    default:Console.Write("Hatalı Veri girişi"); break;
            //}
            #endregion

            #region Switch Case Hesap Makinesi

            int number1, number2, result;
            char symbol;

            Console.Write("Lütfen 1. sayıyı giriniz: ");
            number1=int.Parse(Console.ReadLine());

            Console.Write("Lütfen 2. sayıyı giriniz: ");
            number2=int.Parse(Console.ReadLine());

            Console.Write("Lütfen işlem sembolünü giriniz (+, -, *, /): ");
            symbol=char.Parse(Console.ReadLine());

            switch (symbol)
            {
                case '+':
                    result = number1 + number2;
                    Console.WriteLine("Toplama İşlemi Sonucu: " + result);
                    break;

                    case '-':
                        result = number1 - number2;
                    Console.WriteLine("Çıkarma İşlemi Sonucu: " + result);
                    break;
                    case '*':
                        result = number1 * number2;
                    Console.WriteLine("Çarpma İşlemi Sonucu: " + result);
                    break;
                    case '/':
                        if (number2 != 0)
                        {
                            result = number1 / number2;
                            Console.WriteLine("Bölme İşlemi Sonucu: " + result);
                        }
                        else
                        {
                            Console.WriteLine("Hata: Bir sayı sıfıra bölünemez.");
                        }
                    break;
            }

            #endregion

            Console.Read();
        }
    }
}
