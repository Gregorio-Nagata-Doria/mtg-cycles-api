using System.Net;
using System.Net.Http.Json;    
using Ciclopedia.Api.Dtos;

namespace Ciclopedia.Api.Tests.Integracao
{
    [Collection("Banco")]
    public class CiclosEndpointTests
    {
        private readonly BancoTesteFixture _fixture;

        public CiclosEndpointTests(BancoTesteFixture fixture) => _fixture = fixture;

        [Fact]
        public async Task BuscaCicloDoSeed()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync("/v1/ciclos/cycle-raro", TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        }

        [Fact]
        public async Task FiltraPorRaridade()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync("/v1/ciclos?rarity=rare", TestContext.Current.CancellationToken);
            var corpo = await resposta.Content.ReadFromJsonAsync <ListaCiclosResposta> (TestContext.Current.CancellationToken);

            Assert.NotNull(corpo);
            Assert.Equal(1, corpo.Meta.Total);
            var unico = Assert.Single(corpo.Dados);
            Assert.Equal("cycle-raro", unico.Slug);
        }

        [Theory]
        [InlineData("/v1/ciclos", new[] { "cycle-incomum", "cycle-raro", "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?year=2021", new[] { "cycle-incomum" })]
        [InlineData("/v1/ciclos?year=2020&year=2021", new[] { "cycle-incomum", "cycle-raro" })]
        [InlineData("/v1/ciclos?set=tst", new[] { "cycle-raro" })]
        [InlineData("/v1/ciclos?set=tst&set=out", new[] { "cycle-incomum", "cycle-raro" })]
        [InlineData("/v1/ciclos?structure=5-aliadas", new[] { "cycle-incomum" })]
        [InlineData("/v1/ciclos?color=u", new[] { "cycle-raro" })]
        [InlineData("/v1/ciclos?color=w", new[] { "cycle-incomum", "cycle-raro" })]
        [InlineData("/v1/ciclos?color=c", new[] { "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?color=u&color=c", new[] { "cycle-raro", "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?q=INCOMUM", new[] { "cycle-incomum" })]
        [InlineData("/v1/ciclos?q=magico", new[] { "cycle-raro" })]
        [InlineData("/v1/ciclos?q=outro", new[] { "cycle-incomum" })]
        [InlineData("/v1/ciclos?q=ciclo%20raro", new[] { "cycle-raro" })]
        [InlineData("/v1/ciclos?q=sem%20raridade", new[] { "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?q=%25", new string[] { })]
        [InlineData("/v1/ciclos?q=_", new string[] { })]
        [InlineData("/v1/ciclos?set=tst&rarity=uncommon", new string[] { })]
        [InlineData("/v1/ciclos?sort=year-asc", new[] { "cycle-raro", "cycle-incomum", "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?sort=year-desc", new[] { "cycle-incomum", "cycle-raro", "cycle-sem-raridade" })]
        [InlineData("/v1/ciclos?sort=name-desc", new[] { "cycle-sem-raridade", "cycle-raro", "cycle-incomum" })]
        public async Task ListaDevolveOsCiclosCertosNaOrdemCerta(string url, string[] esperados)
        {
            var corpo = await Listar(url);

            Assert.Equal(esperados.Length, corpo.Meta.Total);
            Assert.Equal(esperados, corpo.Dados.Select(c => c.Slug));
        }

        [Fact]
        public async Task PaginaDevolveSoOsItensDaPagina()
        {
            var corpo = await Listar("/v1/ciclos?perPage=1&page=2");

            Assert.Equal(3, corpo.Meta.Total);
            Assert.Equal(2, corpo.Meta.Pagina);
            Assert.Equal(1, corpo.Meta.PorPagina);
            var unico = Assert.Single(corpo.Dados);
            Assert.Equal("cycle-raro", unico.Slug);
        }

        [Fact]
        public async Task ListaTrazMiniaturasDasCartasEmOrdem()
        {
            var corpo = await Listar("/v1/ciclos?rarity=rare");

            var unico = Assert.Single(corpo.Dados);
            Assert.Equal(new[]
            {
                "https://cards.scryfall.io/small/front/a/1/a1000000-0000-0000-0000-000000000000.jpg",
                "https://cards.scryfall.io/small/front/b/2/b2000000-0000-0000-0000-000000000000.jpg",
                "https://cards.scryfall.io/small/front/c/3/c3000000-0000-0000-0000-000000000000.jpg",
            }, unico.Thumbs);
        }

        [Theory]
        [InlineData("/v1/ciclos?rarity=lendaria")]
        [InlineData("/v1/ciclos?perPage=0")]
        [InlineData("/v1/ciclos?color=x")]
        [InlineData("/v1/ciclos?sort=aleatorio")]
        public async Task ParametroInvalidoDevolve400(string url)
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync(url, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        }

        [Fact]
        public async Task DetalheTrazCartasEmOrdemComCores()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var ciclo = await cliente.GetFromJsonAsync<CicloDto>("/v1/ciclos/cycle-raro", TestContext.Current.CancellationToken);

            Assert.NotNull(ciclo);
            Assert.Equal("cycle-raro", ciclo.Slug);
            Assert.Equal("Conjunto Teste", ciclo.SetName);
            Assert.Equal(new[] { "Test Angel", "Test Hybrid", "Test Relic" }, ciclo.Cartas.Select(c => c.Nome.En));
            Assert.Equal(new[] { "W" }, ciclo.Cartas[0].Cores);
            Assert.Equal(new[] { "U", "G" }, ciclo.Cartas[1].Cores);
            Assert.Empty(ciclo.Cartas[2].Cores);
        }

        [Fact]
        public async Task DetalheDeCicloSemSetESemCartas()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var ciclo = await cliente.GetFromJsonAsync<CicloDto>("/v1/ciclos/cycle-sem-raridade", TestContext.Current.CancellationToken);

            Assert.NotNull(ciclo);
            Assert.Null(ciclo.SetCode);
            Assert.Null(ciclo.Rarity);
            Assert.Empty(ciclo.Cartas);
        }

        [Theory]
        [InlineData("/v1/ciclos/cycle-naoexiste")]
        [InlineData("/v1/ciclos/raro")]
        public async Task SlugInexistenteDevolve404(string url)
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync(url, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        }

        private async Task<ListaCiclosResposta> Listar(string url)
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync(url, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

            var corpo = await resposta.Content.ReadFromJsonAsync<ListaCiclosResposta>(TestContext.Current.CancellationToken);
            Assert.NotNull(corpo);
            return corpo;
        }

        public record ListaCiclosResposta(List<CicloResumoDto> Dados, MetaResposta Meta);
        public record MetaResposta(long Total, int Pagina, int PorPagina);
}    }
