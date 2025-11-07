using System;

public interface IProgressSource
{
    int TotalCount { get; }
    int CurrentCount { get; }

    event Action<int> OnProgressChanged;
    event Action OnCompleted;
}