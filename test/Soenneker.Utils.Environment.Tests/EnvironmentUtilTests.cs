
namespace Soenneker.Utils.Environment.Tests;

public class EnvironmentUtilTests
{
    [Test]
    public void Pipeline_flag_matches_the_environment_on_repeated_reads()
    {
        string? value = System.Environment.GetEnvironmentVariable("PipelineEnvironment");
        bool expected = bool.TryParse(value, out bool parsed) && parsed;
        if (EnvironmentUtil.IsPipeline != expected || EnvironmentUtil.IsPipeline != expected)
            throw new System.InvalidOperationException("Unexpected pipeline flag.");
    }
}