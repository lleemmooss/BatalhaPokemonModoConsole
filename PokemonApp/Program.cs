using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 100;
            int meuPokemon = 0;
            int pokemonAdversario = 0;
            string imgPath = Path.GetFullPath(
                             Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\img"));

            string fileImagePlayer = "";
            string fileImagePC = "";
            Pokedex pokedex = new Pokedex();
            while (op != 0)
            {
                Console.Clear();
                op = Menu();                
                switch (op)
                {
                    case 1:
                        pokedex.ListPokemons();
                        Console.ReadKey();
                        break;
                    case 2:
                        pokedex.ListPokemons();
                        Console.WriteLine();
                        Console.WriteLine("Escolha o seu Pokemon! ");
                        meuPokemon = EscolherPokemon();
                        pokemonAdversario = PokemonAdversario(pokedex);
                        PokemonInstance player = pokedex.Pokemons[meuPokemon];
                        PokemonInstance pc = pokedex.Pokemons[pokemonAdversario];
                        fileImagePlayer = Path.Combine(imgPath, meuPokemon + ".png");
                        fileImagePC = Path.Combine(imgPath, pokemonAdversario + ".png");
                        Console.WriteLine("Seu pokemon: " + player.Nome + " PODER: " + player.Poder);
                        ExibirImagem(fileImagePlayer, 35, 25);
                        Console.ReadKey();
                        Console.WriteLine("Pokemon do PC: " + pc.Nome + " PODER: " + pc.Poder);
                        ExibirImagem(fileImagePC, 35, 25);
                        if (PokemonFight(player, pc))
                            Console.WriteLine("Parabéns, você ganhou!!!");
                        else
                            Console.WriteLine("Ixi, você perdeu");
                        Console.ReadKey();
                        break;
                }
                
                Console.Clear();
            }                       
        }

        static Bitmap ResizeImage(Bitmap image, int width, int height)
        {
            // Cria um novo Bitmap com a largura e altura desejadas
            Bitmap resizedImage = new Bitmap(width, height);

            // Desenha a imagem original no novo Bitmap usando as dimensões desejadas
            using (Graphics graphics = Graphics.FromImage(resizedImage))
            {
                graphics.DrawImage(image, 0, 0, width, height);
            }

            return resizedImage;
        }

        static string ConvertToAscii(Bitmap image)
        {
            // Caracteres ASCII usados para representar a imagem
            char[] asciiChars = { ' ', '.', ':', '-', '=', '+', '*', '#', '%', '@' };

            StringBuilder asciiArt = new StringBuilder();

            // Percorre os pixels da imagem e converte cada um em um caractere ASCII correspondente
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixelColor = image.GetPixel(x, y);
                    int grayScale = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;
                    int asciiIndex = grayScale * (asciiChars.Length - 1) / 255;
                    char asciiChar = asciiChars[asciiIndex];
                    asciiArt.Append(asciiChar);
                }
                asciiArt.Append(Environment.NewLine);
            }

            return asciiArt.ToString();
        }

        static void ExibirImagem(string imagePath, int width, int height)
        {
            try
            {
                // Caminho para a imagem que deseja exibir

                // Carrega a imagem
                Bitmap image = new Bitmap(imagePath);

            

                // Redimensiona a imagem para a largura e altura desejadas
                int consoleWidth = width;
                int consoleHeight = height;
                Bitmap resizedImage = ResizeImage(image, consoleWidth, consoleHeight);

                // Converte a imagem em texto ASCII
                string asciiArt = ConvertToAscii(resizedImage);

                // Exibe o texto ASCII no console
                Console.WriteLine(asciiArt);
            }
            catch (Exception e) 
            {
                Console.WriteLine($"Erro ao carregar imagem {imagePath}: {e.Message}");
            }
            


        }
        static int Menu()
        {
            Console.WriteLine("Pokemon ------ Pokemon Fight");
            Console.WriteLine("0 - Sair do jogo");
            Console.WriteLine("1 - Listar todos os pokemons da Pokedex");
            Console.WriteLine("2 - Lutar");
            Console.Write("O que vamos fazer ? ");
            int op = Convert.ToInt32(Console.ReadLine());
            return op;
        
        }

        static int EscolherPokemon()
        {
            return Convert.ToInt32(Console.ReadLine());        
        }

        static int PokemonAdversario(Pokedex pokedex)
        { 
            Random rand = new Random();
            return rand.Next(0, pokedex.Pokemons.Count);
        }

        static bool PokemonFight(PokemonInstance player, PokemonInstance pc)
        { 
            return player.Poder >= pc.Poder;
        }
    }
}
