using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;


public class MyCharacter
{
    public string Name {  get; set; }
    public int Score { get; set; }
    public int StatScore {  get; set; }


    public MyCharacter(string name, int score, int statScore) {  Name = name; Score = score; StatScore = statScore; }



    public static List<MyCharacter> mylistChar = new List<MyCharacter>
    {
        new MyCharacter("PlayerOne", 0, 0),
        new MyCharacter("PlayerTwo", 0, 0)
    };




}
