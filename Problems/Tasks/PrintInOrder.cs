
using System.Threading;

public class Foo {

    private static SemaphoreSlim _sem1;
    private static SemaphoreSlim _sem2;

    public Foo() {
        _sem1 = new(initialCount:0, maxCount: 1);
        _sem2 = new(initialCount:0, maxCount: 1);
    }

    public void First(Action printFirst) {
        
        // printFirst() outputs "first". Do not change or remove this line.
        printFirst();
        _sem1.Release();
    }

    public void Second(Action printSecond) {
        
        _sem1.Wait();
        // printSecond() outputs "second". Do not change or remove this line.
        printSecond();
        _sem2.Release();
    }

    public void Third(Action printThird) {
        
        _sem2.Wait();
        // printThird() outputs "third". Do not change or remove this line.
        printThird();
    }
}



// TO run this code from Program.cs:

/*
var foo = new Foo();

var threadA = new Thread(() => foo.First(() => Console.Write("first")));
var threadB = new Thread(() => foo.Second(() => Console.Write("second")));
var threadC = new Thread(() => foo.Third(() => Console.Write("third")));


threadB.Start();
threadC.Start();
threadA.Start();
*/
