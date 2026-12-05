// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 zac15987
//
// ime-watch: prints the active input method whenever it changes, for Zebar.
//
// Output: one ASCII line per change (and a heartbeat every 5 s):
//   <id>\t<description>\t<mode>
// where <id> is a TSF profile GUID for text services (e.g. Bopomofo, ChangJie)
// or "hkl:XXXXXXXX" for a plain keyboard layout (e.g. hkl:04090409 = en-US),
// and <mode> is the IME's own Chinese/English toggle (Shift in Bopomofo):
// "native", "alpha", or empty when unknown / not applicable.
// The widget maps <id> and <mode> to short labels.
//
// <mode> comes from the foreground window's default IME window:
// SendMessage(ImmGetDefaultIMEWnd(focus), WM_IME_CONTROL, IMC_GETCONVERSIONMODE)
// and checks IME_CMODE_NATIVE. This works cross-process.
//
// TSF's active profile is per-thread: a long-lived thread without a message
// loop never sees the user switching IMEs. So each poll:
//   1. reads the foreground window's keyboard layout (HKL) cross-process to
//      tell the language (e.g. EN vs zh-TW);
//   2. for languages with text services, reads the TSF profile on a fresh
//      short-lived STA thread, which picks up the current input method.
//
// Exits when its parent process (Zebar) exits, or when stdout is closed.
//
// Build (no extra runtime needed, uses .NET Framework's csc):
//   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /optimize /target:winexe /out:ime-watch.exe ime-watch.cs
// /target:winexe avoids a console window flashing when Zebar starts it.
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

[StructLayout(LayoutKind.Sequential)]
struct TF_INPUTPROCESSORPROFILE
{
    public uint dwProfileType;
    public ushort langid;
    public Guid clsid;
    public Guid guidProfile;
    public Guid catid;
    public IntPtr hklSubstitute;
    public uint dwCaps;
    public IntPtr hkl;
    public uint dwFlags;
}

