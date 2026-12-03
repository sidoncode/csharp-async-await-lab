namespace AsyncLab.Core;

/// <summary>
/// A tiny data record used by every demo in the lab.
/// WHAT: an immutable record with two properties.
/// WHY:  we need *something* to load slowly; the shape of the data is not the lesson.
/// </summary>
public record Customer(int Id, string Name);
