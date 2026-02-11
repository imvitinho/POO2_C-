using System;
using System.Collections.Generic;
using System.Text;

namespace Agenda_UVV
{
    internal class Contato(string nome, string numero, int idade)
    {
        public string Nome { get; set; } = nome;

        public string Numero { get; set; } = numero;

        public int Idade { get; set; } = idade;

       
    }
}
