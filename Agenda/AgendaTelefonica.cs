using Agenda_UVV;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agenda
{
    internal class AgendaTelefonica
    {
            public Dictionary <string, Contato> Agenda { get; set; }

        //public AgendaTelefonica()
        //{
        //    agenda = new Dictionary<string, string>();
        //}

        //public AgendaTelefonica()
        //{
        //    agenda = [];
        //}
        public AgendaTelefonica() => Agenda = [];

        public void Inserir(string nome, Contato c ) => Agenda.Add(nome, c);

        public Contato Buscar(string nome) => Agenda[nome];

        public int Qtd()
        {
            return Agenda.Count;
        }
    }
}
