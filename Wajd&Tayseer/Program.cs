namespace Wajd_Tayseer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //العمليات التي تعيد قيمة... يفترض ان نعالج القيمة المرجعة، مثلا نحفظها بمتغير او نطبعها. ولكن ذلك غير الزامي
            //AreFriends(1123, 3211); //مثال لغير الزامي
            bool  flag= AreFriends(11231, 32181);
            Console.WriteLine(flag);
            //Console.WriteLine(AreFriends(1123,3211));
           // int c;
            //()ممنوع استخدام المتغير(طباعة، شرط، تعبير حسابي...) قبل اعطاؤه قيمة اولية
            //Console.WriteLine(c);
            //int m = c + 5;
            //if(c>10) Console.WriteLine("etret");
            //c = 10;
            //c=int.Parse(Console.ReadLine());
            //Random r=new Random();
            //c = r.Next(0, 100); //random value between 0 to 99 (not including 100)
            //c = r.Next(100); // or just like this 0-99



            //Console.WriteLine("X");
            //int x=int.Parse(Console.ReadLine());
            //Console.WriteLine("X");
            //int y=int.Parse(Console.ReadLine());
            //Console.WriteLine();


            //if (x.ToString().Length != y.ToString().Length)
            //    Console.WriteLine("Numbers are not the same length");
            //else
            //    Console.WriteLine("The same");

            //string strx = x + ""; //عدد+نص= نص
            //string stry = y.ToString();
            //if(strx.Length!=stry.Length)
            //    Console.WriteLine("Numbers are not the same length");
            //else
            //    Console.WriteLine("The same");

            //Console.WriteLine();
            //if(GetNumLength(x)!=GetNumLength(y))
            //    Console.WriteLine("Numbers are not the same length");
            //else
            //    Console.WriteLine("The same");

        }

        public static int GetNumLength(int num)
        {
            int c = 0;
            while (num > 0)
            {
                c++;
                num/= 10;
            }
            return c;
        }

        public static bool AreFriends(int a,int b)
        {
            //ما تغلب حالك بالفحص اذا العددين مش نفس الطول
            if(a.ToString().Length != b.ToString().Length)
                return false;

            //بعدما اتضح ان العددين نفس الطول
            //نعرف مصفوفة عدادات لخانات العدد الاول واخرى للعدد الثاني
            int[] arr1 = new int[10]; //في الخلية 0 نحفظ عدد مرات ظهور الرقم صفر في العدد الاول، وفي الخلية رقم 1 يظهر عدد مرات ظهور الرقم 1 في العدد
            int[] arr2 = new int[10];
            while (a > 0)
            {
                int d = a % 10;
                arr1[d]++;
                //arr1[a % 10]++;// Or shorter
                a /= 10;
            }


            while (b > 0)
            {
                int d = b % 10;
                arr2[d]++;
                //arr1[a % 10]++;// Or shorter
                b /= 10;
            }

            //مقارنة عدد مرات ظهور كل خانة بكل عدد مقارنة بالعدد الاخر
            for (int i = 0; i < arr1.Length; i++)
            {
                //اذا لقينا عداد زعلنا بنروح وبنقول فولس
                if (arr1[i] != arr2[i])
                    return false;
                
            }

            //اذا ما لقينا اي عداد يزعلنا معناها كل العدادات مناح ولهيك بنرجع ترو
            return true;

        }

        public static bool Bigger(int a, int b)
        {
            //if (a > b)
            //    return true;
            //return false;
            return a > b;//كتابة "ذكية" مختصرة لا باس بها.
            //اذا كنت متمكن جدا منها استخدمها وفش بونوس عليها
            //اذا لع وعالمضمون استخدم الطريقة الاطول ... عادي جدا وزيادة
        }
    }
}
