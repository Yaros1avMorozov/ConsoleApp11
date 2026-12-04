namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {string subject = "Программирование";

foreach (char letter in subject) {
    Console.WriteLine(letter);
}
Console.WriteLine($"Всего букв: {subject.Length}");


         int[] grades = { 4, 5, 3, 5, 4 };
int sum = 0;

foreach (int grade in grades) {
    Console.WriteLine(grade);
    sum += grade;
}

double average = (double)sum / grades.Length;
Console.WriteLine($"Сумма оценок: {sum}");
Console.WriteLine($"Средний балл: {average}");


         string[] students = { "Аня", "Ярослав", "Вика" };
int count = 0;

foreach (string student in students) {
    Console.WriteLine(student);
    count++;
}

Console.WriteLine($"Всего учеников: {count}");


         int[] points = { 10, 20, 15 };

for (int i = 0; i < points.Length; i++) {
    points[i] = points[i] + 5;
    Console.WriteLine(points[i]);
}


         string[] students = { "Аня", "Борис", "Вика" };
int number = 1;

foreach (string student in students) {
    Console.WriteLine($"{number}. {student}");
    number++;
}



         int[] numbers = { 12, 5, 8, 20, 15 };
int sum = 0;

foreach (int num in numbers) {
    Console.WriteLine(num);
    sum += num;
}
Console.WriteLine($"Сумма чисел: {sum}");




         string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

foreach (string day in days) {
    Console.WriteLine($"{day}!");
}

        }
    }
}
