namespace ConsoleMode.Core;

/// <summary>
/// How long a mode switch waits for the mode's display and audio devices to show up before giving up.
/// </summary>
/// <remarks>
/// Normally a missing device is really missing and the switch should not stay blocked: the wait is short. Right after
/// the PC starts or wakes up (typically turned on from the phone) the TV is still waking up over HDMI and Bluetooth
/// headphones are reconnecting, so the wait is long. Uptime alone is not enough: it includes the time spent asleep, and
/// with Windows Fast Startup turning the PC on does not reset it, but the app does start again with the session.
/// </remarks>
public static class DeviceWaitPolicy
{
    public static readonly TimeSpan Short = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan Long = TimeSpan.FromSeconds(40);

    /// <summary>How long after starting or waking up the PC the long wait applies.</summary>
    public static readonly TimeSpan WakeWindow = TimeSpan.FromMinutes(2);

    /// <param name="sinceBoot">Time since Windows started.</param>
    /// <param name="sinceAppStart">Time since Console Mode started.</param>
    /// <param name="sinceResume">Time since the PC last woke up from sleep or hibernation, or null if it has not.</param>
    public static TimeSpan For(TimeSpan sinceBoot, TimeSpan sinceAppStart, TimeSpan? sinceResume) =>
        sinceBoot < WakeWindow || sinceAppStart < WakeWindow || sinceResume < WakeWindow ? Long : Short;
}
