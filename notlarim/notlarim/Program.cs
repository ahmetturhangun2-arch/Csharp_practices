using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(3 + 3);
            string name = "ahmet";
            Console.WriteLine(name);
            int myNum = 15;
            Console.WriteLine(myNum);
            int yourNum;
            yourNum = 12;
            Console.WriteLine(yourNum);
            bool myBool = true;
            Console.WriteLine(myBool);
            char myLetter = 'a';
            Console.WriteLine(myLetter);
            const int x = 15;
            /*x = 12;  const değişkenlere ilk verilen değerin üzerine değer atayamazsın, değer atamadan const variable
            tanımlayamazsın*/


            string isim = "John";
            int a = 1; ;
            Console.WriteLine(isim + a);// + ile birbirinden farklı veri türlerini bile isimlerini yazdığında yanyana getirir.
            string firstName = "Ahmet";
            string lastName = "Turhan";
            string fullName = firstName + lastName;
            Console.WriteLine(fullName);


            //ama matematiksel ifadeler için toplama operatörü olarak kullanılır.
            int sayi1 = 4;
            int sayi2 = 5;
            Console.WriteLine(sayi1 + sayi2);//görüldüğü gibi çıktı olarak iki sayıyı yan yana getirmek yerine topladı.

            // int x=6 , y=7 , z=8;
            // int x,y,z; x=y=z=5;

            // long veri türü saklayacagınız sayının büyüklüğü için int veri türü yeterli değilse kullanılır.
            // "L" değeri ile bitirmek gerekir. long myNum= 15000000000L;

            // float myNum =  2.22F
            // double myNum= 3.33D  float ve double veri türü tanımlarken de sonuna harf koyacaksın.

            float f1 = 35e3F;
            double d1 = 12E4D;
            Console.WriteLine(f1);
            Console.WriteLine(d1); // 35(e3)F--> 35 sonrası 3 adet sıfır. // 12E4D--> 12 sonrası 4 adet 0.

            //ımplisit casting kleine zur grosse
            int myInt = 9;
            double myDouble = myInt;

            //explicit castinf grosse zur kleine
            double myDouble1 = 9.78;
            int myInt1 = (int)myDouble;

            //char -> int -> long -> float -> double ==> boyutsal sıralama.!!!
            /*Console.WriteLine(Convert.ToString(myInt));    // convert int to string
            Console.WriteLine(Convert.ToDouble(myInt));    // convert int to double
            Console.WriteLine(Convert.ToInt32(myDouble));  // convert double to int
            Console.WriteLine(Convert.ToString(myBool));   // convert bool to string*/

            Console.WriteLine("Adınızı giriniz:");
            string ad = Console.ReadLine();
            string text = "Senin adın";
            Console.WriteLine(text + ad);

            /*Console.WriteLine("Enter your age:");
            int age = Console.ReadLine();
            Console.WriteLine("Your age is: " + age);  Console.ReadLine()--> string ifadeler için kullanılır.int değer
            okumaya çalışırsan hata verir.*/

            Console.WriteLine("Yaşınızı giriniz:");
            int yas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Yaşınız:" + yas);

            //string uzunluğu bulma
            string txt = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            Console.WriteLine("The length of the txt string is: " + txt.Length);

            string txt2 = txt.ToLower();
            Console.WriteLine(txt2);// txt.ToUpper;

            /* string ad = "Ahmet";
             string soyad = "gün";
             string isim = ad + soyad; // string isim = string.Concat(ad,soyad);*/

            // c#'da + operatörü sayıları toplar dizeleri birleştirir.

            /*  string firstName = "John";
            string lastName = "Doe";
            string name = $"My full name is: {firstName} {lastName}";
            Console.WriteLine(name);*/ //dizgi birleştirmek için en optimal yöntem. 

            string benimStringim = "ahmet";
            Console.WriteLine(benimStringim[0]);// her string bir dizi dolayısıyla dizi gibi index ile elemana ulaşabilirsin.

            //dizideki belirli karakterin kaçıncı indexte olduğunu bulma.
            Console.WriteLine(benimStringim.IndexOf("a")); // çıktı: 0;                    

            // bir isim oluşturdu sonra ismin belirli bir harfinin indexini alıp o indexten itibarenki elemanları yazdırdı.
            string isim2 = "Ahmet Turhan";
            int index2 = isim2.IndexOf("T");
            string isimin2si = isim2.Substring(index2);
            Console.WriteLine(isimin2);

            // if ifadesinin kullanım sytnax'ı c İle aynı...!!!!

/*int time = 20;
if(time < 18)
{
    Console.WriteLine("18'den kucuk.");
}
else
{
    Console.WriteLine("18'den buyuk");
}
//YUKARDAKİ KODUN EŞDEĞERİ
string result = (time < 18) ? "18'den kucuk." : "18'den buyuk";
Console.WriteLine(result);*/

// switch kullanım syntax'ı da C dili ile aynı!!!!!


