using System.Net;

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
            var resposta = await cliente.GetAsync("/v1/ciclos/cycle-provisorio", TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        }
    }
}