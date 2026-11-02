using NerdStore.Core.DomainObjects.Exceptions;
using System.Text.RegularExpressions;

namespace NerdStore.Core.DomainObjects.Assertion;

public class AssertionConcern
{
    public static void ValidarSeIgual(object object1, object object2, string message)
    {
        if (object1.Equals(object2))
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeDiferente(object object1, object object2, string message)
    {
        if (!object1.Equals(object2))
        {
            throw new DomainException(message);
        }
    }
    public static void ValidarSeDiferente(string pattern, string valor, string message)
    {
        var regex = new Regex(pattern);

        if (!regex.IsMatch(valor))
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarTamanho(string valor, int max, string message)
    {
        var length = valor.Trim().Length;

        if (length > max)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarTamanho(string valor, int min, int max, string message)
    {
        var length = valor.Trim().Length;
        if (length < min || length > max)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeVazio(string valor, string message)
    {
        if (string.IsNullOrWhiteSpace(valor) || valor.Trim().Length == 0)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeNulo(object object1, string message)
    {
        if (object1 == null)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarMinimoMaximo(decimal valor, decimal minimo, decimal maximo, string message)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarMinimoMaximo(int valor, int minimo, int maximo, string message)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarMinimoMaximo(float valor, float minimo, float maximo, string message)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarMinimoMaximo(long valor, long minimo, long maximo, string message)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarMinimoMaximo(double valor, double minimo, double maximo, string message)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeMenorQue(long valor, long minimo, string message)
    {
        if (valor < minimo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeMenorQue(double valor, double minimo, string message)
    {
        if (valor < minimo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeMenorQue(decimal valor, decimal minimo, string message)
    {
        if (valor < minimo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeMenorQue(int valor, int minimo, string message)
    {
        if (valor < minimo)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeFalso(bool boolValor, string message)
    {
        if (boolValor)
        {
            throw new DomainException(message);
        }
    }

    public static void ValidarSeVerdadeiro(bool boolValor, string message)
    {
        if (!boolValor)
        {
            throw new DomainException(message);
        }
    }
}
