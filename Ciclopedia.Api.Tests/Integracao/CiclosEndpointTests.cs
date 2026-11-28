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
        public record ListaCiclosResposta(List<CicloResumoDto> Dados, MetaResposta Meta);
        public record MetaResposta(long Total, int Pagina, int PorPagina);
}    }
