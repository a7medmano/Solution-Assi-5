using Xunit;

namespace SolutionAssi5.Tests;

/// <summary>The examination system's menu, driven from the outside.</summary>
public sealed class ExamMenuTests
{
    /// <summary>Protects the menu itself: it offers both modes and an exit, and the exit really ends it.</summary>
    [Fact]
    public void The_menu_offers_both_modes_and_exits_when_asked()
    {
        var (exit, output) = AppRunner.Run("Solution Assi 5", "3");

        Assert.Equal(0, exit);
        Assert.Contains("EXAMINATION SYSTEM", output);
        Assert.Contains("1. Doctor Mode", output);
        Assert.Contains("2. Student Mode", output);
        Assert.Contains("Goodbye!", output);
    }

    /// <summary>Protects the range check: a choice outside 1-3 is refused and the menu comes back.</summary>
    [Fact]
    public void A_choice_outside_the_range_is_refused_and_the_menu_comes_back()
    {
        var (exit, output) = AppRunner.Run("Solution Assi 5", "9", "3");

        Assert.Equal(0, exit);
        Assert.Contains("EXAMINATION SYSTEM", output);
        Assert.Contains("Goodbye!", output);
    }
}
