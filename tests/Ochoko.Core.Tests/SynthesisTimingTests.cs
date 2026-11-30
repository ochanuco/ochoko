using System;
using Ochoko.Core;
using Xunit;

namespace Ochoko.Core.Tests;

public class SynthesisTimingTests
{
    [Fact]
    public void Formats_each_stage_and_the_total()
    {
        var now = TimeSpan.Zero;
        var t = new SynthesisTiming(TimeSpan.FromMilliseconds(120), 12, () => now);
        now += TimeSpan.FromMilliseconds(3);
        t.Lap("connect");
        now += TimeSpan.FromMilliseconds(800);
        t.Lap("save");
        t.PresetWrite = "set";
        t.Wav = WavBuilder.Build(24000, 48000);

        Assert.Equal(
            "synthesize chars=12 preset_write=set waited_ms=120 connect_ms=3 save_ms=800 total_ms=803 audio_ms=1000 bytes="
                + t.Wav.Length,
            t.ToString());
    }

    [Fact]
    public void Omits_audio_when_synthesis_failed()
    {
        var t = new SynthesisTiming(TimeSpan.Zero, 5, () => TimeSpan.Zero);
        t.Lap("connect");

        Assert.Equal("synthesize chars=5 preset_write=none waited_ms=0 connect_ms=0 total_ms=0", t.ToString());
    }
}
