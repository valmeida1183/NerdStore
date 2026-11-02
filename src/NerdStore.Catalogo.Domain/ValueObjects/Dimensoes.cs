using NerdStore.Core.DomainObjects.Assertion;

namespace NerdStore.Catalogo.Domain.ValueObjects;

public class Dimensoes
{
    public decimal Altura { get; private set; }
    public decimal Largura { get; private set; }
    public decimal Profundidade { get; private set; }

    public Dimensoes(decimal altura, decimal largura, decimal profundidade)
    {
        Altura = altura;
        Largura = largura;
        Profundidade = profundidade;

        Validar();
    }

    private void Validar()
    {
        AssertionConcern.ValidarSeMenorQue(Altura, 1, "A altura não pode ser menor que 1");
        AssertionConcern.ValidarSeMenorQue(Largura, 1, "A largura não pode ser menor que 1");
        AssertionConcern.ValidarSeMenorQue(Profundidade, 1, "A profundidade não pode ser menor que 1");
    }

    public string DescricaoFormatada()
    {
        return $"LxAxP: {Altura} x {Largura} x {Profundidade}";
    }

    public override string ToString()
    {
        return DescricaoFormatada();
    }
}
