using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio2.Models
{
    public abstract class Pet
    {
        public string Nome { get; set; }
        public decimal Envergadura { get; set; }

        public Pet(string name)
        {
            Nome = name;
        }

        public abstract void ApresentarPet();
    }
}