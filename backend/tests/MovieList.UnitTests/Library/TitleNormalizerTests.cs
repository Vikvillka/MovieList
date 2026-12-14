using MovieList.Api.Modules.Library;

namespace MovieList.UnitTests.Library;

public class TitleNormalizerTests
{
    [Theory]
    [InlineData("Dune", "dune")]
    [InlineData("  dune  ", "dune")]
    [InlineData("The   Matrix", "the matrix")]
    [InlineData("\tAmélie\n", "amélie")]
    public void Normalize_LowercasesTrimsAndCollapsesWhitespace(string input, string expected)
    {
        Assert.Equal(expected, TitleNormalizer.Normalize(input));
    }
}
