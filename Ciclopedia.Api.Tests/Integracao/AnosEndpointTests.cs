using System.Net.Http.Json;

namespace Ciclopedia.Api.Tests.Integracao
{
    [Collection("Banco")]
    public class AnosEndpointTests
    {
        private readonly BancoTesteFixture _fixture;

        public AnosEndpointTests(BancoTesteFixture fixture) => _fixture = fixture;

        [Fact]
        public async Task ListaAnosDistintosDoMaisNovoAoMaisAntigoSemNulo()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var anos = await cliente.GetFromJsonAsync<int[]>("/v1/anos", TestContext.Current.CancellationToken);

            Assert.Equal(new[] { 2021, 2020 }, anos);
        }
    }
}
