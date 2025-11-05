
//namespace Sup_and_salad
//{
//    internal class _12
//    {
//        public static async asyns Task<string> MakeSoupAsyns()
//        {
//            Console.WriteLine("Начали варить суп...");
//            await Task.Delay(3000);
//            return "Суп";
//        }
//        public static async asyns Task<string> MakeSaladAsyns()
//        {
//            Console.WriteLine("");
//            await Task.Delay(1000);
//            return "Салат";
//        }
//        public static asyns Task CookDinnerAsyns()
//        {
//            Task<string> soupTask = MakeSoupAsyns();
//            Task<string> saladTask = MakeSaladAsyns();
//            string soup = await soupTask;
//            string salad = await saladTask;
//            Console.WriteLine($"Готово: {soup} и {salad}");
//        }
//    }
//}
