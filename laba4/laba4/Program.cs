//int[] numbers;
//int[] nums = new int[4];
//int[] nums2 = new int[4] { 1, 2, 3, 5 };
//int[] nums3 = new int[] { 1, 2, 3, 5 };
//int[] nums4 = new[] { 1, 2 , 3, 5 };
//int[] nums5 = { 1, 2 ,3 , 5 };
//int[] nums6 = [1, 2, 3, 5];

//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers[3]);
//var n = numbers[1];
//Console.WriteLine(n);
//numbers[1] = 505;
//Console.WriteLine(numbers[1]);

//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers.Length);
//Console.WriteLine(numbers[numbers.Length - 1]);
//Console.WriteLine(numbers[numbers.Length - 2]);
//Console.WriteLine(numbers[numbers.Length - 3]);
//Console.WriteLine(numbers[^1]);
//Console.WriteLine(numbers[^2]);
//Console.WriteLine(numbers[^3]);

//int[] numbers = [1, 2, 3, 5];
//foreach (int i in numbers)
//{
//    Console.WriteLine(i);
//}

//int[] numbers = [1, 2, 3, 5];
//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine(numbers[i]);
//}

//int[] numbers = [1, 2, 3, 5];
//for (int i = 0; i < numbers.Length; i++)
//{
//    numbers[i] = numbers[i] * 2;
//    Console.WriteLine(numbers[i]);
//}

//int[] numbers = [1, 2, 3, 5];
//int i = 0;
//while (i < numbers.Length)
//{
//    Console.WriteLine(numbers[i]);
//    i++;
//}

//int[] nums1 = [0, 1, 2, 3, 4, 5];
//int[,] nums2 = { { 0, 1, 2}, { 3, 4, 5 } }; 

//object[] student = ["иван", "Игорь", 4, 4.6, 'c'];
//student[4] = 4;
//dynamic[] studnt2 = ["Иван", "Игорь", 4, 4.6, 'c'];
//studnt2[4] = 4;
//Console.WriteLine(student[4].GetType());
//Console.WriteLine(studnt2[4].GetType());

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//foreach (int number in numbers)
//{
//    if (number > 0)
//        result++;
//}
//Console.WriteLine($"Число элементов больше нуля: {result}");

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int n = numbers.Length;
//int k = n / 2;
//int temp;
//for (int i = 0; i < k; i++)
//{
//    temp = numbers[i];
//    numbers[i] = numbers[n - i - 1];
//    numbers[n - i - 1] = temp;
//}
//foreach (int i in numbers)
//{
//    Console.WriteLine($"{i} \t");
//}

//int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
//int temp;
//for (int i = 0; i < nums.Length; i++)
//{
//    for (int j = i + 1; j < nums.Length; j++)
//    {
//        if (nums[i] > nums[j])
//        {
//            temp = nums[i];
//            nums[i] = nums[j];
//            nums[j] = temp;
//        }
//    }
//}
//Console.WriteLine("Вывод отсортированного массива");
//for (int i = 0; i < nums.Length; i++)
//{
//    Console.WriteLine(nums[i]);
//}

//List<string> people = new List<string>();
//List<string> people = [];
//List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
//List<string> student = ["Иван", "Игрь", "Александр"];
//var yourStudent = new List<string>(student);

//List<string> student = new List<string>(10);
//List<string> student = new(10);

//List<string> student = ["Билли", "Игрь", "Степан"];
//string firstStudent = student[0];
//Console.WriteLine(firstStudent);
//student[0] = "Богдан";
//Console.WriteLine(student[0]);

//List<string> student = ["Билли", "Игорь", "Степан"];
//Console.WriteLine(student.Count);

//List<string> student = ["Билли", "Игорь", "Степан"];
//foreach (var person  in student)
//{
//    Console.WriteLine(person);
//}

//List<string> student = ["Billy", "Igor", "Stepan"];
//student.Add("Van");
//student.AddRange(["Антон", "Денис"]);
//student.Insert(1, "Кирилл");
//student.InsertRange(1, ["Mike", "Kate"]);
//student.Insert(7, "Михаил");
//foreach (var person in student)
//{
//    Console.WriteLine(person);
//}
//var people = new List<string>() { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
//people.RemoveAt(1);
//people.Remove("Tom");
//people.RemoveRange(1, 2);
//people.Clear();

