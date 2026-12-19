using System.Runtime.InteropServices;

namespace NeoShell.App.Services;

public sealed class SystemMetricsService
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private class MemoryStatus
    {
        public uint Length = (uint)Marshal.SizeOf<MemoryStatus>();
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileTime
    {
        public uint Low;
        public uint High;
        public ulong ToUInt64() => ((ulong)High << 32) | Low;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(MemoryStatus buffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);

    private ulong _lastIdle;
    private ulong _lastKernel;
    private ulong _lastUser;
    private bool _hasCpuSample;

    public (double Cpu, double Ram) Read()
    {
        double cpu = ReadCpu();
        double ram = 0;

        var memory = new MemoryStatus();
        if (GlobalMemoryStatusEx(memory))
            ram = memory.MemoryLoad;

        return (Math.Clamp(cpu, 0, 100), Math.Clamp(ram, 0, 100));
    }

    private double ReadCpu()
    {
        if (!GetSystemTimes(out var idle, out var kernel, out var user))
            return 0;

        ulong idleNow = idle.ToUInt64();
        ulong kernelNow = kernel.ToUInt64();
        ulong userNow = user.ToUInt64();

        if (!_hasCpuSample)
        {
            _lastIdle = idleNow;
            _lastKernel = kernelNow;
            _lastUser = userNow;
            _hasCpuSample = true;
            return 0;
        }

        ulong idleDelta = idleNow - _lastIdle;
        ulong kernelDelta = kernelNow - _lastKernel;
        ulong userDelta = userNow - _lastUser;
        ulong total = kernelDelta + userDelta;

        _lastIdle = idleNow;
        _lastKernel = kernelNow;
        _lastUser = userNow;

        if (total == 0) return 0;
        return 100.0 * (total - idleDelta) / total;
    }
}
