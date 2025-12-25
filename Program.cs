namespace Functions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Sum(15, 47));
            int num = Sum(45, 74);
            Console.WriteLine(num);

            bool IsEven = isEven(7);
            if (IsEven) Console.WriteLine("Num is even");
            else Console.WriteLine("Num id Odd");
            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine("*************************");
            ArrNums(numbers);
            Console.WriteLine("*************************");
            DoubledArr(numbers);
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
        }

        static int Sum(int num1,int num2)
        {
            return num1 + num2;
        }

        static bool isEven(int num)
        {
            if (num % 2 == 0) return true;
            else return false;
        }

        static void ArrNums(int[] num)
        {
            for(int i = 0;i < num.Length; i++)
            {
                Console.WriteLine(num[i]);
            }
        }

        static Array DoubledArr(int[] nums)
        {
            int[] arr = new int[nums.Length];
            for(int i = 0; i < nums.Length; i++)
            {
                arr[i] = nums[i] * 2;
            }
            return arr;
        }
    }
}
