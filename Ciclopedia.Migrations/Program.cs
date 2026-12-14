using Ciclopedia.Migrations;


var cs = Environment.GetEnvironmentVariable("ConnectionStrings__Ciclopedia");

if (cs == null)
{
    throw new InvalidOperationException("Variável de ambiente 'ConnectionStrings__Ciclopedia' não encontrada.");
}

var motor = Migrador.CriarMotor(cs);

var resultado = args.Contains("--marcar") ? motor.MarkAsExecuted() : motor.PerformUpgrade();
return resultado.Successful ? 0 : 1;