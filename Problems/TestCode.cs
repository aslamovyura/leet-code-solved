// var outer = Task.Factory.StartNew(() =>      // внешняя задача
// {
//     Console.WriteLine("Outer task starting...");
//     var inner = Task.Factory.StartNew(() =>  // вложенная задача
//     {
//         Console.WriteLine("Inner task starting...");
//         Thread.Sleep(2000);
//         Console.WriteLine("Inner task finished.");
//     }, TaskCreationOptions.AttachedToParent);
//     Console.WriteLine("Outer task finished.");
// });
// outer.Wait(); // ожидаем выполнения внешней задачи
// Console.WriteLine("End of Main");



// Task[] tasks1 = new Task[3]
// {
//     new Task(() => Console.WriteLine("First Task")),
//     new Task(() => Console.WriteLine("Second Task")),
//     new Task(() => Console.WriteLine("Third Task"))
// };
// // запуск задач в массиве
// foreach (var t in tasks1)
//     t.Start();

// // Task.WaitAll(tasks1);
// Task.WaitAny(tasks1);
// // Console.WriteLine("Завершение метода Main");


// int n1 =4, n2 = 5;
// Task<int> sumTask = new Task<int>(() => Sum(n1, n2));
// sumTask.Start();
//  int result = sumTask.Result;
// Console.WriteLine($"{n1} + {n2} = {result}"); // 4 + 5 = 9

// int Sum(int a, int b) => a + b;



// Task task1 = new Task(() => Console.WriteLine($"Current Task: {Task.CurrentId}"));

// // задача продолжения
// Task task2 = task1.ContinueWith(t =>
//     Console.WriteLine($"Current Task: {Task.CurrentId}  Previous Task: {t.Id}"));

// Task task3 = task2.ContinueWith(t =>
//     Console.WriteLine($"Current Task: {Task.CurrentId}  Previous Task: {t.Id}"));


// Task task4 = task3.ContinueWith(t =>
//     Console.WriteLine($"Current Task: {Task.CurrentId}  Previous Task: {t.Id}"));

// task1.Start();

// task4.Wait();   //  ждем завершения последней задачи
// Console.WriteLine("Конец метода Main");



// Parallel.For(1, 5, Square);

// // вычисляем квадрат числа
// void Square(int n)
// {
//     Console.WriteLine($"Выполняется задача {Task.CurrentId}");
//     Console.WriteLine($"Квадрат числа {n} равен {n * n}");
//     Thread.Sleep(2000);
// }


// CancellationTokenSource cancellationTokenSource = new();
// var token = cancellationTokenSource.Token;


// var task = new Task(() =>
// {
//     int i = 1;
//     token.Register(()=>
//     {
//         Console.WriteLine("Operation Cancelled!");
//         i = 10;
//     });

//     for(; i< 10; i++)
//     {
//         Console.WriteLine($"Квадрат числа {i} равен {i * i}");
//         Thread.Sleep(400);
//     };
// }, token);

// task.Start();

// Thread.Sleep(1000);

// cancellationTokenSource.Cancel();

// Thread.Sleep(1000);

// Console.WriteLine($"Task Status: {task.Status}");
// cancellationTokenSource.Dispose(); // освобождаем ресурсы


// using System.Diagnostics;

// var stopwatch = new Stopwatch();
// stopwatch.Start();

// // await PrintNameAsync("Tom");
// // await PrintNameAsync("Bob");
// // await PrintNameAsync("Sam");



// var tomTask = PrintNameAsync("Tom");
// var bobTask = PrintNameAsync("Bob");
// var samTask = PrintNameAsync("Sam");

// await tomTask;
// await bobTask;
// await samTask;



// stopwatch.Stop();
// Console.WriteLine($"Elapsed total seconds: {stopwatch.Elapsed.TotalSeconds} sec.");


// // определение асинхронного метода
// async Task PrintNameAsync(string name)
// {
//     await Task.Delay(3000);     // имитация продолжительной работы
//     Console.WriteLine(name);
// }



