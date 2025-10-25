using System.Runtime.ExceptionServices;
using System.Threading;

namespace Asynchronus_review
{
    internal class Program
    {
        internal class Bacon { }
        internal class Coffee{ }
        internal class Egg { }
        internal class Juice { }
        internal class Toast { }

        static async Task Main(string[] args)
        {
            Coffee cao = PourCoffee();
            Console.WriteLine("coffee is readi");

            var eggsTask = FryEggsAsync(2);
            var baconTask = FryBaconAsync(3);
            var toastTask = MakeToastWithButterAndJamAsync(2);

            var breakfastTasks = new List<Task> { eggsTask, baconTask, toastTask };

            while ( breakfastTasks.Count > 0)
            {
                Task finishedTask = await Task.WhenAny(breakfastTasks);

                if (finishedTask == eggsTask) Console.WriteLine("eggs are ready");
                else if (finishedTask == baconTask) Console.WriteLine("bacon are ready");
                else if (finishedTask == toastTask) Console.WriteLine("toast are ready");

                await finishedTask;

                breakfastTasks.Remove(finishedTask);
            }

            Juice oj = PourOJ();

            Console.WriteLine("oj is ready");
            Console.WriteLine("Breakfast is ready");
        }

        static async Task<Toast> MakeToastWithButterAndJamAsync (int number)
        {
            var toast = await ToastBreadAsync(number);
            ApplyButter(toast);
            ApplyJam(toast);
            return new Toast();
        }

        private static Juice PourOJ()
        {
            Console.WriteLine("Pouring orange juice");
            return new Juice();
        }

        private static async Task<Toast> ToastBreadAsync (int slices)
        {
            for (int i = 0; i < slices; i++)
            {
                Console.WriteLine("Puting a slice of bread in the toaster");
            }
            Console.WriteLine("Start toasting... ");
            await Task.Delay(3000);
            Console.WriteLine("Remove toast from toaster");

            return new Toast();
        }

        private static void ApplyJam(Toast toast)
        {
            Console.WriteLine("Putting jam on the toast");
        }

        private static void ApplyButter (Toast toast)
        {
            Console.WriteLine("Putting butter on the toast");
        }

        private static async Task<Bacon> FryBaconAsync (int slices)
        {
            Console.WriteLine($"Putting {slices} slices of bacon in the pan");
            Console.WriteLine("cooking first side of bacon");
            await Task.Delay(3000);
            
            for (int i = 0;i < slices;i++)
            {
                Console.WriteLine("flipping a slice of bacon ...");
            }
            Console.WriteLine("cooking the second side of bacon...");
            await Task.Delay(3000);

            Console.WriteLine("Put bacon on plate");
            return new Bacon();
        }

        private static async Task<Egg> FryEggsAsync (int howMany)
        {
            Console.WriteLine("Warming the egg pan..");
            await Task.Delay(3000);
            Console.WriteLine($"craking {howMany} eggs");
            Console.WriteLine("cooking eggs ...");

            await Task.Delay(3000);
            Console.WriteLine("Put the egss on plate");

            return new Egg();
        }

        private static Coffee PourCoffee()
        {
            Console.WriteLine("Pouring coffee");
            return new Coffee();
        }
    }
}
