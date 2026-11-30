using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ochoko.Core;

/// <summary>
/// 1 回の合成の段階ごとの所要時間を集め、1 行のログにする。
/// 文面はログに残さず、文字数だけを残す。
/// </summary>
public sealed class SynthesisTiming
{
    private readonly Func<TimeSpan> _elapsed;
    private readonly TimeSpan _waited;
    private readonly int _chars;
    private readonly List<KeyValuePair<string, long>> _laps = new List<KeyValuePair<string, long>>();
    private TimeSpan _last;

    public SynthesisTiming(TimeSpan waited, int chars, Func<TimeSpan>? elapsed = null)
    {
        _waited = waited;
        _chars = chars;
        if (elapsed == null)
        {
            var sw = Stopwatch.StartNew();
            elapsed = () => sw.Elapsed;
        }

        _elapsed = elapsed;
        _last = _elapsed();
    }

    /// <summary>作業用プリセットへの書き込み。add・set・none のいずれか。</summary>
    public string PresetWrite { get; set; } = "none";

    public byte[]? Wav { get; set; }

    /// <summary>前の区切りからの時間を name の段階として記録する。</summary>
    public void Lap(string name)
    {
        var now = _elapsed();
        _laps.Add(new KeyValuePair<string, long>(name, (long)(now - _last).TotalMilliseconds));
        _last = now;
    }

    public override string ToString()
    {
        var sb = new StringBuilder("synthesize chars=").Append(_chars)
            .Append(" preset_write=").Append(PresetWrite)
            .Append(" waited_ms=").Append((long)_waited.TotalMilliseconds);
        long total = 0;
        foreach (var lap in _laps)
        {
            sb.Append(' ').Append(lap.Key).Append("_ms=").Append(lap.Value);
            total += lap.Value;
        }

        sb.Append(" total_ms=").Append(total);
        if (Wav != null)
        {
            sb.Append(" audio_ms=").Append(WavInfo.TryGetDurationMs(Wav)?.ToString() ?? "?")
                .Append(" bytes=").Append(Wav.Length);
        }

        return sb.ToString();
    }
}
