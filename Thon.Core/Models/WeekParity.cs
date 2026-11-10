namespace Thon.Core.Models;

/// <summary>
/// Чётность недели, по которой проходит занятие.
/// </summary>
public enum WeekParity
{
    /// <summary>
    /// Каждую неделю.
    /// </summary>
    Every = 0,

    /// <summary>
    /// По нечётным неделям.
    /// </summary>
    Odd = 1,

    /// <summary>
    /// По чётным неделям.
    /// </summary>
    Even = 2,
}
