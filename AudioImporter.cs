using System.Runtime.InteropServices;
using NAudio.Wave;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace VoidLib2
{
    public static class AudioImporter
    {
        /// <summary>
        /// Requires NAudio.dll, NAudio.Core.dll, NAudio.Wasapi.dll, NAudio.WinMN.dll
        /// </summary>
        public static class NAudio
        {
            /// <summary>
            /// Loads an audio clip from a file.
            /// </summary>
            /// <param name="filePath">The path to the audio file.</param>
            /// <returns>The loaded <see cref="AudioClip"/>.</returns>
            /// <exception cref="FileNotFoundException">
            /// Thrown if <paramref name="filePath"/> does not exist.
            /// </exception>
            public static AudioClip? Load(string filePath)
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException(filePath);
                using AudioFileReader reader = new(filePath);
                int channels = reader.WaveFormat.Channels;
                int sampleRate = reader.WaveFormat.SampleRate;

                float[] samples = ReadAllSamples(reader);

                AudioClip clip = AudioClip.Create(
                    Path.GetFileNameWithoutExtension(filePath),
                    samples.Length / channels,
                    channels,
                    sampleRate,
                    false
                );
                clip.SetData(samples, 0);
                return clip;
            }

            /// <summary>
            /// Loads an audio clip from a stream.
            /// </summary>
            /// <param name="stream">
            /// The stream containing the audio data.
            /// </param>
            /// <param name="format">The format of the audio data contained in the stream.</param>
            /// <param name="name">The name to assign to the created <see cref="AudioClip"/>.</param>
            /// <returns>The loaded <see cref="AudioClip"/>.</returns>
            public static AudioClip? Load(Stream stream, AudioFileFormat format, string name = "AudioClip")
            {
                WaveStream reader = format switch
                {
                    AudioFileFormat.Wav => new WaveFileReader(stream),
                    AudioFileFormat.Mp3 => new Mp3FileReader(stream),
                    AudioFileFormat.Aiff => new AiffFileReader(stream),
                    _ => throw new NotSupportedException($"Unsupported format: {format}")
                };

                using (reader)
                {
                    int channels = reader.WaveFormat.Channels;
                    int sampleRate = reader.WaveFormat.SampleRate;

                    float[] samples = ReadAllSamples(reader.ToSampleProvider());

                    AudioClip clip = AudioClip.Create(
                        name,
                        samples.Length / channels,
                        channels,
                        sampleRate,
                        false
                    );

                    clip.SetData(samples, 0);
                    return clip;
                }
            }

            public enum AudioFileFormat
            {
                Wav,
                Mp3,
                Aiff
            }

            private static float[] ReadAllSamples(AudioFileReader reader)
            {
                List<float> sampleList = new((int)(reader.Length / 4));

                float[] buffer = new float[4096];
                int read;

                while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < read; i++)
                        sampleList.Add(buffer[i]);
                }

                return sampleList.ToArray();
            }

            private static float[] ReadAllSamples(ISampleProvider provider)
            {
                List<float> samples = new();
                float[] buffer = new float[4096];

                int read;
                while ((read = provider.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < read; i++)
                        samples.Add(buffer[i]);
                }

                return samples.ToArray();
            }

            [Obsolete("Use the other Load overload and catch the exception yourself.")]
            public static AudioClip? Load(string filePath, out int HResult)
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException(filePath);

                try
                {
                    using AudioFileReader reader = new(filePath);
                    int channels = reader.WaveFormat.Channels;
                    int sampleRate = reader.WaveFormat.SampleRate;

                    float[] samples = ReadAllSamples(reader);

                    AudioClip clip = AudioClip.Create(
                        Path.GetFileNameWithoutExtension(filePath),
                        samples.Length / channels,
                        channels,
                        sampleRate,
                        false
                    );
                    clip.SetData(samples, 0);
                    HResult = 0;
                    return clip;
                }
                catch (Exception ex)
                {
                    HResult = ex.HResult;
                    return null;
                }
            }
        }
        /// <summary>
        /// Requires bass.dll
        /// </summary>
        public static class Bass
        {
            static Bass()
            {
                // device: -1 = default device
                // freq: 44100 = sample rate in Hz
                // flags: 0 = no special flags
                // win: IntPtr.Zero = console/no window handle
                // clsid: IntPtr.Zero = use default device class
                bool inited = NativeBass.BASS_Init(-1, 44100, 0, IntPtr.Zero, IntPtr.Zero);
                if (!inited)
                    throw new BassException(NativeBass.BASS_ErrorGetCode());
            }

            /// <summary>
            /// Tries to load an audio clip from the given path.
            /// </summary>
            /// <param name="filePath">File path to load from.</param>
            /// <param name="clip">The clip that was loaded, if sucessful; otherwise, null.
            /// It is never null when sucessful.</param>
            /// <returns>The bass import code.</returns>
            /// <exception cref="FileNotFoundException"></exception>
            public static int TryLoadAudio(string filePath, out AudioClip? clip)
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Could not find file '{filePath}'.", filePath);

                clip = null;

                // Flags: BASS_SAMPLE_FLOAT (256) | BASS_STREAM_DECODE (2097152) | BASS_UNICODE (0x80000000)
                uint flags = 256 | 2097152 | 0x80000000;

                int handle = NativeBass.BASS_StreamCreateFile(false, filePath, 0, 0, flags);
                if (handle == 0)
                    return NativeBass.BASS_ErrorGetCode();

                if (!NativeBass.BASS_ChannelGetInfo(handle, out NativeBass.BASS_CHANNELINFO info))
                {
                    NativeBass.BASS_StreamFree(handle);
                    return NativeBass.BASS_ErrorGetCode();
                }
                long lengthBytes = NativeBass.BASS_ChannelGetLength(handle, 0 /* BASS_POS_BYTE */);
                int totalSamples = (int)(lengthBytes / 4);
                float[] sampleBuffer = new float[totalSamples];
                if (NativeBass.BASS_ChannelGetData(handle, sampleBuffer, (int)lengthBytes) < 0)
                {
                    NativeBass.BASS_StreamFree(handle);
                    return NativeBass.BASS_ErrorGetCode();
                }
                AudioClip loadedClip = AudioClip.Create(
                    Path.GetFileName(filePath),
                    totalSamples / info.chans,
                    info.chans,
                    info.freq,
                    false
                );
                loadedClip.SetData(sampleBuffer, 0);
                NativeBass.BASS_StreamFree(handle);
                clip = loadedClip;
                return 0;
            }

            /// <summary>
            /// Tries to load an audio clip from the given path.
            /// </summary>
            /// <param name="filePath">File path to load from.</param>
            /// <param name="clip">The clip that was loaded, if sucessful; otherwise, null.
            /// It is never null when sucessful.</param>
            /// <param name="code">The BASS import error code. This is always 0 on a sucessful import.</param>
            /// <returns><see langword="true"/> if the clip was sucessfully loaded; otherwise, <see langword="false"/>.</returns>
            /// <exception cref="FileNotFoundException"></exception>
            public static bool TryLoadAudio(string filePath, [NotNullWhen(true)] out AudioClip? clip, out int code)
            {
                code = TryLoadAudio(filePath, out clip);
                return code == 0;
            }

            /// <summary>
            /// Loads an audio clip from the given path. Throws on faliure.
            /// </summary>
            /// <param name="filePath">File path to load from.</param>
            /// <returns>The loaded <see cref="AudioClip"/>.</returns>
            /// <exception cref="FileNotFoundException"></exception>
            /// <exception cref="BassException"></exception>
            public static AudioClip LoadAudio(string filePath)
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Could not find file '{filePath}'.", filePath);

                uint flags = 256 | 2097152 | 0x80000000;
                int handle = NativeBass.BASS_StreamCreateFile(false, filePath, 0, 0, flags);
                if (handle == 0)
                    throw new BassException(NativeBass.BASS_ErrorGetCode());

                if (!NativeBass.BASS_ChannelGetInfo(handle, out NativeBass.BASS_CHANNELINFO info))
                {
                    NativeBass.BASS_StreamFree(handle);
                    throw new BassException(NativeBass.BASS_ErrorGetCode());
                }

                long lengthBytes = NativeBass.BASS_ChannelGetLength(handle, 0);
                int totalSamples = (int)(lengthBytes / 4);
                float[] sampleBuffer = new float[totalSamples];

                if (NativeBass.BASS_ChannelGetData(handle, sampleBuffer, (int)lengthBytes) < 0)
                {
                    NativeBass.BASS_StreamFree(handle);
                    throw new BassException(NativeBass.BASS_ErrorGetCode());
                }

                AudioClip clip = AudioClip.Create(
                    Path.GetFileName(filePath),
                    totalSamples / info.chans,
                    info.chans,
                    info.freq,
                    false
                );
                clip.SetData(sampleBuffer, 0);
                NativeBass.BASS_StreamFree(handle);
                return clip;
            }

            /// <summary>
            /// Tries to load an audio clip from the given stream.
            /// </summary>
            /// <param name="stream">Stream to load from.</param>
            /// <param name="name">Name to assign to the clip.</param>
            /// <param name="clip">The clip that was loaded, if successful; otherwise, <see langword="null"/>.
            /// It is never null when successful.</param>
            /// <returns>The BASS error code.</returns>
            public static int TryLoadAudio(Stream stream, string name, out AudioClip? clip)
            {
                clip = null;
                uint flags = 256 | 2097152;
                NativeBass.BASS_FILEPROCS procs = CreateFileProcs(stream);
                GCHandle pin = GCHandle.Alloc(procs);
                try
                {
                    int handle = NativeBass.BASS_StreamCreateFileUser(2, flags, ref procs, IntPtr.Zero);
                    if (handle == 0)
                        return NativeBass.BASS_ErrorGetCode();

                    if (!NativeBass.BASS_ChannelGetInfo(handle, out NativeBass.BASS_CHANNELINFO info))
                    {
                        NativeBass.BASS_StreamFree(handle);
                        return NativeBass.BASS_ErrorGetCode();
                    }

                    long lengthBytes = NativeBass.BASS_ChannelGetLength(handle, 0);
                    int totalSamples = (int)(lengthBytes / 4);
                    float[] sampleBuffer = new float[totalSamples];

                    if (NativeBass.BASS_ChannelGetData(handle, sampleBuffer, (int)lengthBytes) < 0)
                    {
                        NativeBass.BASS_StreamFree(handle);
                        return NativeBass.BASS_ErrorGetCode();
                    }

                    AudioClip loadedClip = AudioClip.Create(name, totalSamples / info.chans, info.chans, info.freq, false);
                    loadedClip.SetData(sampleBuffer, 0);
                    NativeBass.BASS_StreamFree(handle);
                    clip = loadedClip;
                    return 0;
                }
                finally
                {
                    pin.Free();
                }
            }

            /// <summary>
            /// Tries to load an audio clip from the given stream.
            /// </summary>
            /// <param name="stream">Stream to load from.</param>
            /// <param name="name">Name to assign to the clip.</param>
            /// <param name="clip">The clip that was loaded, if successful; otherwise, <see langword="null"/>.
            /// It is never null when successful.</param>
            /// <param name="code">The BASS error code. This is always 0 on a successful import.</param>
            /// <returns><see langword="true"/> if the clip was successfully loaded; otherwise, <see langword="false"/>.</returns>
            public static bool TryLoadAudio(Stream stream, string name, [NotNullWhen(true)] out AudioClip? clip, out int code)
            {
                code = TryLoadAudio(stream, name, out clip);
                return code == 0;
            }

            /// <summary>
            /// Loads an audio clip from the given stream. Throws on failure.
            /// </summary>
            /// <param name="stream">Stream to load from.</param>
            /// <param name="name">Name to assign to the clip.</param>
            /// <returns>The loaded <see cref="AudioClip"/>.</returns>
            /// <exception cref="BassException"></exception>
            public static AudioClip LoadAudio(Stream stream, string name)
            {
                uint flags = 256 | 2097152;
                NativeBass.BASS_FILEPROCS procs = CreateFileProcs(stream);
                GCHandle pin = GCHandle.Alloc(procs);
                try
                {
                    int handle = NativeBass.BASS_StreamCreateFileUser(2, flags, ref procs, IntPtr.Zero);
                    if (handle == 0)
                        throw new BassException(NativeBass.BASS_ErrorGetCode());

                    if (!NativeBass.BASS_ChannelGetInfo(handle, out NativeBass.BASS_CHANNELINFO info))
                    {
                        NativeBass.BASS_StreamFree(handle);
                        throw new BassException(NativeBass.BASS_ErrorGetCode());
                    }

                    long lengthBytes = NativeBass.BASS_ChannelGetLength(handle, 0);
                    int totalSamples = (int)(lengthBytes / 4);
                    float[] sampleBuffer = new float[totalSamples];

                    if (NativeBass.BASS_ChannelGetData(handle, sampleBuffer, (int)lengthBytes) < 0)
                    {
                        NativeBass.BASS_StreamFree(handle);
                        throw new BassException(NativeBass.BASS_ErrorGetCode());
                    }

                    AudioClip clip = AudioClip.Create(name, totalSamples / info.chans, info.chans, info.freq, false);
                    clip.SetData(sampleBuffer, 0);
                    NativeBass.BASS_StreamFree(handle);
                    return clip;
                }
                finally
                {
                    pin.Free();
                }
            }

            private static NativeBass.BASS_FILEPROCS CreateFileProcs(Stream stream) => new NativeBass.BASS_FILEPROCS
            {
                close = _ => { },
                length = _ => stream.CanSeek ? stream.Length : 0,
                read = (buffer, length, _) =>
                {
                    byte[] tmp = new byte[length];
                    int read = stream.Read(tmp, 0, length);
                    Marshal.Copy(tmp, 0, buffer, read);
                    return read;
                },
                seek = (offset, _) =>
                {
                    if (!stream.CanSeek) return false;
                    stream.Seek(offset, SeekOrigin.Begin);
                    return true;
                }
            };

            [Obsolete("Use TryLoadAudio or the throwing LoadAudio overload.")]
            public static AudioClip? LoadAudio(string filePath, out int code)
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Could not find file '{filePath}'.", filePath);
                }
                // Flags: BASS_SAMPLE_FLOAT (256) | BASS_STREAM_DECODE (2097152) | BASS_UNICODE (0x80000000)
                uint flags = 256 | 2097152 | 0x80000000;

                int handle = NativeBass.BASS_StreamCreateFile(false, filePath, 0, 0, flags);
                if (handle == 0)
                {
                    code = NativeBass.BASS_ErrorGetCode();
                    return null;
                }
                NativeBass.BASS_ChannelGetInfo(handle, out NativeBass.BASS_CHANNELINFO info);
                long lengthBytes = NativeBass.BASS_ChannelGetLength(handle, 0 /* BASS_POS_BYTE */);
                int totalSamples = (int)(lengthBytes / 4);
                float[] sampleBuffer = new float[totalSamples];
                NativeBass.BASS_ChannelGetData(handle, sampleBuffer, (int)lengthBytes);
                AudioClip clip = AudioClip.Create(
                    Path.GetFileName(filePath),
                    totalSamples / info.chans,
                    info.chans,
                    info.freq,
                    false
                );
                clip.SetData(sampleBuffer, 0);
                NativeBass.BASS_StreamFree(handle);
                code = 0;
                return clip;
            }
        }
    }
}
