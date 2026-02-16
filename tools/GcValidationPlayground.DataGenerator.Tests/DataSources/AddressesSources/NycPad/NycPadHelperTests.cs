using GcValidationPlayground.DataGenerator.DataSources.AddressesSources.NycPad;
using NUnit.Framework;

namespace GcValidationPlayground.DataGenerator.Tests.DataSources.AddressesSources.NycPad;

internal class NycPadHelperTests()
    : NycPadHelper(null, NycPadOptions)
{
    private static NycPadOptions NycPadOptions => new ();

    [Test]
    public async Task DownloadArchiveAsync_Test()
    {
        await DownloadArchiveAsync().ConfigureAwait(false);
        string expectedFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            NycPadOptions.Path,
            NycPadOptions.ArchiveName);
        Assert.That(File.Exists(expectedFilePath), Is.True);
    }

    [Test]
    public async Task UnzipArchiveAsync_Test()
    {
        await UnzipArchiveAsync().ConfigureAwait(false);
        string expectedFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            NycPadOptions.Path,
            MainDataSourceFile);
        Assert.That(File.Exists(expectedFilePath), Is.True);
    }

    [Test]
    public async Task ProcessPadDataAsync_Test()
    {
        string expectedFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            NycPadOptions.Path,
            NycPadOptions.OutputFileName);
        await WriteAddressesToCsvAsync(
            ParsePadDataAsync(),
            expectedFilePath).ConfigureAwait(false);
    }
}