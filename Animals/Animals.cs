// Добавили классам Animal и Cow, Lion, Pig атрибут Serializable

using System.Net;
using System.Text.Json.Serialization;

namespace Animals
{
    public class CommentAttribute : Attribute
    {
        public string Comment { get; set; }
        public CommentAttribute() { Comment = ""; }
        public CommentAttribute(string comment) { Comment = comment; }
    }

    public enum eClassificationAnimal { Herbivores, Carnivores, Omnivores }
    public enum eFavoriteFood { Meat, Plants, Everything }



    [Comment("this is an animal"), Serializable]
    public abstract class Animal
    {
        public string Country { get; set; }
        public eClassificationAnimal HideFromOtherAnimals { get; set; }
        public string Name { get; set; }
        public eClassificationAnimal WhatAnimal { get; set; }
        public Animal()
        {
            Country = string.Empty;
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            Name = string.Empty;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }
        public Animal(string name)
        {
            Country = string.Empty;
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            Name = name;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }
        public Animal(string country, string name)
        {
            Country = country;
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            Name = name;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }

        public void Deconstruct(out string country, out eClassificationAnimal hide, out string name, out eClassificationAnimal what)
        {
            country = Country;
            hide = HideFromOtherAnimals;
            name = Name;
            what = WhatAnimal;
        }
        public eClassificationAnimal GetClassificationAnimal()
        {
            return WhatAnimal;
        }
        public abstract eFavoriteFood GetFavouriteFood();
        public abstract void SayHello();
    }



    [Comment("this is a cow"), Serializable]
    public class Cow : Animal
    {
        public Cow() : base()
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Herbivores;
        }
        public Cow(string name) : base(name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Herbivores;
        }
        public Cow(string country, string name) : base(country, name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Herbivores;
        }
        public override eFavoriteFood GetFavouriteFood()
        {
            return eFavoriteFood.Plants;
        }
        public override void SayHello()
        {
            Console.WriteLine("Moo");
        }
    }
    [Comment("this is a lion"), Serializable]
    public class Lion : Animal
    {
        public Lion() : base()
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Carnivores;
        }
        public Lion(string name) : base(name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Carnivores;
        }
        public Lion(string country, string name) : base(country, name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Carnivores;
        }
        public override eFavoriteFood GetFavouriteFood()
        {
            return eFavoriteFood.Meat;
        }
        public override void SayHello()
        {
            Console.WriteLine("Roar!");
        }
    }
    [Comment("this is a pig"), Serializable]
    public class Pig : Animal
    {
        public Pig() : base()
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }
        public Pig(string name) : base(name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }
        public Pig(string country, string name) : base(country, name)
        {
            HideFromOtherAnimals = eClassificationAnimal.Carnivores;
            WhatAnimal = eClassificationAnimal.Omnivores;
        }
        public override eFavoriteFood GetFavouriteFood()
        {
            return eFavoriteFood.Everything;
        }
        public override void SayHello()
        {
            Console.WriteLine("Oink-oink");
        }
    }
}
