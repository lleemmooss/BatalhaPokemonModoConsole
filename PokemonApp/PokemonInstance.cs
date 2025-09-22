using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApp
{
    public class PokemonInstance : Pokemon
    {
        public int PokemonCO { get; set; }
        public int Poder {  get; set; }

        public PokemonInstance() : base()
        { 
            this.Poder = 0;
        }

        public PokemonInstance(string nome, string descricao, int poder) : base(nome, descricao)
        {
            this.Nome = nome;
            this.Descricao = descricao;
            this.Poder = poder;
        }

        public void ShowInstanceDescricao()
        {
            Console.WriteLine("Nome do Pokemon: " + this.Nome);
            Console.WriteLine("Descrição do Pokemon: " + this.Descricao);
            Console.WriteLine("Poder do Pokemon: " + this.Poder);

        }
    }
}
