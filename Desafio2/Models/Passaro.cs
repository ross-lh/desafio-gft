using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Desafio2.Models;

namespace Desafio2.Models
{
    public class Passaro : Pet
    {
        public string Nome { get; set; }
        public decimal Envergadura { get; set; }

        public Passaro(string nome) : base(nome)
        {
        }
        public Passaro(string nome) : base(nome)
        {
            Envergadura = envergadura;
        }

        public override void ApresentarPet(string Nome)
        {
            Console.WriteLine($"{nome}, Envergadura: {Envergadura:F1} m");
        }
    }
}