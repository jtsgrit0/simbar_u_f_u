using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDrink", menuName = "Bar/Drink")]
public class DrinkData : ScriptableObject
{
    public string drinkId;
    public string displayName;
    public string description;
    public float price;
    public Sprite icon;
    public AudioClip pourSound;
    public AudioClip serveSound;
    public bool isAlcoholic;
}
