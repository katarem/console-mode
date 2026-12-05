using System.Runtime.InteropServices;

namespace ConsoleMode.Native;

/// <summary>
/// Reports every time Windows wakes up from sleep or hibernation, including unattended wakes such as Wake-on-LAN from
/// the phone. <c>SystemEvents.PowerModeChanged</c> is not enough: it only reports a resume once someone touches the
/// keyboard or mouse (PBT_APMRESUMESUSPEND), never the automatic one (PBT_APMRESUMEAUTOMATIC).
/// </summary>
public sealed class ResumeWatcher : IDisposable
{
    private readonly DeviceNotifyCallback _callback; // kept alive so the GC does not collect it while Windows uses it
    private readonly IntPtr _parameters;
    private IntPtr _registration;

    /// <summary>Raised on a Windows thread.</summary>
    public event Action? Resumed;

    public ResumeWatcher()
    {
        _callback = OnPowerEvent;
        _parameters = Marshal.AllocHGlobal(Marshal.SizeOf<DeviceNotifySubscribeParameters>());
        Marshal.StructureToPtr(new DeviceNotifySubscribeParameters
        {
            Callback = Marshal.GetFunctionPointerForDelegate(_callback),
            Context = IntPtr.Zero,
        }, _parameters, false);

        var error = PowerRegisterSuspendResumeNotification(DEVICE_NOTIFY_CALLBACK, _parameters, out _registration);
        if (error != 0)
        {
            Marshal.FreeHGlobal(_parameters);
            throw new System.ComponentModel.Win32Exception((int)error, "Cannot subscribe to the resume notifications");
        }
    }

    private uint OnPowerEvent(IntPtr context, uint type, IntPtr setting)
    {
        if (type is PBT_APMRESUMEAUTOMATIC or PBT_APMRESUMESUSPEND)
        {
            Resumed?.Invoke();
        }
        return 0;
    }

    public void Dispose()
    {
        if (_registration == IntPtr.Zero)
        {
            return;
        }
        PowerUnregisterSuspendResumeNotification(_registration);
        _registration = IntPtr.Zero;
        Marshal.FreeHGlobal(_parameters);
    }

    private const uint DEVICE_NOTIFY_CALLBACK = 2;
    private const uint PBT_APMRESUMESUSPEND = 0x7;
    private const uint PBT_APMRESUMEAUTOMATIC = 0x12;

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate uint DeviceNotifyCallback(IntPtr context, uint type, IntPtr setting);

    [StructLayout(LayoutKind.Sequential)]
    private struct DeviceNotifySubscribeParameters
    {
        public IntPtr Callback;
        public IntPtr Context;
    }

    [DllImport("powrprof.dll")]
    private static extern uint PowerRegisterSuspendResumeNotification(uint flags, IntPtr recipient, out IntPtr registrationHandle);

    [DllImport("powrprof.dll")]
    private static extern uint PowerUnregisterSuspendResumeNotification(IntPtr registrationHandle);
}
