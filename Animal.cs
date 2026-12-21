using ConsoleApp1;
using System;

public class Animal : WhatAnimalCanDo
{
    public string Name { get; set; }

    public bool Sex { get; set; } // true = male, false = female

    public int Age { get; set; }

    public float Weight { get; set; }

    public string Color { get; set; }

    public Animal(string name, bool sex, int age, float weight, string color)
    {
        Name = name;
        Sex = sex;
        Age = age;
        Weight = weight;
        Color = color;
    }

    public void Breathe()
    {
        Console.WriteLine("This animal is breathe");
    }

    public void Eat(string food)
    {
        Console.WriteLine("This animal is eating " + food);
    }

    public override void MakeSound()
    {
        Console.WriteLine("me make sound");
    }
}

public interface IDamageable
{
    void Hited(int damage);
}

public abstract class Enemy
{

}