// PrintAsync("Hello World");
// PrintAsync("Hello METANIT.COM");

// Console.WriteLine("Main End");
// await Task.Delay(3000); // ждем завершения задач

// // определение асинхронного метода
// async void PrintAsync(string message)
// {
//     await Task.Delay(1000);     // имитация продолжительной работы
//     Console.WriteLine(message);
// }   


// // определяем и запускаем задачи
// var task1 = SquareAsync(4);
// var task2 = SquareAsync(5);
// var task3 = SquareAsync(6);

// // ожидаем завершения всех задач
// int[] results = await Task.WhenAll(task1, task2, task3);
// // получаем результаты:
// foreach (int result in results)
//     Console.WriteLine(result);

// async Task<int> SquareAsync(int n)
// {
//     await Task.Delay(1000);
//     return n * n;
// }




// // определяем и запускаем задачи
// var task1 = PrintAsync("H");
// var task2 = PrintAsync("Hi");
// var allTasks = Task.WhenAll(task1, task2);
// try
// {
//     await allTasks;
// }
// catch (Exception ex)
// {
//     Console.WriteLine($"Exception: {ex.Message}");
//     Console.WriteLine($"IsFaulted: {allTasks.IsFaulted}");
//     if(allTasks.Exception is not null)
//     {
//         foreach (var exception in allTasks.Exception.InnerExceptions)
//         {
//             Console.WriteLine($"InnerException: {exception.Message}");
//         }
//     }
// }

// async Task PrintAsync(string message)
// {
//     // если длина строки меньше 3 символов, генерируем исключение
//     if (message.Length < 3)
//         throw new ArgumentException($"Invalid string: {message}");
//     await Task.Delay(1000);     // имитация продолжительной операции
//     Console.WriteLine(message);
// }



// await foreach (var number in GetNumbersAsync())
// {
//     Console.WriteLine(number);
// }

// async IAsyncEnumerable<int> GetNumbersAsync()
// {
//     for (int i = 0; i < 10; i++)
//     {
//         await Task.Delay(100);
//         yield return i;
//     }
// }



// using System.Data;

// int i = 0;
// Parallel.For(1, 10, PrintAndIncrement);

// void PrintAndIncrement(int a) => Console.WriteLine(a++);





// int counter = 0; // Глобальная переменная

// Parallel.For(0, 1000, i =>
// {
//     // ❌ ОПАСНО: Несколько потоков одновременно изменяют counter
//     counter++; 
// });

// Console.WriteLine($"Counter: {counter}");



// int counter = 0; // Глобальная переменная

// Parallel.For(0, 1000, i =>
// {
//     Interlocked.Increment(ref counter);
// });

// Console.WriteLine($"Counter: {counter}");



// using System.Collections.Concurrent;

// int counter = 0; // Глобальная переменная
// var lockObject = new object();

// Parallel.For(0, 1000, i =>
// {
//     lock (lockObject)
//     {
//         counter++;
//     }
// });

// Console.WriteLine($"Counter: {counter}");




// using System.Collections.Concurrent;

// var dict = new ConcurrentDictionary<string, int>();
// dict.TryAdd("counter", 0);
// // int counter = 0; // Глобальная переменная
// // var lockObject = new object();

// Parallel.For(0, 1000, i =>
// {
//     // while (true)
//     // {
//     //     if (dict.TryGetValue("counter", out int currentValue))
//     //     {
//     //         if (dict.TryUpdate(key: "counter", newValue:currentValue+1, currentValue))
//     //         {
//     //             break;
//     //         }
//     //     }
//     // }
    
//     // Use retry under the hood.
//     dict.AddOrUpdate("counter", 1, (key, oldValue) => oldValue + 1);

//     // lock (lockObject)
//     // {
//     //     counter++;
//     // }
// });

// if (dict.TryGetValue("counter", out int value))
// {
//     Console.WriteLine($"Counter: {value}");
// }





// SELECT SupplierName
// FROM Suppliers
// WHERE EXISTS (
//   SELECT ProductName
//   FROM Products
//   WHERE Products.SupplierID = Suppliers.SupplierID AND Price < 10
// );




