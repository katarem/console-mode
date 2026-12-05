using ConsoleMode.Core;

namespace ConsoleMode.Tests;

public class DeviceWaitPolicyTests
{
    private static readonly TimeSpan Seconds30 = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan Minutes3 = TimeSpan.FromMinutes(3);
    private static readonly TimeSpan Hours3 = TimeSpan.FromHours(3);
    private static readonly TimeSpan Exactly2Minutes = TimeSpan.FromMinutes(2);

    [Fact]
    public void TheShortWaitIsFiveSecondsAndTheLongOneFortySeconds()
    {
        Assert.Equal(TimeSpan.FromSeconds(5), DeviceWaitPolicy.Short);
        Assert.Equal(TimeSpan.FromSeconds(40), DeviceWaitPolicy.Long);
        Assert.Equal(TimeSpan.FromMinutes(2), DeviceWaitPolicy.WakeWindow);
    }

    [Fact]
    public void LongAfterStartingAndWithoutResumingTheWaitIsShort() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Hours3, Hours3, null));

    [Fact]
    public void LongAfterStartingAndResumingTheWaitIsShort() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Hours3, Hours3, Minutes3));

    [Fact]
    public void RightAfterWindowsStartsTheWaitIsLong() =>
        Assert.Equal(DeviceWaitPolicy.Long, DeviceWaitPolicy.For(Seconds30, Seconds30, null));

    [Fact]
    public void RightAfterTheAppStartsTheWaitIsLongEvenIfWindowsHasBeenUpForHours() =>
        Assert.Equal(DeviceWaitPolicy.Long, DeviceWaitPolicy.For(Hours3, Seconds30, null));

    [Fact]
    public void RightAfterThePcResumesTheWaitIsLong() =>
        Assert.Equal(DeviceWaitPolicy.Long, DeviceWaitPolicy.For(Hours3, Hours3, Seconds30));

    [Fact]
    public void WithoutAResumeAShortUptimeStillGivesTheLongWait() =>
        Assert.Equal(DeviceWaitPolicy.Long, DeviceWaitPolicy.For(Seconds30, Hours3, null));

    [Fact]
    public void ExactlyTwoMinutesAfterStartingAndResumingTheWaitIsShort() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Exactly2Minutes, Exactly2Minutes, Exactly2Minutes));

    [Fact]
    public void ExactlyTwoMinutesOfUptimeGivesTheShortWait() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Exactly2Minutes, Hours3, null));

    [Fact]
    public void ExactlyTwoMinutesSinceTheAppStartedGivesTheShortWait() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Hours3, Exactly2Minutes, null));

    [Fact]
    public void ExactlyTwoMinutesSinceResumingGivesTheShortWait() =>
        Assert.Equal(DeviceWaitPolicy.Short, DeviceWaitPolicy.For(Hours3, Hours3, Exactly2Minutes));

    [Fact]
    public void JustUnderTwoMinutesSinceResumingGivesTheLongWait() =>
        Assert.Equal(DeviceWaitPolicy.Long, DeviceWaitPolicy.For(Hours3, Hours3, Exactly2Minutes - TimeSpan.FromMilliseconds(1)));
}
