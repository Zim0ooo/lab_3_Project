using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Diagnostics; 

namespace GuessTheAnswer
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exitProgram = false;

            while (!exitProgram)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Простой математический тест");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите пункт: ");

                int choice = GetIntInput("", 1, 5);

                switch (choice)
                {
                    case 1:
                        GuessTheAnswer();
                        break;
                    case 2:
                        ShowAboutAuthor();
                        break;
                    case 3:
                        SortArrayMenu();
                        break;
                    case 4:
                        MathTest();
                        break;
                    case 5:
                        exitProgram = ExitProgram();
                        break;
                    default:
                        Console.WriteLine("Такого пункта нет!");
                        break;
                }
            }
        }
        static int GetIntInput(string prompt, int minValue = int.MinValue, int maxValue = int.MaxValue)
        {
            int result;
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out result) && result >= minValue && result <= maxValue)
                {
                    return result;
                }
                Console.WriteLine($"Ошибка! Введите целое число от {minValue} до {maxValue}:");
            }
        }

       
        static double GetDoubleInput(string prompt)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out result))
                {
                    return result;
                }
                Console.WriteLine("Ошибка! Введите число:");
            }
        }

        

        static void GuessTheAnswer()
        {
            Console.WriteLine("\n=== ОТГАДАЙ ОТВЕТ ===");
            Console.WriteLine("Функция: f = -4 * sin^3(3a) + sqrt(b) / ln(b + 2)");
            Console.WriteLine("ОДЗ: b >= 0");

            double alpha = GetDoubleInput("Введите a: ");

            double b;
            while (true)
            {
                b = GetDoubleInput("Введите b: ");
                if (b < 0)
                {
                    Console.WriteLine("Ошибка: b < 0. Нельзя извлечь корень из отрицательного числа");
                }
                else
                {
                    break;
                }
            }

            double correctAnswer = CalculateFunction(alpha, b);
            PlayGuessingGame(correctAnswer);
        }

        static double CalculateFunction(double a, double b)
        {
            return Math.Round(-4 * Math.Pow(Math.Sin(3 * a), 3) + Math.Sqrt(b) / Math.Log(b + 2), 2);
        }


        static void PlayGuessingGame(double correctAnswer)
        {
            int attempts = 3;
            bool guessed = false;

            while (attempts > 0 && !guessed)
            {
                Console.Write($"Ваш ответ (осталось попыток: {attempts}): ");
                string answerInput = Console.ReadLine();

                double userAnswer;
                bool answerParsed = double.TryParse(answerInput, out userAnswer);

                if (!answerParsed)
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
                else
                {
                    double roundedUser = Math.Round(userAnswer, 2);

                    if (roundedUser == correctAnswer)
                    {
                        Console.WriteLine("Верно! Вы выиграли!");
                        guessed = true;
                    }
                    else
                    {
                        attempts--;
                        if (attempts > 0)
                            Console.WriteLine($"Неверно! Осталось попыток: {attempts}");
                        else
                            Console.WriteLine($"Проигрыш! Правильный ответ: {correctAnswer}");
                    }
                }
            }
        }

       

        static void ShowAboutAuthor()
        {
            Console.WriteLine("\n=== ОБ АВТОРЕ ===");
            Console.WriteLine("ФИО: Ганн Кирилл Алексеевич");
            Console.WriteLine("Группа: 6103");

            string imagePath = Path.Combine(AppContext.BaseDirectory, "author.jpg");

            if (!File.Exists(imagePath))
            {
                Console.WriteLine("\nФото не найдено. Добавьте файл author.jpg в папку проекта.");
                return;
            }

            Bitmap image = null;
            try
            {
                image = new Bitmap(imagePath);

                int outputWidth = Console.WindowWidth - 2;
                if (outputWidth > 200) outputWidth = 200;
                if (outputWidth < 20) outputWidth = 20;

                int outputHeight = (int)Math.Round((double)image.Height * outputWidth / image.Width);
                if (outputHeight < 2) outputHeight = 2;

                for (int y = 0; y < outputHeight; y += 2)
                {
                    for (int x = 0; x < outputWidth; x++)
                    {
                        int sourceX = x * image.Width / outputWidth;
                        if (sourceX >= image.Width) sourceX = image.Width - 1;

                        int sourceY = y * image.Height / outputHeight;
                        if (sourceY >= image.Height) sourceY = image.Height - 1;

                        Color upper = image.GetPixel(sourceX, sourceY);

                        Color lower;
                        if (y + 1 < outputHeight)
                        {
                            int sourceY2 = (y + 1) * image.Height / outputHeight;
                            if (sourceY2 >= image.Height) sourceY2 = image.Height - 1;
                            lower = image.GetPixel(sourceX, sourceY2);
                        }
                        else
                        {
                            lower = upper;
                        }

                        Console.Write($"\u001b[38;2;{upper.R};{upper.G};{upper.B}m\u001b[48;2;{lower.R};{lower.G};{lower.B}m▀");
                    }
                    Console.WriteLine("\u001b[0m");
                }
                Console.WriteLine("\u001b[0m");
            }
            catch (Exception)
            {
                Console.WriteLine("Не удалось открыть author.jpg. Проверьте, что это корректный JPEG-файл.");
            }
            finally
            {
                if (image != null) image.Dispose();
            }
        }

        

        static void SortArrayMenu()
        {
            Console.WriteLine("\n=== СОРТИРОВКА МАССИВА ===");
            int length = GetArrayLength();
            int[] originalArray = CreateRandomArray(length);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            int[] arrayForGnome = CopyArray(originalArray);
            int[] arrayForSelection = CopyArray(originalArray);

            Stopwatch sw = new Stopwatch();

            
            sw.Start();
            GnomeSort(arrayForGnome);
            sw.Stop();
            long gnomeTicks = sw.ElapsedTicks;
            double gnomeMs = sw.Elapsed.TotalMilliseconds;

            
            sw.Restart();
            SelectionSort(arrayForSelection);
            sw.Stop();
            long selectionTicks = sw.ElapsedTicks;
            double selectionMs = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine("\nОтсортированный массив (Гномья сортировка):");
            PrintArray(arrayForGnome);

            Console.WriteLine("\nОтсортированный массив (Сортировка выбором):");
            PrintArray(arrayForSelection);

            Console.WriteLine("\n=== СРАВНЕНИЕ ВРЕМЕНИ ===");
            Console.WriteLine($"Гномья сортировка: {gnomeTicks} тиков ({gnomeMs:F4} мс)");
            Console.WriteLine($"Сортировка выбором: {selectionTicks} тиков ({selectionMs:F4} мс)");
        }

        
        static int GetArrayLength()
        {
            int length;
            while (true)
            {
                length = GetIntInput("Введите размер массива (больше 0): ");
                if (length > 0) return length;
                Console.WriteLine("Ошибка! Длина массива должна быть больше 0.");
            }
        }

        static int[] CreateRandomArray(int length)
        {
            int[] array = new int[length];
            Random rnd = new Random();
            for (int i = 0; i < length; i++)
            {
                array[i] = rnd.Next(-100, 100); 
            }
            return array;
        }

        
        static int[] CopyArray(int[] original)
        {
            int[] copy = new int[original.Length];
            Array.Copy(original, copy, original.Length);
            return copy;
        }

       
        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10.");
               
            }

            foreach (int item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

  
        static void GnomeSort(int[] array)
        {
            int i = 1;
            while (i < array.Length)
            {
                if (i == 0 || array[i - 1] <= array[i])
                {
                    i++;
                }
                else
                {
                    
                    int temp = array[i];
                    array[i] = array[i - 1];
                    array[i - 1] = temp;
                    i--;
                }
            }
        }

        // Сортировка выбором
        static void SelectionSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = array[i];
                    array[i] = array[minIndex];
                    array[minIndex] = temp;
                }
            }
        }



        static void MathTest()
        {
            MySoundPlayer.Play("pole_cudes");

            Console.WriteLine("\n=== МАТЕМАТИЧЕСКИЙ ТЕСТ ===");
            Random rnd = new Random();
            int correct = 0;
            int questionNumber = 1;

            while (questionNumber <= 3)
            {
                int op = rnd.Next(3);
                int x = rnd.Next(1, 11);
                int y = rnd.Next(1, 11);
                int rightAnswer = 0;
                string sign = "";

                if (op == 0) { rightAnswer = x + y; sign = "+"; }
                else if (op == 1) { rightAnswer = x - y; sign = "-"; }
                else { rightAnswer = x * y; sign = "*"; }

                int userAnswer = GetIntInput($"Вопрос {questionNumber}: Сколько будет {x} {sign} {y}? Ответ: ");

                if (userAnswer == rightAnswer)
                {
                    MySoundPlayer.Play("pole_letter_correct");
                    Console.WriteLine("Верно!");
                    correct++;
                }
                else
                {
                    MySoundPlayer.Play("pole_letter_wrong");
                    Console.WriteLine($"Неверно. Правильный ответ: {rightAnswer}");
                }
                questionNumber++;
            }

            Console.WriteLine($"\nИтог: {correct} из 3 правильных.");
            Console.WriteLine("Возврат в главное меню");
        }

  

        static bool ExitProgram()
        {

            while (true)
            {
                Console.Write("Вы точно хотите выйти? (д/н): ");
                string answer = Console.ReadLine();

                if (answer == "д" || answer == "Д" || answer == "1") return true;
                if (answer == "н" || answer == "Н" || answer == "0") return false;

                Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
            }
        }
    }

    
}