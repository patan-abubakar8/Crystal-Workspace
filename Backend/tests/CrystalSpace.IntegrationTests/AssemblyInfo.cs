using Xunit;

// The suite shares one API host and one Postgres database; run the collections sequentially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
