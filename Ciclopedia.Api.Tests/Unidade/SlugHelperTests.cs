using System;
using System.Collections.Generic;
using System.Text;
using Ciclopedia.Api.Helpers;

namespace Ciclopedia.Api.Tests.Unidade
{
    public class SlugHelperTests
    {

        [Theory]
        [InlineData("1mv-tutor", "cycle-1mv-tutor")]
        [InlineData("aer-automaton", "cycle-aer-automaton")]
        public void ParaPublico(string slug, string esperado)
        {
            Assert.Equal(esperado, SlugHelper.Publico(slug));
        }

        [Theory]
        [InlineData("cycle-1mv-tutor", "1mv-tutor")]
        [InlineData("cycle-sword-ally-color", "sword-ally-color")]
        [InlineData("cycle-", "")]
        public void ParaInterno(string slug ,string esperado)
        {
            Assert.Equal(esperado, SlugHelper.Interno(slug));
        }

        [Theory]
        [InlineData("1mv-tutor")]
        [InlineData("CYCLE-1mv-tutor")]
        [InlineData("cycle1mv-tutor")]
        public void ParaInternoIsNull(string slug )
        {
            Assert.Null(SlugHelper.Interno(slug));
        }
    }
}
