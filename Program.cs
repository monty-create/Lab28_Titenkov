Console.Write("Введите фамилию и имя: ");
string fullName = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrWhiteSpace(fullName))
{
 Console.WriteLine("ФИО не введено.");
 return;
}

int total = 0;

foreach (char symbol in fullName)
{
 total += symbol;
}

int variant = total % 8 + 1;

Console.WriteLine($"Ваш вариант: №{variant}");


Console.WriteLine();
Console.WriteLine("Линейный поиск");

int[] numbers1 = { 12, 7, 25, 3, 18 };
int[] targets1 = { 18, 100, 12 };

foreach (int target in targets1)
{
 int index = -1;

 for (int i = 0; i < numbers1.Length; i++)
 {
 if (numbers1[i] == target)
 {
 index = i;
 break;
 }
 }

 if (index >= 0)
 {
 Console.WriteLine($"Число {target} найдено. Индекс: {index}");
 }
 else
 {
 Console.WriteLine($"Число {target} не найдено.");
 }
}


Console.WriteLine();
Console.WriteLine("Array.IndexOf");

int[] numbers3 = { 12, 7, 25, 3, 18 };

int index1 = Array.IndexOf(numbers3, 25);
int index2 = Array.IndexOf(numbers3, 100);

Console.WriteLine($"Индекс числа 25: {index1}");
Console.WriteLine($"Индекс числа 100: {index2}");

int[] numbers3b = { 15, 4, 27, 8, 4, 19 };

Console.WriteLine($"Индекс числа 27: {Array.IndexOf(numbers3b, 27)}");
Console.WriteLine($"Индекс числа 4: {Array.IndexOf(numbers3b, 4)}");
Console.WriteLine($"Индекс числа 100: {Array.IndexOf(numbers3b, 100)}");


Console.WriteLine();
Console.WriteLine("Сортировка массива");

int[] numbers4 = { 31, 8, 42, 17, 3, 23, 12 };

Console.WriteLine("Исходный массив:");
Console.WriteLine(string.Join(", ", numbers4));

Array.Sort(numbers4);

Console.WriteLine("После сортировки:");
Console.WriteLine(string.Join(", ", numbers4));

Array.Reverse(numbers4);

Console.WriteLine("После разворота:");
Console.WriteLine(string.Join(", ", numbers4));


Console.WriteLine();
Console.WriteLine("Бинарный поиск");

int[] numbers5 = { 31, 8, 42, 17, 3, 23, 12 };
int[] targets5 = { 23, 8, 42, 100 };

Array.Sort(numbers5);

Console.WriteLine($"Отсортированный массив: {string.Join(", ", numbers5)}");

foreach (int target in targets5)
{
 int left = 0;
 int right = numbers5.Length - 1;
 int index = -1;

 while (left <= right)
 {
 int mid = left + (right - left) / 2;

 if (numbers5[mid] == target)
 {
 index = mid;
 break;
 }
 else if (numbers5[mid] < target)
 {
 left = mid + 1;
 }
 else
 {
 right = mid - 1;
 }
 }

 if (index >= 0)
 {
 Console.WriteLine($"Число {target} найдено. Индекс: {index}");
 }
 else
 {
 Console.WriteLine($"Число {target} не найдено.");
 }
}

int[] numbers5b = { 50, 6, 33, 19, 71, 2, 44 };
int targetB = 33;

Array.Sort(numbers5b);

Console.WriteLine($"Другой массив: {string.Join(", ", numbers5b)}");

int leftB = 0;
int rightB = numbers5b.Length - 1;
int indexB = -1;

while (leftB <= rightB)
{
 int midB = leftB + (rightB - leftB) / 2;

 if (numbers5b[midB] == targetB)
 {
 indexB = midB;
 break;
 }
 else if (numbers5b[midB] < targetB)
 {
 leftB = midB + 1;
 }
 else
 {
 rightB = midB - 1;
 }
}

if (indexB >= 0)
{
 Console.WriteLine($"Число {targetB} найдено. Индекс: {indexB}");
}
else
{
 Console.WriteLine($"Число {targetB} не найдено.");
}


Console.WriteLine();
Console.WriteLine("Array.BinarySearch");

int[] numbers6 = { 31, 8, 42, 17, 3, 23, 12 };
int[] targets6 = { 12, 100 };

Array.Sort(numbers6);

Console.WriteLine($"Массив: {string.Join(", ", numbers6)}");

foreach (int target in targets6)
{
 int builtIndex = Array.BinarySearch(numbers6, target);

 int left = 0;
 int right = numbers6.Length - 1;
 int ownIndex = -1;

 while (left <= right)
 {
 int mid = left + (right - left) / 2;

 if (numbers6[mid] == target)
 {
 ownIndex = mid;
 break;
 }
 else if (numbers6[mid] < target)
 {
 left = mid + 1;
 }
 else
 {
 right = mid - 1;
 }
 }

 if (builtIndex >= 0)
 {
 Console.WriteLine($"Array.BinarySearch: число {target} найдено. Индекс: {builtIndex}");
 }
 else
 {
 Console.WriteLine($"Array.BinarySearch: число {target} не найдено.");
 }

 if (ownIndex >= 0)
 {
 Console.WriteLine($"Свой поиск: число {target} найдено. Индекс: {ownIndex}");
 }
 else
 {
 Console.WriteLine($"Свой поиск: число {target} не найдено.");
 }
}


// Самостоятельная задача Г

int[] numbersG = { 51, 12, 36, 7, 24, 43, 18 };
int targetG = 100;

Array.Sort(numbersG);

Console.WriteLine($"Отсортированный массив: {string.Join(", ", numbersG)}");

int leftG = 0;
int rightG = numbersG.Length - 1;
int indexG = -1;

while (leftG <= rightG)
{
 int midG = leftG + (rightG - leftG) / 2;

 if (numbersG[midG] == targetG)
 {
 indexG = midG;
 break;
 }
 else if (numbersG[midG] < targetG)
 {
 leftG = midG + 1;
 }
 else
 {
 rightG = midG - 1;
 }
}

if (indexG >= 0)
{
 Console.WriteLine($"Индекс найденного числа: {indexG}");
}
else
{
 Console.WriteLine("Число не найдено.");
}


// Индивидуальный вариант 5

int[] numbersV5 = { 25, 8, 64, 13, 37, 2, 49 };
int targetV5 = 2;

Console.WriteLine($"Исходный массив: {string.Join(", ", numbersV5)}");

Array.Sort(numbersV5);

Console.WriteLine($"Отсортированный массив: {string.Join(", ", numbersV5)}");

int leftV5 = 0;
int rightV5 = numbersV5.Length - 1;
int indexV5 = -1;

while (leftV5 <= rightV5)
{
 int midV5 = leftV5 + (rightV5 - leftV5) / 2;

 if (numbersV5[midV5] == targetV5)
 {
 indexV5 = midV5;
 break;
 }
 else if (numbersV5[midV5] < targetV5)
 {
 leftV5 = midV5 + 1;
 }
 else
 {
 rightV5 = midV5 - 1;
 }
}

if (indexV5 >= 0)
{
 Console.WriteLine($"Индекс найденного числа: {indexV5}");
}
else
{
 Console.WriteLine("Число не найдено.");
}