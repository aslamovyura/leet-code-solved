public class FooBar {
    private int n;

    private static SemaphoreSlim _fooSem;
    private static SemaphoreSlim _barSem;

    public FooBar(int n) {
        this.n = n;

        _fooSem = new SemaphoreSlim(initialCount: 0, maxCount: 1);
        _barSem = new SemaphoreSlim(initialCount: 0, maxCount: 1);
    }

    public void Foo(Action printFoo) {
        
        for (int i = 0; i < n; i++) {
            
            if (i != 0)
                _barSem.Wait();

        	// printFoo() outputs "foo". Do not change or remove this line.
        	printFoo();
            _fooSem.Release();
        }
    }

    public void Bar(Action printBar) {
        
        for (int i = 0; i < n; i++) {
            
            _fooSem.Wait();
            // printBar() outputs "bar". Do not change or remove this line.
        	printBar();
            _barSem.Release();
        }
    }
}


// TO run:
/*
var foobar = new FooBar(n:3);

var threadA = new Thread(() => foobar.Foo(() => Console.Write("foo")));
var threadB = new Thread(() => foobar.Bar(() => Console.Write("bar")));


threadA.Start();
threadB.Start();

*/