namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //////////////////////Assigment06/////////////////////
            #region Q1
            //int n1 = 10, n2 = 20;
            //Swap(n1,n2);
            //Console.WriteLine(n1); // 20
            //Console.WriteLine(n2); //10 
            #endregion

            #region Q2

            //int[] numbers = { 0, 1, 2, 3, 4 };

            //Func1(ref numbers);
            //Console.WriteLine(numbers[0]); 
            #endregion


            #region Q3
            //int sum, sub;
            //int number1 = int.Parse(Console.ReadLine());

            //int number2 = int.Parse(Console.ReadLine());

            //Sum_Sub(number1, number2, out sum, out sub);

            //Console.WriteLine(sum);
            //Console.WriteLine(sub); 
            #endregion


            #region Q4 
            //Console.WriteLine(SumOfDigit(123)); 
            #endregion


            #region Q5 
            //Console.WriteLine(ISPrime(4)); 
            #endregion


            #region Q6 
            //int max = 0, min = 0;
            //int[] arr = { 1, 2, 3, 4, 5, 6 };

            //MinMaxArray(arr, ref max, ref min);

            //Console.WriteLine(max);
            //Console.WriteLine(min); 
            #endregion

            #region Q7 
            //Console.WriteLine(factorial(50)); 
            #endregion //5*4*3*2*1


            #region Q8 
            //Console.WriteLine("Enter the Word ");
            //string word = Console.ReadLine();

            //char letter;
            //int index;
            //string result;

            //Console.WriteLine("Enter the Index ");
            //index = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter a Letter");
            //letter = char.Parse(Console.ReadLine());


            //result = ChangeChar(word, index, letter);
            //Console.WriteLine($"new Word is {result}"); 
            #endregion
        }

        ////////////////////////////Function//////////////////////////////////////////////////////

        #region Question1 Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c# example.


        #region 1-Passing By Value
        //static void Swap(int x, int y)
        //{
        //	int temp = x;
        //	x = y;
        //	y = temp;
        //}

        #endregion

        #region 2-Passing By Reference

        //static void Swap(ref int x,ref int y)
        //{
        //	int temp = x;
        //	x = y;
        //	y = temp;
        //}

        #endregion

        #endregion

        #region Question2 Explain the difference between passing (Reference type parameters) by value and by reference then write a suitable c# example


        #region 1-Passing By Value

        //static  void Func1(int[] arr)
        //{
        //	if (arr == null)
        //	{
        //		return;
        //	}
        //	arr[0] = 100;
        //}

        #endregion

        #region 2-Passing By Reference

        //static void Func1(ref int[] arr)
        //{
        //	if (arr == null)
        //	{
        //		return;
        //	}
        //	arr[0] = 100;
        //}

        #endregion

        #endregion

        #region Question 3 Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers

        static void Sum_Sub(int num1, int num2, out int sum, out int sub)
        {
            sum = num1 + num2;
            sub = num1 - num2;
        }


        #endregion

        #region Question 4 Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
        //25 --> 2+5 = 7 
        //123 --> 1 + 2 + 3 = 6

        static int SumOfDigit(int n)
        {
            int sum = 0;
            while (n != 0)
            {
                sum += n % 10; //123
                n /= 10;//12
            }

            return sum;
        }


        #endregion

        #region Question 5 Create a function named "IsPrime", which receives an integer number and returns true if it is prime, or false if it is not:

        static bool ISPrime(int n) //4
        {
            if (n < 2)
            {
                return false;
            }
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0) // 2 % 4 => 2
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region Question 6 Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters

        static void MinMaxArray(int[] arr, ref int max, ref int min)
        {
            if (arr is null)
            {
                return;
            }
            //assume
            max = arr[0];
            min = arr[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (max < arr[i])
                {
                    max = arr[i];
                }
                if (min > arr[i])
                {
                    min = arr[i];
                }
            }
        }

        #endregion

        #region Question 7 Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter

        static long factorial(int num)
        {
            int result = 1;
            for (int i = 1; i <= num; i++)
            {
                result *= i;
            }
            return result;
        }
        #endregion

        #region Question 8 Create a function named "ChangeChar" to modify a letter in
        //a certain position (0 based) of a string, replacing it with a different letter
        static string ChangeChar(string text, int index, char a)
        {
            //1.remove the char that i need to replace it
            text = text.Remove(index, 1);
            //2. insert the new Char
            text = text.Insert(index, a.ToString());
            return text;
        }

        #endregion
    }
}

