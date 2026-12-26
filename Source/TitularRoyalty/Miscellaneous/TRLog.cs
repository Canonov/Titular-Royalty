using System.Runtime.CompilerServices;

namespace TitularRoyalty;

internal static class TRLog
{
    private const string ErrorPrefix = "<color=#7F66FFFF>[Titular Royalty] </color>";
    private const string WarningPrefix = "<color=#B266FFFF>[Titular Royalty] </color>";
    private const string MessagePrefix = "<color=#66ff7fFF>[Titular Royalty] </color>";
    private const string VerbosePrefix = "<color=#66ccffFF>[Titular Royalty Verbose] </color>";
    private const int VerboseLogMax = 4000;
    private static int verboseCount;

    public static bool VerboseEnabled => Prefs.LogVerbose;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Error(object msg) => Log.Error(ErrorPrefix + msg);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Warning(object msg) => Log.Warning(WarningPrefix + msg);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Message(object msg) => Log.Message(MessagePrefix + msg);

    public static void Verbose(object msg)
    {
        if (!VerboseEnabled || verboseCount >= VerboseLogMax) return;
        verboseCount++;
        Log.Message(VerbosePrefix + msg);
    }

    public static void Verbose(ref VerboseInterpolatedStringHandler handler)
    {
        if (handler.Enabled) Verbose(handler.GetResult());
    }

    /// <summary>Skip evaluating interpolated arguments when verbose output is disabled or capped.</summary>
    [InterpolatedStringHandler]
    public ref struct VerboseInterpolatedStringHandler
    {
        private DefaultInterpolatedStringHandler builder;
        internal readonly bool Enabled;

        public VerboseInterpolatedStringHandler(int literalLength, int formattedCount, out bool shouldAppend)
        {
            Enabled = shouldAppend = VerboseEnabled && verboseCount < VerboseLogMax;
            builder = Enabled ? new DefaultInterpolatedStringHandler(literalLength, formattedCount) : default;
        }

        public void AppendLiteral(string value) => builder.AppendLiteral(value);
        public void AppendFormatted<T>(T value) => builder.AppendFormatted(value);
        public void AppendFormatted<T>(T value, string format) => builder.AppendFormatted(value, format);
        internal string GetResult() => builder.ToStringAndClear();
    }
}
