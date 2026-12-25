public sealed class AndroidFfmpegNativeTests
{
    [Fact]
    public void AbiFourEnablesMedia()
    {
        Assert.True(AndroidFfmpegNative.TryGetAvailability(() => 4, out var reason));
        Assert.Null(reason);
    }

    [Theory]
    [InlineData(3u)]
    [InlineData(5u)]
    public void AbiMismatchDisablesMedia(uint abi)
    {
        Assert.False(AndroidFfmpegNative.TryGetAvailability(() => abi, out var reason));
        Assert.Contains($"ABI {abi}; expected 4", reason);
    }

    [Fact]
    public void AFailedLibraryLoadDisablesMediaWithADiagnostic()
    {
        Assert.False(AndroidFfmpegNative.TryGetAvailability(
            () => throw new DllNotFoundException("missing test library"), out var reason));
        Assert.Contains("libome_movie_ffmpeg.so", reason);
        Assert.Contains("missing test library", reason);
        Assert.Null(AndroidFfmpegNative.TryDecodeSound([], available: false, out var audioError));
        Assert.Contains("ABI 4 is unavailable", audioError);
    }

    [Fact]
    public void AMissingAbiEntryPointDisablesMedia()
    {
        Assert.False(AndroidFfmpegNative.TryGetAvailability(
            () => throw new EntryPointNotFoundException("ome_movie_abi_version"), out var reason));
        Assert.Contains("ome_movie_abi_version", reason);
    }
}
