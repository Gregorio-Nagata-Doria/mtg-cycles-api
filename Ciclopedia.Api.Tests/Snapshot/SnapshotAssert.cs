using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Ciclopedia.Api.Tests.Snapshot
{
    public static class SnapshotAssert
    {
        private static readonly JsonSerializerOptions Formato = new()
        {
            WriteIndented = true,
            NewLine = "\n",
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static async Task ConfereAsync(HttpResponseMessage resposta, string nome, [CallerFilePath] string arquivoDoTeste = "")
        {
            var corpo = await resposta.Content.ReadAsStringAsync();
            var recebido = JsonNode.Parse(corpo)!.ToJsonString(Formato);

            var pasta = Path.Combine(Path.GetDirectoryName(arquivoDoTeste)!, "Aprovados");
            var caminhoAprovado = Path.Combine(pasta, nome + ".aprovado.json");
            var caminhoRecebido = Path.Combine(pasta, nome + ".recebido.json");

            string? aprovado = null;

            if (File.Exists(caminhoAprovado))
            {
                aprovado = (await File.ReadAllTextAsync(caminhoAprovado)).ReplaceLineEndings("\n");

            }
            if(recebido == aprovado)
            {
                File.Delete(caminhoRecebido);
                return;
            }

            Directory.CreateDirectory(pasta);
            await File.WriteAllTextAsync(caminhoRecebido, recebido); 

            if(aprovado is null)
            {
                Assert.Fail($"Snapshot novo. Confira {caminhoRecebido} e renomeie para {nome}.aprovado.json.");


            }

            Assert.Equal(aprovado, recebido);

        }

    }
}
