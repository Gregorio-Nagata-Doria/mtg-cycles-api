using System;
using System.Collections.Generic;
using System.Text;

namespace Ciclopedia.Api.Tests.Snapshot
{


    [Collection("Snapshot")]
    public class SnapshotTests
    {
        private readonly SnapshotFixture _fixture;

        public SnapshotTests(SnapshotFixture fixture) => _fixture = fixture;

        [Fact]
        public async Task CiclosSemFiltro()
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync("/v1/ciclos", TestContext.Current.CancellationToken);

            await SnapshotAssert.ConfereAsync(resposta, "ciclos-sem-filtro");

        }

        [Theory]
        [InlineData("ciclos-todos-p01", "/v1/ciclos?perPage=100&page=1")]
        [InlineData("ciclos-todos-p02", "/v1/ciclos?perPage=100&page=2")]
        [InlineData("ciclos-todos-p03", "/v1/ciclos?perPage=100&page=3")]
        [InlineData("ciclos-todos-p04", "/v1/ciclos?perPage=100&page=4")]
        [InlineData("ciclos-todos-p05", "/v1/ciclos?perPage=100&page=5")]
        [InlineData("ciclos-todos-p06", "/v1/ciclos?perPage=100&page=6")]
        [InlineData("ciclos-todos-p07", "/v1/ciclos?perPage=100&page=7")]
        [InlineData("ciclos-todos-p08", "/v1/ciclos?perPage=100&page=8")]
        [InlineData("ciclos-todos-p09", "/v1/ciclos?perPage=100&page=9")]
        [InlineData("ciclos-todos-p10", "/v1/ciclos?perPage=100&page=10")]
        [InlineData("ciclos-raridade-mythic", "/v1/ciclos?rarity=mythic&perPage=100")]
        [InlineData("ciclos-cor-incolor", "/v1/ciclos?color=c&perPage=100")]
        [InlineData("ciclos-estrutura-terras", "/v1/ciclos?structure=terras")]
        [InlineData("ciclos-busca-farois", "/v1/ciclos?q=farois")]
        [InlineData("ciclos-ano-desc", "/v1/ciclos?sort=year-desc&perPage=100")]
        [InlineData("ciclos-set-5dn", "/v1/ciclos?set=5dn")]
        [InlineData("ciclo-1mv-tutor", "/v1/ciclos/cycle-1mv-tutor")]
        [InlineData("ciclo-5dn-mm-attach-equipment", "/v1/ciclos/cycle-5dn-mm-attach-equipment")]
        [InlineData("ciclo-block-zen-monocolor-pw", "/v1/ciclos/cycle-block-zen-monocolor-pw")]
        [InlineData("ciclo-akh-allied-aftermath", "/v1/ciclos/cycle-akh-allied-aftermath")]
        [InlineData("ciclo-lci-god", "/v1/ciclos/cycle-lci-god")]
        [InlineData("ciclo-a25-u-legend", "/v1/ciclos/cycle-a25-u-legend")]
        [InlineData("anos", "/v1/anos")]
        [InlineData("sets", "/v1/sets")]
        public async Task RespostaIgualAoAprovado(string nome, string url)
        {
            var cliente = _fixture.Fabrica.CreateClient();
            var resposta = await cliente.GetAsync(url, TestContext.Current.CancellationToken);
            await SnapshotAssert.ConfereAsync(resposta, nome);
        }
    }

}
