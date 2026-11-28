using System.Net.Http.Json;
using Ciclopedia.Api.Dtos;

namespace Ciclopedia.Api.Tests.Integracao
{
    [Collection("Banco")]
    public class SetsEndpointTests
    {
        private readonly BancoTesteFixture _fixture;

        public SetsEndpointTests(BancoTesteFixture fixture) => _fixture = fixture;

        [Fact]
        public async Task ListaSetsEmOrdemDeNome()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var sets = await cliente.GetFromJsonAsync<SetDto[]>("/v1/sets", TestContext.Current.CancellationToken);

            Assert.Equal(new[]
            {
                new SetDto("tst", "Conjunto Teste"),
                new SetDto("out", "Outro Conjunto"),
            }, sets);
        }
    }
}
