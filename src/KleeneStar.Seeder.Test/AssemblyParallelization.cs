using Xunit.Sdk;

// every test seeds a database of its own, so the tests of one class may run side by side too:
// nearly all of them are in one class, which would otherwise run them one after another
[assembly: Xunit.v3.Parallelization(Mode = ParallelMode.All)]
