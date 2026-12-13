using Xunit;

// The connector and catalogue tests share one PostgreSQL database and several demo
// retailers. Running test classes in parallel would let one class change the state
// another class is checking, so the suite runs one class at a time.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
