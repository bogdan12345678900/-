//                                                1
// int[] array = { 1, 45, 12, 89, 32, 10, 99, 56 };
// int max1 = 0, max2 = 0;
//
// Thread t1 = new Thread(() => max1 = array.Take(array.Length / 2).Max());
// Thread t2 = new Thread(() => max2 = array.Skip(array.Length / 2).Max());
//
// t1.Start(); t2.Start();
// t1.Join(); t2.Join();
//
// Console.WriteLine($"Глобальний максимум: {Math.Max(max1, max2)}");

//                                                 2

// List<Thread> threads = new List<Thread>();
// for (int i = 1; i <= 5; i++)
// {
//     int index = i;
//     Thread t = new Thread(() => File.WriteAllLines($"log{index}.txt", Enumerable.Range(1, 10).Select(n => $"Рядок {n} потоку {index}")));
//     threads.Add(t);
//     t.Start();
// }
// threads.ForEach(t => t.Join());
//
// for (int i = 1; i <= 5; i++) Console.WriteLine(File.ReadAllText($"log{i}.txt"));


//                                                 3

// void SelectionSort(int[] arr) {
//     for (int i = 0; i < arr.Length - 1; i++) {
//         int minIdx = i;
//         for (int j = i + 1; j < arr.Length; j++) if (arr[j] < arr[minIdx]) minIdx = j;
//         (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
//     }
// }
//
// int[] bigArr = { 20, 1, 15, 3, 9, 7, 5, 11, 19, 2, 4, 18, 6, 17, 8, 16, 10, 14, 12, 13 };
// int[][] parts = new int[4][];
// Thread[] sortThreads = new Thread[4];
//
// for (int i = 0; i < 4; i++) {
//     int idx = i;
//     parts[i] = bigArr.Skip(idx * 5).Take(5).ToArray();
//     sortThreads[i] = new Thread(() => SelectionSort(parts[idx]));
//     sortThreads[i].Start();
// }
// foreach (var t in sortThreads) t.Join();
// var result = parts.SelectMany(x => x).OrderBy(x => x).ToArray();
// Console.WriteLine(string.Join(", ", result));

//                                                  4
// Thread timerThread = new Thread(() => {
//     for (int i = 10; i >= 0; i--) {
//         Console.WriteLine($"[Таймер]: {i} сек");
//         Thread.Sleep(1000);
//     }
// });
// timerThread.Start();
//
// Console.WriteLine("Головний потік: Початок обчислень...");
// Thread.Sleep(5000);
// Console.WriteLine("Головний потік: Роботу завершено!");


//                                                  5
// int totalSum = 0;
// object lockObj = new object();
// string[] files = { "f1.txt", "f2.txt", "f3.txt", "f4.txt" };
//
// Parallel.ForEach(files, file => {
//     int localSum = File.ReadAllLines(file).Select(int.Parse).Sum();
//     lock(lockObj) totalSum += localSum;
// });
// Console.WriteLine($"Загальна сума: {totalSum}");



//                                                   6

// Parallel.For(2, 11, i => {
//     var lines = Enumerable.Range(1, 10).Select(j => $"{i} x {j} = {i * j}");
//     File.WriteAllLines($"table_{i}.txt", lines);
// });
// Console.WriteLine(File.ReadAllText("table_5.txt"));

//                                                  7

// string text = "Це великий текст який ми ділимо на три рівні частини";
// string[] partsOfText = { "Це великий текст", "який ми ділимо", "на три частини" };
// int totalWords = 0;
//
// Parallel.ForEach(partsOfText, p => {
//     int count = p.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
//     Interlocked.Add(ref totalWords, count);
// });
// Console.WriteLine($"Всього слів: {totalWords}");


//                                                 8

// var downloadTasks = Enumerable.Range(1, 5).Select(async i => {
//     int size = new Random().Next(1, 5);
//     await Task.Delay(size * 1000);
//     Console.WriteLine($"Файл {i} завантажено за {size}с");
//     return i;
// }).ToList();
//
// var results = await Task.WhenAll(downloadTasks);
// Console.WriteLine("Всі файли завантажені.");

//                                                9
// string[] students = { "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9", "S10", "S11", "S12" };
// Random rnd = new Random();
//
// Parallel.For(0, 3, i => {
//     var group = students.Skip(i * 4).Take(4);
//     double avg = group.Select(_ => rnd.Next(60, 100)).Average();
//     File.WriteAllText($"group_{i}.txt", $"Average: {avg}");
// });


//                                                10
// bool IsPrime(int n) {
//     if (n < 2) return false;
//     for (int i = 2; i * i <= n; i++) if (n % i == 0) return false;
//     return true;
// }
//
// int[] numbers = Enumerable.Range(1, 1000).ToArray();
// ConcurrentBag<int> primes = new ConcurrentBag<int>();
//
// Parallel.ForEach(Partitioner.Create(0, 1000, 250), range => {
//     for (int i = range.Item1; i < range.Item2; i++) {
//         if (IsPrime(numbers[i])) primes.Add(numbers[i]);
//     }
// });
// Console.WriteLine($"Знайдено простих чисел: {primes.Count}");