// SELECT ProductName 
// FROM Products
// WHERE ProductID = ANY (SELECT ProductID FROM OrderDetails WHERE Quantity = 10);


// SELECT *
// from Products


// SELECT 
// CategoryID,
// SUM(Price) OVER (PARTITION BY SupplierID) AS SupplierTotalPrice
// FROM Products



// 1)

// B obj1 = new A();  // ошибка компиляции, так как нельзя присвоить объект базового класса производному классу
// obj1.Foo();
 
// B obj2 = new B();
// obj2.Foo();
 
// A obj3 = new B();
// obj3.Foo();

// public class A
// {
//     public virtual void Foo()
//     {
//         Console.Write("Class A");
//     }
// }
// public class B: A
// {
//     public override void Foo()
//     {
//         Console.Write("Class B");
//     }
// }


// // 2)

// var s = new S();
// using (s)
// {
//     Console.WriteLine(s.GetDispose());   // False
// }
// Console.WriteLine(s.GetDispose());  // False -- так как структура передается по значению, а не по ссылке, то Dispose() вызывается на копии структуры, а не на оригинале. Поэтому оригинальная структура s не изменяется и dispose остается false.


// public struct S : IDisposable
// {
//     private bool dispose;
//     public void Dispose()
//     {
//         dispose = true;
//     }
//     public bool GetDispose()
//     {
//         return dispose;
//     }
// }



// 3) 

// List<Action> actions = new List<Action>();
// for(var count=0; count<10; count++)
// {
//     actions.Add(() => Console.WriteLine(count));
// }
// foreach(var action in actions)
// {
//     action(); // 10 раз выведет число 10, так как замыкание захватывает переменную count, а не ее значение на момент создания делегата. Поэтому все делегаты будут ссылаться на одну и ту же переменную count, которая после завершения цикла будет равна 10.
// }



// // 4) 

// int i = 1;
// object obj = i;  // копия значения i присваивается переменной obj
// ++i; // увеличиваем значение i на 1, теперь i равно 2
// Console.WriteLine(i); // Выведет 2
// Console.WriteLine(obj); // Выведет 1, потому что obj хранит копию значения i на момент присвоения, а не ссылку на переменную i.
// Console.WriteLine((short)obj); // An unhandled exception of type 'System.InvalidCastException' occurred in System.Private.CoreLib.dll: 'Unable to cast object of type 'System.Int32' to type 'System.Int16'. Потому что obj хранит значение типа int (System.Int32), и попытка приведения его к типу short (System.Int16) вызывает исключение InvalidCastException, так как прямое приведение между этими типами не поддерживается без явного преобразования.


// // 5)

// var s1 = string.Format("{0}{1}", "abc", "cba");
// var s2 = "abc" + "cba";
// var s3 = "abccba";
 
// Console.WriteLine(s1 == s2);   // True
// Console.WriteLine((object)s1==(object)s2);   // False
// Console.WriteLine(s2==s3);       // True
// Console.WriteLine((object)s2==(object)s3); // True, потому что в одном пуле интернирования.!



// 6)


// static Object syncObject = new Object();

// lock (syncObject)
//     {
//         Write();
//     }

// static void Write()
// {
//     lock (syncObject)
//     {
//         Console.WriteLine("test");   // напишет test 1 раз ю
//     }
// }



// 7) 



// var c = new C();
// A a = c;
 
// a.Print2(); 
// a.Print1(); 
// c.Print2(); 


// public class A
// {
//     public virtual void Print1()
//     {
//         Console.Write("A");
//     }
//     public void Print2()
//     {
//         Console.Write("A");
//     }
// }
// public class B: A
// {
//     public override void Print1()
//     {
//         Console.Write("B");
//     }
// }
// public class C : B
// {
//     new public void Print2()
//     {
//         Console.Write("C");
//     }
// }



// var w = new Wrap(); 
// var wraps = new Wrap[3];
// for(int i=0; i<wraps.Length; i++)
// {
//     wraps[i] = w; 
// }

