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
            2 => "File could not be opened",
            3 => "No free or valid audio driver",
            4 => "Sample buffer was lost",
            5 => "Invalid handle",
            6 => "Unsupported sample format",
            7 => "Invalid position",
            8 => "BASS has not been initialized",
            9 => "BASS has not been started",
            10 => "SSL/HTTPS support is unavailable",
            11 => "Device needs to be reinitialized",
            13 => "Invalid track",
            14 => "Operation is already in progress or state is already set",
            17 => "Not an audio file",
            18 => "No free channel available",
            19 => "Illegal type specified",
            20 => "Illegal parameter specified",
            21 => "3D functionality is unavailable",
            22 => "EAX functionality is unavailable",
            23 => "Invalid device",
            24 => "Channel is not playing",
            25 => "Invalid sample rate",
            27 => "Channel is not a file stream",
            29 => "No hardware voices available",
            31 => "MOD music has no sequence data",
            32 => "No internet connection",
            33 => "File could not be created",
            34 => "Effects are unavailable",
            37 => "Requested data is unavailable",
            38 => "Channel is a decoding channel",
            39 => "Required DirectX version is unavailable",
            40 => "Connection timed out",
            41 => "Unsupported file format",
            42 => "Requested speaker is unavailable",
            43 => "Incorrect BASS version",
            44 => "Required codec is unavailable",
            45 => "Channel has ended",
            46 => "Device is busy",
            47 => "Stream is unstreamable",
            48 => "Unsupported protocol",
            49 => "Access denied",
            50 => "Resource is being freed",
            51 => "Operation was cancelled",
            _ => $"Unknown error ({errorCode})"
        };

        public static string GetErrorName(int errorCode) => errorCode switch
        {
            -1 => "BASS_ERROR_UNKNOWN",
            0 => "BASS_OK",
            1 => "BASS_ERROR_MEM",
            2 => "BASS_ERROR_FILEOPEN",
            3 => "BASS_ERROR_DRIVER",
            4 => "BASS_ERROR_BUFLOST",
            5 => "BASS_ERROR_HANDLE",
            6 => "BASS_ERROR_FORMAT",
            7 => "BASS_ERROR_POSITION",
            8 => "BASS_ERROR_INIT",
            9 => "BASS_ERROR_START",
            10 => "BASS_ERROR_SSL",
            11 => "BASS_ERROR_REINIT",
            13 => "BASS_ERROR_TRACK",
            14 => "BASS_ERROR_ALREADY",
            17 => "BASS_ERROR_NOTAUDIO",
            18 => "BASS_ERROR_NOCHAN",
            19 => "BASS_ERROR_ILLTYPE",
            20 => "BASS_ERROR_ILLPARAM",
            21 => "BASS_ERROR_NO3D",
            22 => "BASS_ERROR_NOEAX",
            23 => "BASS_ERROR_DEVICE",
            24 => "BASS_ERROR_NOPLAY",
            25 => "BASS_ERROR_FREQ",
            27 => "BASS_ERROR_NOTFILE",
            29 => "BASS_ERROR_NOHW",
            31 => "BASS_ERROR_EMPTY",
            32 => "BASS_ERROR_NONET",
            33 => "BASS_ERROR_CREATE",
            34 => "BASS_ERROR_NOFX",
            37 => "BASS_ERROR_NOTAVAIL",
            38 => "BASS_ERROR_DECODE",
            39 => "BASS_ERROR_DX",
            40 => "BASS_ERROR_TIMEOUT",
            41 => "BASS_ERROR_FILEFORM",
            42 => "BASS_ERROR_SPEAKER",
            43 => "BASS_ERROR_VERSION",
            44 => "BASS_ERROR_CODEC",
            45 => "BASS_ERROR_ENDED",
            46 => "BASS_ERROR_BUSY",
            47 => "BASS_ERROR_UNSTREAMABLE",
            48 => "BASS_ERROR_PROTOCOL",
            49 => "BASS_ERROR_DENIED",
            50 => "BASS_ERROR_FREEING",
            51 => "BASS_ERROR_CANCEL",
            _ => "BASS_ERROR_UNKNOWN"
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
