using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApp
{
    public class Pokemon
    {
		private string nome;

		public string Nome
		{
			get { return this.nome; }
			set { this.nome = value.ToUpper();}
		}

		private string descricao;

		public string Descricao
		{
			get { return this.descricao; }
			set { this.descricao = value.ToUpper();}
		}

		public Pokemon()
		{
			this.Nome = string.Empty;
			this.Descricao = string.Empty;
		}

		public Pokemon (string nome, string descricao)
		{
			this.Nome = nome;
			this.Descricao = descricao;
		}

		public void ShowDescricao()
		{
			Console.Write(this.Nome);
            Console.WriteLine(": " + this.Descricao);
        }



	}
}
