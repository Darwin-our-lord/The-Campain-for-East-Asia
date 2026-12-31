using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Other BattleGroup", menuName = "BattleGroups/OtherBattleGroup", order = 1)]
public class Battlegroup : ScriptableObject
{

    public string battlegroupName;
    [TextArea(2, 5)] public string battlegroupDesc;
    public Sprite battlegroupSprite;

    [SerializeField] public Dictionary<Unit, int> units = new Dictionary<Unit, int>();

    [Header("")]

    [Tooltip("The cohesionLevel measures how intact and combat ready the unit is")]
    public int cohesionLevel;

    [Tooltip("The morale of the unit affects its performance in combat")]
    public int Morale;


    int experience; //how much combat has the unit tried

    int Scale;

    [Tooltip("(set by code), The scale of a unit messured in men count")]
    public int _scale => Scale;

    int strengthPoints;

    [Tooltip("(set by code) The shooting strength of all guns in the unit together")]
    public int _strengthPoints => strengthPoints;
    int AAstrengthPoints;

    [Tooltip("(set by code), (for targeting air) The shooting strength of all guns in the unit together")]
    public int _AAstrengthPoints => AAstrengthPoints;
    int ATstrengthPoints;

    [Tooltip("(set by code), (for targeting armored units) The shooting strength of all guns in the unit together")]
    public int _ATstrengthPoints => ATstrengthPoints;

    [Header("--BattleGroup transport--")]
    public int ammo;
    public int food;
    public int water;
    public int medicalGear;

    [Header("")]
    public int fuel;



}
