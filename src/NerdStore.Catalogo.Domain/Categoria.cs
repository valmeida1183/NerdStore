using NerdStore.Core.DomainObjects;
using NerdStore.Core.DomainObjects.Assertion;

namespace NerdStore.Catalogo.Domain;

public class Categoria : Entity
{
    public string Nome { get; private set; }
    public int Codigo { get; private set; }

    public ICollection<Produto> Produtos { get; set; }

    protected Categoria() 
    { }

    public Categoria(string nome, int codigo)
    {
        Nome = nome;
        Codigo = codigo;

        Validar();
    }

    public override string ToString()
    {
        return $"{Nome} - {Codigo}";
    }

    public void Validar()
    {
        AssertionConcern.ValidarSeVazio(Nome, "O campo Nome da categoria não pode estar vazio");
        AssertionConcern.ValidarSeIgual(Codigo, 0, "O campo Código da categoria não pode ser igual a 0");
    }
}
