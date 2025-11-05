//namespace Lab10_ISP_231
//{
//    internal class _14
//    {
//        static IEnumerable<string> WaitCoroutine()
//        {
//            yield return "Ждем... 1 секунда";
//            yield return "Ждем... 2 секунды";
//        }
//        static void Main(string[] args)
//        {
//            foreach (var step in WaitCoroutine())
//            {
//                Console.WriteLine(step);
//                Thread.Sleep(1000);
//            }
//            Console.WriteLine("Готово!");
//        }
//        static async Task Main()
//        {
//            Console.WriteLine("Ждем... 2 секунды");
//            await Task.Delay(2000);
//            Console.WriteLine("Готово!");
//        }
//    }
//}
