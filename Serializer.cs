using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

public class Produto
{
    [XmlElement("Nome")]
    public string Nome { get; set; }
    [XmlElement("Preco")]
    public double Preco { get; set; }
}

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>
        {
            new Produto { Nome = "Pao", Preco = 11.5 },
            new Produto { Nome = "Presunto", Preco = 24 },
            new Produto { Nome = "Mussarela", Preco = 27.9 }
        };
        XmlSerializer serializer = new XmlSerializer(typeof(List<Produto>));
        using (FileStream arquivo = new FileStream("produtos.xml", FileMode.Create))
        {
            serializer.Serialize(arquivo, produtos);
        }
    }
}