[ComImport, Guid("71C6E74C-0F28-11D8-A82A-00065B84435C"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITfInputProcessorProfileMgr
{
    void ActivateProfile();
    void DeactivateProfile();
    void GetProfile();
    void EnumProfiles();
    void ReleaseInputProcessor();
    void RegisterProfile();
    void UnregisterProfile();
    [PreserveSig] int GetActiveProfile(ref Guid catid, out TF_INPUTPROCESSORPROFILE pProfile);
}

[ComImport, Guid("1F02B6C5-7842-4EE6-8A0B-9A24183A95CA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITfInputProcessorProfiles
{
    void Register();
    void Unregister();
    void AddLanguageProfile();
    void RemoveLanguageProfile();
    void EnumInputProcessorInfo();
    void GetDefaultLanguageProfile();
    void SetDefaultLanguageProfile();
    void ActivateLanguageProfile();
    void GetActiveLanguageProfile();
    [PreserveSig] int GetLanguageProfileDescription(ref Guid rclsid, ushort langid, ref Guid guidProfile, [MarshalAs(UnmanagedType.BStr)] out string pbstrProfile);
}

static class Program
{
    const uint TF_PROFILETYPE_INPUTPROCESSOR = 1;
    static readonly Guid CLSID_TF_InputProcessorProfiles = new Guid("33C53A50-F456-4884-B049-85FD643ECFED");
    static Guid GUID_TFCAT_TIP_KEYBOARD = new Guid("34745C63-B2F0-4784-8B67-5E12C8701A31");

    [STAThread]
    static int Main()
    {
        var stdout = new StreamWriter(Console.OpenStandardOutput());
        stdout.AutoFlush = true;

        // Exit together with the parent (Zebar). A broken stdout pipe is not a
        // reliable signal: the pipe's read end can be inherited by Zebar's
        // WebView2 children, so writes keep succeeding after Zebar is killed.
        IntPtr parent = OpenParent();

        string last = null;
        DateTime lastWrite = DateTime.MinValue;

        while (true)
        {
            if (parent != IntPtr.Zero && WaitForSingleObject(parent, 0) == 0) return 0;

            string line = Read();
            bool heartbeat = (DateTime.UtcNow - lastWrite).TotalSeconds >= 5;

            if (line != last || heartbeat)
            {
                try { stdout.WriteLine(line); }
                catch (IOException) { return 0; } // reader is gone
                last = line;
                lastWrite = DateTime.UtcNow;
            }
            Thread.Sleep(200);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROCESS_BASIC_INFORMATION
    {
        public IntPtr ExitStatus, PebBaseAddress, AffinityMask, BasePriority, UniqueProcessId, InheritedFromUniqueProcessId;
    }
    [DllImport("ntdll.dll")] static extern int NtQueryInformationProcess(IntPtr h, int cls, ref PROCESS_BASIC_INFORMATION pbi, int len, out int ret);
    [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
    [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);

    static IntPtr OpenParent()
    {
        var pbi = new PROCESS_BASIC_INFORMATION();
        int ret;
        if (NtQueryInformationProcess(GetCurrentProcess(), 0, ref pbi, Marshal.SizeOf(pbi), out ret) != 0) return IntPtr.Zero;
        const uint SYNCHRONIZE = 0x00100000;
        return OpenProcess(SYNCHRONIZE, false, (uint)pbi.InheritedFromUniqueProcessId.ToInt64());
    }

    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr pid);
    [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint threadId);

    [StructLayout(LayoutKind.Sequential)]
    struct GUITHREADINFO
    {
        public int cbSize, flags;
        public IntPtr hwndActive, hwndFocus, hwndCapture, hwndMenuOwner, hwndMoveSize, hwndCaret;
        public int left, top, right, bottom;
    }
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint threadId, ref GUITHREADINFO gui);
    [DllImport("imm32.dll")] static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hWnd);
    [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

    const uint WM_IME_CONTROL = 0x0283;
    const int IMC_GETCONVERSIONMODE = 0x0001;
    const int IMC_GETOPENSTATUS = 0x0005;
    const long IME_CMODE_NATIVE = 0x0001;
    const uint SMTO_ABORTIFHUNG = 0x0002;

    static string Read()
    {
        IntPtr fg = GetForegroundWindow();
        uint tid = GetWindowThreadProcessId(fg, IntPtr.Zero);
        long hkl = (long)GetKeyboardLayout(tid) & 0xFFFFFFFF;
        string hklLine = "hkl:" + hkl.ToString("X8") + "\t\t";

        // Plain layouts such as en-US: no text service to look up.
        ushort lang = (ushort)(hkl & 0xFFFF);
        if (lang == 0x0409) return hklLine;

        string tip = null;
        var t = new Thread(() => { tip = ReadTip(lang); });
        t.SetApartmentState(ApartmentState.STA);
        t.IsBackground = true;
        t.Start();
        t.Join(1000);
        if (tip == null) return hklLine;
        return tip + "\t" + ReadMode(fg, tid);
    }

    // The IME's Chinese/English toggle for the focused control of the
    // foreground thread: "native", "alpha", or "" if it can't be read.
    static string ReadMode(IntPtr fg, uint tid)
    {
        var gui = new GUITHREADINFO();
        gui.cbSize = Marshal.SizeOf(gui);
        IntPtr target = GetGUIThreadInfo(tid, ref gui) && gui.hwndFocus != IntPtr.Zero ? gui.hwndFocus : fg;

        IntPtr ime = ImmGetDefaultIMEWnd(target);
        if (ime == IntPtr.Zero) return "";

        IntPtr open, conv;
        if (SendMessageTimeout(ime, WM_IME_CONTROL, (IntPtr)IMC_GETOPENSTATUS, IntPtr.Zero, SMTO_ABORTIFHUNG, 100, out open) == IntPtr.Zero) return "";
        if (open == IntPtr.Zero) return "alpha"; // IME closed: typing goes through as English
        if (SendMessageTimeout(ime, WM_IME_CONTROL, (IntPtr)IMC_GETCONVERSIONMODE, IntPtr.Zero, SMTO_ABORTIFHUNG, 100, out conv) == IntPtr.Zero) return "";
        return ((long)conv & IME_CMODE_NATIVE) != 0 ? "native" : "alpha";
    }

    static string ReadTip(ushort lang)
    {
        object com = null;
        try
        {
            com = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_TF_InputProcessorProfiles));
            var mgr = (ITfInputProcessorProfileMgr)com;
            TF_INPUTPROCESSORPROFILE p;
            if (mgr.GetActiveProfile(ref GUID_TFCAT_TIP_KEYBOARD, out p) != 0) return null;
            if (p.dwProfileType != TF_PROFILETYPE_INPUTPROCESSOR || p.langid != lang) return null;

            string desc;
            Guid clsid = p.clsid, prof = p.guidProfile;
            if (((ITfInputProcessorProfiles)com).GetLanguageProfileDescription(ref clsid, p.langid, ref prof, out desc) != 0)
                desc = "";
            // Keep output ASCII-safe: descriptions of Microsoft IMEs are English.
            return p.guidProfile.ToString("D").ToUpperInvariant() + "\t" + desc;
        }
        catch { return null; }
        finally { if (com != null) Marshal.ReleaseComObject(com); }
    }
}
