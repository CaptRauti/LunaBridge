using System.Runtime.InteropServices;

namespace LunaBridge.Core.Ndi;

/// <summary>
/// Minimal P/Invoke surface of the NDI runtime (<c>Processing.NDI.Lib.x64.dll</c>).
///
/// Only the handful of entry points a video sender needs are bound. The NDI SDK is
/// licensed by Vizrt/NewTek and must not be redistributed with this project, so the
/// library is loaded at runtime (see <see cref="NdiRuntime"/>) and never referenced
/// at build time.
///
/// Layouts below are the x64 C ABI of the NDI SDK. Two traps, both silent:
///   * C++ <c>bool</c> is one byte, the CLR default for <c>bool</c> is a four byte
///     Win32 BOOL - hence <c>byte</c> in the structs and <c>byte</c> as the return
///     of <see cref="InitializeFn"/>.
///   * every delegate must be kept alive while the library is loaded; the GC would
///     otherwise collect the marshalling stub and the next call would jump into
///     freed memory.
/// </summary>
internal static class NdiNative
{
    /// <summary>File name of the runtime, identical for NDI 5 and NDI 6.</summary>
    public const string LibraryName = "Processing.NDI.Lib.x64.dll";

    /// <summary>
    /// <c>NDI_LIB_FOURCC('N','V','1','2')</c> = <c>0x3231564E</c>. NV12 is what the
    /// frame ring holds, so no colour conversion is needed on the way out.
    /// </summary>
    public const int FourCcNv12 = 'N' | ('V' << 8) | ('1' << 16) | ('2' << 24);

    /// <summary>Progressive frames (the camera sends progressive).</summary>
    public const int FrameFormatProgressive = 1;

    /// <summary><c>NDIlib_send_timecode_synthesize</c>: let NDI derive the timecode.</summary>
    public const long TimecodeSynthesize = long.MaxValue;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte InitializeFn();

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DestroyFn();

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr SendCreateFn(ref NDIlib_send_create_t createSettings);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void SendDestroyFn(IntPtr instance);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void SendVideoV2Fn(IntPtr instance, ref NDIlib_video_frame_v2_t frame);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SendNoConnectionsFn(IntPtr instance, uint timeoutMs);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr SendGetSourceNameFn(IntPtr instance);

    /// <summary>
    /// <c>NDIlib_send_get_tally</c>: asks the runtime who is taking this picture right now. The
    /// answer is what OBS (DistroAV), vMix or a TriCaster set when they put the source on program
    /// or preview - it is a property of the NDI connection, so only the sender can read it.
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte SendGetTallyFn(IntPtr instance, ref NDIlib_tally_t tally, uint timeoutMs);

    /// <summary>
    /// <c>NDIlib_tally_t</c> - two C++ bools, i.e. one byte each. A <c>bool</c> field here would be
    /// marshalled as a four-byte Win32 BOOL and the second flag would be read from the wrong offset.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct NDIlib_tally_t
    {
        [MarshalAs(UnmanagedType.I1)] public bool on_program;
        [MarshalAs(UnmanagedType.I1)] public bool on_preview;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr FindCreateV2Fn(ref NDIlib_find_create_t createSettings);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void FindDestroyFn(IntPtr instance);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte FindWaitForSourcesFn(IntPtr instance, uint timeoutMs);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr FindGetCurrentSourcesFn(IntPtr instance, out uint count);

    /// <summary><c>NDIlib_send_create_t</c> - x64 size 24 (two pointers, two one-byte bools, padding).</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NDIlib_send_create_t
    {
        /// <summary>UTF-8, NUL terminated, at most 253 characters.</summary>
        public IntPtr p_ndi_name;

        /// <summary>NULL = default groups.</summary>
        public IntPtr p_groups;

        /// <summary>Let NDI pace the sender to the frame rate. Off: the ring already paces us.</summary>
        public byte clock_video;

        /// <summary>Off: this sender carries video only.</summary>
        public byte clock_audio;
    }

    /// <summary>
    /// <c>NDIlib_video_frame_v2_t</c> - x64 size 72. Field order and the implicit
    /// padding after <c>frame_format_type</c> (4 bytes, so <c>timecode</c> is 8-aligned)
    /// and after <c>line_stride_in_bytes</c> are load-bearing.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NDIlib_video_frame_v2_t
    {
        public int xres;
        public int yres;
        public int FourCC;
        public int frame_rate_N;
        public int frame_rate_D;
        public float picture_aspect_ratio;
        public int frame_format_type;
        public long timecode;
        public IntPtr p_data;
        public int line_stride_in_bytes;
        public IntPtr p_metadata;
        public long timestamp;
    }

    /// <summary>
    /// <c>NDIlib_find_create_t</c> - x64 size 24: one one-byte bool, seven bytes padding,
    /// then two pointers. <c>show_local_sources</c> must be on, otherwise a sender on this
    /// very machine is invisible to our own finder (and to OBS on the same PC).
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NDIlib_find_create_t
    {
        public byte show_local_sources;
        public IntPtr p_groups;
        public IntPtr p_extra_ips;
    }

    /// <summary><c>NDIlib_source_t</c> - returned by <c>NDIlib_send_get_source_name</c>.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NDIlib_source_t
    {
        public IntPtr p_ndi_name;
        public IntPtr p_url_address;
    }
}
