using System;

namespace Assignment3
{
    // Immutable transaction model (record as required)
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
}
