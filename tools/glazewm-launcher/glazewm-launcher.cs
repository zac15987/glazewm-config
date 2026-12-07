// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 zac15987
//
// glazewm-launcher: starts GlazeWM at logon once the desktop is ready.
//
// Why this exists:
//   * Started too early at logon (before the taskbar exists), glazewm.exe
//     aborts immediately (0xc0000409 in ucrtbase.dll). A fixed delay is a
//     guess that fails on slow machines.
//   * glazewm.exe has uiAccess="true" in its manifest, so it must be started
//     through ShellExecute; CreateProcess (what Task Scheduler uses) fails
//     with ERROR_ELEVATION_REQUIRED (740).
//
// What it does:
//   1. waits until the taskbar window (Shell_TrayWnd) exists (up to 120 s);
//   2. waits a short settle time (default 2 s);
//   3. starts glazewm.exe via ShellExecute, unless it's already running;
//   4. watches it for 15 s and retries (up to 5 attempts) if it died.
// Each step is logged to %USERPROFILE%\.glzr\glazewm\launcher.log
// (overwritten every run).
//
// Usage (normally from the "GlazeWM" scheduled task, trigger: at logon):
//   glazewm-launcher.exe [settle-seconds] [path-to-glazewm.exe]
//
// Build (uses .NET Framework's csc, no extra runtime):
//   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /optimize /target:winexe /out:glazewm-launcher.exe glazewm-launcher.cs
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

static class Program
{
    const string DefaultExe = @"C:\Program Files\glzr.io\GlazeWM\glazewm.exe";
    const int TaskbarTimeoutSec = 120;
    const int WatchSec = 15;
    const int MaxAttempts = 5;
    const int RetryDelaySec = 3;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr FindWindow(string cls, string title);

    static StreamWriter log;
    static DateTime t0 = DateTime.Now;

    static void Log(string msg)
    {
        string line = string.Format("{0:HH:mm:ss.fff} (+{1,5:0.0}s) {2}", DateTime.Now, (DateTime.Now - t0).TotalSeconds, msg);
        try { if (log != null) log.WriteLine(line); } catch { }
    }

    static string procName = "glazewm";

    static bool GlazeRunning()
    {
        Process[] ps = Process.GetProcessesByName(procName);
        foreach (Process p in ps) p.Dispose();
        return ps.Length > 0;
    }

    static int Main(string[] args)
    {
        int settle = 2;
        string exe = DefaultExe;
        if (args.Length > 0) int.TryParse(args[0], out settle);
        if (args.Length > 1) exe = args[1];
        procName = Path.GetFileNameWithoutExtension(exe);

        try
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".glzr\glazewm");
            Directory.CreateDirectory(dir);
            log = new StreamWriter(Path.Combine(dir, "launcher.log"), false);
            log.AutoFlush = true;
        }
        catch { }

        try
        {
            Log("start, exe=" + exe + ", settle=" + settle + "s");
            if (!File.Exists(exe)) { Log("ERROR: glazewm.exe not found"); return 2; }

            // 1. wait for the taskbar
            DateTime deadline = DateTime.Now.AddSeconds(TaskbarTimeoutSec);
            while (FindWindow("Shell_TrayWnd", null) == IntPtr.Zero)
            {
                if (DateTime.Now > deadline) { Log("taskbar not found after " + TaskbarTimeoutSec + "s, starting anyway"); break; }
                Thread.Sleep(250);
            }
            if (FindWindow("Shell_TrayWnd", null) != IntPtr.Zero) Log("taskbar ready");

            // 2. settle
            Thread.Sleep(settle * 1000);

            // 3 + 4. launch and make sure it stays up
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                if (GlazeRunning()) { Log("glazewm already running"); return 0; }

                Log("attempt " + attempt + ": launching");
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(exe);
                    psi.UseShellExecute = true; // required for uiAccess
                    psi.WorkingDirectory = Path.GetDirectoryName(exe);
                    Process.Start(psi);
                }
                catch (Exception e) { Log("launch failed: " + e.Message); }

                bool alive = true;
                DateTime watchEnd = DateTime.Now.AddSeconds(WatchSec);
                Thread.Sleep(1000);
                while (DateTime.Now < watchEnd)
                {
                    if (!GlazeRunning()) { alive = false; break; }
                    Thread.Sleep(500);
                }
                if (alive) { Log("glazewm is running, done"); return 0; }

                if (attempt == MaxAttempts) break;
                Log("glazewm exited early, retrying in " + RetryDelaySec + "s");
                Thread.Sleep(RetryDelaySec * 1000);
            }
            Log("ERROR: gave up after " + MaxAttempts + " attempts");
            return 1;
        }
        finally
        {
            if (log != null) log.Dispose();
        }
    }
}
