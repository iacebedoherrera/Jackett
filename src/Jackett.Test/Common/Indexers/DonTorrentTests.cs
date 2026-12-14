using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Jackett.Common.Indexers.Definitions;
using Jackett.Common.Models;
using Jackett.Test.TestHelpers;
using NLog;
using NUnit.Framework;

namespace Jackett.Test.Common.Indexers
{
    [TestFixture]
    public class DonTorrentTests
    {
        [TestCase("DonTorrent/search-current.html")]
        [TestCase("DonTorrent/search-legacy.html")]
        public async Task SearchParsesCurrentAndLegacyMarkupAsync(string searchFixture)
        {
            var webClient = new TestWebClient();
            webClient.RegisterRequestCallback("https://dontorrent.channel/buscar", searchFixture);
            webClient.RegisterRequestCallback(
                "https://dontorrent.channel/pelicula/123/Tenzing",
                "DonTorrent/movie-details.html");

            var indexer = new DonTorrent(null, webClient, LogManager.GetCurrentClassLogger(), null, new TestCacheService());
            indexer.SiteLink.Should().Be("https://dontorrent.channel/");
            indexer.AlternativeSiteLinks.Should().Contain("https://dontorrent.channel/");

            var result = await indexer.ResultsForQuery(new TorznabQuery
            {
                QueryType = "search",
                SearchTerm = "Tenzing"
            }, false);

            var releases = result.Releases.ToList();
            releases.Should().ContainSingle();
            releases[0].Title.Should().Contain("Tenzing");
            releases[0].Title.Should().Contain("DVDRip");
            releases[0].Details.Should().Be("https://dontorrent.channel/pelicula/123/Tenzing");
            releases[0].Link.Should().Be("https://dontorrent.channel/api_validate_pow.php?tabla=peliculas&id=123");
        }
    }
}
