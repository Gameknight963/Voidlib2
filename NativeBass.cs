using System.Runtime.InteropServices;

namespace VoidLib2
{
    // get base.dll at https://www.un4seen.com/

    /// <summary>
    /// Requires bass.dll
    /// </summary>
    public class NativeBass
    {
        public static string GetErrorMessage(int errorCode) => errorCode switch
        {
            -1 => "Unknown error",
            0 => "No error",
            1 => "Memory error",
            2 => "Can't open the file",
            3 => "Can't find a free/valid driver",
            4 => "The sample buffer was lost",
            5 => "Invalid handle",
            6 => "Unsupported sample format",
            7 => "Invalid position",
            8 => "BASS_Init has not been successfully called",
            9 => "BASS_Start has not been successfully called",
            10 => "SSL/HTTPS support is not available",
            14 => "Already initialized/paused/whatever",
            18 => "Can't get a free channel",
            19 => "An illegal type was specified",
            20 => "An illegal parameter was specified",
            21 => "No 3D support",
            22 => "No EAX support",
            23 => "Illegal device number",
            24 => "Not playing",
            25 => "Illegal sample rate",
            27 => "The stream is not a file stream",
            29 => "No hardware voices available",
            31 => "The MOD music has no sequence data",
            32 => "No internet connection could be opened",
            33 => "Couldn't create the file",
            34 => "Effects are not available",
            37 => "Requested data is not available",
            38 => "The channel is a decoding channel",
            39 => "A sufficient DirectX version is not installed",
            40 => "Connection timed out",
            41 => "Unsupported file format",
            42 => "Unavailable speaker",
            43 => "Invalid BASS version (used by add-ons)",
            44 => "Codec is not available/supported",
            45 => "The channel/file has ended",
            46 => "The device is busy",
            _ => $"Unknown error ({errorCode})"
        };

        private const string BASS_LIB = "bass";

        [DllImport(BASS_LIB)]
        public static extern bool BASS_Init(int device, int freq, uint flags, IntPtr win, IntPtr clsid);

        [DllImport(BASS_LIB, CharSet = CharSet.Unicode)]
        public static extern int BASS_StreamCreateFile(bool mem, string file, long offset, long length, uint flags);

        [DllImport(BASS_LIB)]
        public static extern bool BASS_ChannelGetInfo(int handle, out BASS_CHANNELINFO info);

        [DllImport(BASS_LIB)]
        public static extern long BASS_ChannelGetLength(int handle, uint mode);

        [DllImport(BASS_LIB)]
        public static extern int BASS_ChannelGetData(int handle, [Out] float[] buffer, int length);

        [DllImport(BASS_LIB)]
        public static extern bool BASS_StreamFree(int handle);

        [DllImport(BASS_LIB)]
        public static extern int BASS_ErrorGetCode();

        [DllImport(BASS_LIB)]
        public static extern int BASS_StreamCreateFileUser(uint system, uint flags, ref BASS_FILEPROCS procs, IntPtr user);

        [StructLayout(LayoutKind.Sequential)]
        public struct BASS_FILEPROCS
        {
            public FileProcClose close;
            public FileProcLength length;
            public FileProcRead read;
            public FileProcSeek seek;
        }

        public delegate void FileProcClose(IntPtr user);
        public delegate long FileProcLength(IntPtr user);
        public delegate int FileProcRead(IntPtr buffer, int length, IntPtr user);
        public delegate bool FileProcSeek(long offset, IntPtr user);

        [StructLayout(LayoutKind.Sequential)]
        public struct BASS_CHANNELINFO
        {
            public int freq;
            public int chans;
            public uint flags;
            public uint ctype;
            public uint origres;
            public int plugin;
            public int sample;
            public IntPtr filename;
        }
    }
}
