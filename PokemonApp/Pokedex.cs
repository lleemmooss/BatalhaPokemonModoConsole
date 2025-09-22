using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApp
{
    public class Pokedex
    {
		private List<PokemonInstance> pokemons;

		public List<PokemonInstance> Pokemons
		{
			get { return pokemons; }
			
		}

        public Pokedex()
        {
            this.InicializaLista();
        }
		
        private void InicializaLista()
		{ 
			Random random = new Random();
            this.pokemons = new List<PokemonInstance>();
			PokemonInstance p = new PokemonInstance("Pikachu", "Pokemon animal que solta raios", random.Next(100));
			this.pokemons.Add(p);
			p = new PokemonInstance("Bulbassauro", "Pokemon planta venenoso", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Charmander", "Pokemon com poder de fogo", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Charizard", "Pokemon voador com poder de fogo", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Kakuna", "Pokemon inseto venenoso", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Zubat", "Pokemon voador venenoso", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Tentacruel", "Pokemon aquático venenoso", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Golem", "Pokemon pedra terrestre", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Shelder", "Pokemon aquático", random.Next(100));
            this.pokemons.Add(p);
            p = new PokemonInstance("Hypno", "Pokemon psíquico", random.Next(100));
        }

        public void ListPokemons()
        {
            for (int i = 0; i < this.Pokemons.Count; i++)
            {
                Console.WriteLine("Pokemon Code: " + i.ToString());
                this.Pokemons[i].ShowDescricao();                
            }
        
        }



    }
}
