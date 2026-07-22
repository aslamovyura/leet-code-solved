
using System.Runtime.CompilerServices;

public class ZeroEvenOdd {
    private int n;
    
    private static SemaphoreSlim semZero;
    private static SemaphoreSlim semEven;
    private static SemaphoreSlim semOdd;


    public ZeroEvenOdd(int n) {
        this.n = n;

        semZero = new SemaphoreSlim(initialCount: 1, maxCount: 1);
        semEven = new SemaphoreSlim(initialCount: 0, maxCount: 1);
        semOdd = new SemaphoreSlim(initialCount: 0, maxCount: 1);
    }

    // printNumber(x) outputs "x", where x is an integer.
    public void Zero(Action<int> printNumber) {
        
        for (int i = 1; i<=n; i++)
        {
            semZero.Wait();
            printNumber(0);

            if (i % 2 == 0)
            {
                semEven.Release();
            }
            else
            {
                semOdd.Release();
            }
        }
    }

    public void Even(Action<int> printNumber) {

        for (int i = 2; i <= n; i += 2)
        {
            semEven.Wait();
            printNumber(i);
            semZero.Release();
        }
    }

    public void Odd(Action<int> printNumber) {

        for (int i = 1; i <= n; i += 2)
        {
            semOdd.Wait();
            printNumber(i);
            semZero.Release();
        }
    }
}



// TO run:
/*
using System.Threading;


var zeroEvenOdd = new ZeroEvenOdd(n:3);

var threadA = new Thread(() => zeroEvenOdd.Zero((int a) => Console.Write(a)));
var threadB = new Thread(() => zeroEvenOdd.Even((int b) => Console.Write(b)));
var threadC = new Thread(() => zeroEvenOdd.Odd((int c) => Console.Write(c)));


threadA.Start();
threadB.Start();
threadC.Start();
*/