//самостоятельные задания

//задание 1
//List<string> items = new List<string>();
//items.Add("sword");
//items.Add("shield");
//items.Add("potion");
//items.Add("sword");
//items.Add("potion");
//items.Add("potion");
//Console.WriteLine("Список предметов:");
//foreach (string item in items)
//{
//    Console.WriteLine(item);
//}

//задание 2
//Console.Write("Сколько раундов? ");
//int rounds = int.Parse(Console.ReadLine());
//int total = 0;
//for (int i = 0; i < rounds; i++)
//{
//    total += int.Parse(Console.ReadLine());
//}
//Console.WriteLine($"Общее количество очков: {total}");

//задание 3
//Console.Write("Сколько чисел? ");
//int с = int.Parse(Console.ReadLine());
//int[] num = new int[с];
//for (int i = 0; i < с; i++)
//{
//    num[i] = int.Parse(Console.ReadLine());
//}
//int max = num[0];
//for (int i = 1; i < num.Length; i++)
//{
//    if (num[i] > max)
//    {
//        max = num[i];
//    }
//}
//Console.WriteLine($"Максимальный элемент: {max}");

//задание 4
//Console.Write("Сколько чисел? ");
//int с = int.Parse(Console.ReadLine());
//int[] num = new int[с];
//int even = 0;
//int odd = 0;
//for (int i = 0; i < с; i++)
//{
//    num[i] = int.Parse(Console.ReadLine());
//    if (num[i] % 2 == 0)
//        even++;
//    else
//        odd++;
//}
//Console.WriteLine($"Четных: {even}");
//Console.WriteLine($"Нечетных: {odd}");

//задание5
//Console.Write("Сколько игроков? ");
//int с = int.Parse(Console.ReadLine());
//int[] time = new int[с];
//for (int i = 0; i < с; i++)
//{
//    time[i] = int.Parse(Console.ReadLine());
//}
//int min = time[0];
//for (int i = 1; i < time.Length; i++)
//{
//    if (time[i] < min)
//    {
//        min = time[i];
//    }
//}
//Console.WriteLine($"Самое быстрое время: {min} секунд");

//задание 6
//Console.Write("Сколько игр? ");
//int с = int.Parse(Console.ReadLine());
//string[] res = new string[с];
//int win = 0;
//int los = 0;
//for (int i = 0; i < с; i++)
//{
//    res[i] = Console.ReadLine();
//    if (res[i] == "win")
//        win++;
//    else if (res[i] == "loss")
//        los++;
//}
//Console.WriteLine($"{win} побед и {los} поражений");

//задание 7
//Console.Write("Сколько игр? ");
//int с = int.Parse(Console.ReadLine());
//int[] point = new int[с];
//int sum = 0;
//for (int i = 0; i < с; i++)
//{
//    point[i] = int.Parse(Console.ReadLine());
//    sum += point[i];
//}
//double a = (double)sum / с;
//Console.WriteLine($"Среднее количество очков: {a}");

//задане 8
//List<string> inv = new List<string>();
//Console.Write("Сколько предметов? ");
//int с = int.Parse(Console.ReadLine());
//for (int i = 0; i < с; i++)
//{
//    inv.Add(Console.ReadLine());
//}
//Console.WriteLine("\nинвентарь:");
//foreach (string item in inv)
//{
//    Console.WriteLine(item);
//}
//for (int i = 0; i < inv.Count; i++)
//{
//    if (inv[i] == "Ласточка")
//    {
//        inv[i] = "Кошка";
//    }
//}
//Console.WriteLine("\nОбновленный инвентарь:");
//foreach (string item in inv)
//{
//    Console.WriteLine(item);
//}

задание 9
List<string> com = new List<string>();
List<string> role = new List<string>();
Console.Write("Сколько компаньонов? ");
int c = int.Parse(Console.ReadLine());
Console.WriteLine("\nВведите имена:");
for (int i = 0; i < c; i++)
{
    com.Add(Console.ReadLine());
}
Console.WriteLine("\nВведите роли:");
for (int i = 0; i < c; i++)
{
    role.Add(Console.ReadLine());
}
Console.WriteLine("\nРаспределение ролей:");
for (int i = 0; i < c; i++)
{
    Console.WriteLine($"{role[i]}: {com[i]}");
}