// var values = wraps.Select(x => x.Value); 
// var results = Square(values);
// int sum = 0;
// int count = 0;
// foreach(var r in results)
// {
//     count++;
//     sum += r;
// }
// Console.WriteLine("Count {0}", count); // 3 
// Console.WriteLine("Sum {0}", sum); // 14

// Console.WriteLine("Count {0}", results.Count());  // 1, 4, 9 , 3
// Console.WriteLine("Sum {0}", results.Sum()); // 1, 4, 9 , 14




// static IEnumerable<int> Square(IEnumerable<int> a)
// {
//     foreach(var r in a)
//     {
//         Console.WriteLine(r * r);
//         yield return r * r;
//     }
// }
// class Wrap
// {
//     private static int init = 0;
//     public int Value
//     {
//         get { return ++init; }
//     }
// }

   



// 13)


// object sync = new object();
// var thread = new Thread(()=>
// {
//     try
//     {
//         Work();
//     }
//     finally
//     {
//         lock (sync)
//         {
//             Monitor.PulseAll(sync);
//         }
//     }
// });
// thread.Start();
// lock (sync)
// {
//     Monitor.Wait(sync);
// }
// Console.WriteLine("test");  



// static void Work()
// {
//     Thread.Sleep(1000);
// }




// 14) 




// try
// {
//     Calc();
// }
// catch (MyCustomException e)
// {
//     Console.WriteLine("Catch MyCustomException");
//     throw;
// }
// catch (DivideByZeroException e)
// {
//     Console.WriteLine("Catch Exception");
// }
// Console.ReadLine();

 
// static void Calc()
// {
//     int result = 0;
//     var x = 5;
//     int y = 0;
//     try
//     {
//         result = x / y;
//     }
//     catch (MyCustomException e)
//     {
//         Console.WriteLine("Catch DivideByZeroException");
//         throw;
//     }
//     catch (Exception e)
//     {
//         Console.WriteLine("Catch Exception");
//     }
//     finally
//     {
//         throw new MyCustomException();
//     }
// }

// class MyCustomException : DivideByZeroException
// {
 
// }

// // Result:  Catch Exception , Catch MyCustomException



// 14) 


// string s1 = "Hello";
// string s2 = s1;          // Копируется ссылка
// s2 = "World";            // Но строка неизменяема!
// Console.WriteLine(s1);   // "Hello" (не изменилось)

// string[] a = { "a" };
// string[] b = { "a" };
// Console.WriteLine(a == b);
// Console.WriteLine(ReferenceEquals(a,b));
// Console.WriteLine(a[0] == b[0]);

// a = b;
// b[0] ="b";
// Console.WriteLine(a[0]);
// Console.WriteLine(b[0]);
// Console.WriteLine(a == b);
// Console.WriteLine(ReferenceEquals(a,b));
// Console.WriteLine(a[0] == b[0]);








// int c = 3;
// Console.Write(Sum(5,3,out c)+" ");
// Console.Write(c);
// Console.ReadLine();
    
// static int Sum(int a, int b, out int c)
// {
//     return a + b;
// }




// var a = null;
// a = 10;
// Console.WriteLine(a);
// Console.ReadLine();




// try
// {
//     var array = new int[] { 1, 2 };
//     Console.Write(array[5]);
// }
// catch(ApplicationException e)
// {
//     Console.Write(1);
// }

// catch(SystemException e)
// {
//     Console.Write(2);   // this
// }
// catch(Exception e)
// {
//     Console.Write(3);
// }
// Console.ReadLine();




// 58)


// var test = new Test();
// try
// {
//     test.Print();
// }
// catch (Exception)
// {
//     Console.Write("5");
// }
// finally
// {
//     Console.Write("4");
// }
// Console.ReadLine();


// class Test
// {
//     public void Print()
//     {
//         try
//         {
//             throw new Exception();
//         }
//         catch (Exception)
//         {
//             Console.Write("9");
//             throw new Exception();
//         }
//         finally
//         {
//             Console.Write("2");
//         }
//     }
// }

// // 9254
    