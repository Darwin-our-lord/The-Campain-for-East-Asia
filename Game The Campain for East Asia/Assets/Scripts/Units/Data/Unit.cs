using UnityEngine;

public enum SpecialCapabilities
{
    Motorized,
    Engineering,
    Airborne,
    ParaDrop,
    Reconnaissance,
    Armored,
    IndirectFire
}
public enum nationality
{
    //axis---
    Japan, //the main fighter:D
    Thailand, //After a brief clash during Japan's December 1941 invasion, Thailand allied with Japan, declared war on the U.S. and UK, and deployed its Phayap Army into Burma and northern Malaya.
    Germany, //Operated a small submarine force (Monsun Gruppe) out of Japanese-held Penang and Singapore in the Indian Ocean, though it had no major land armies in 


    //allies----
    China, //Fought Japan continuously from 1937 to 1945 via the National Revolutionary Army and Chinese Communist forces
    USA, //Deployed massive ground, naval, and air forces across the Pacific, China, and Burma from December 1941 to 1945.
    UK, //Fought in Hong Kong, Malaya, Singapore, Burma, and the Pacific/Indian Oceans.
    Australia, //Fielded major ground, air, and naval units across Malaya, Singapore, New Guinea, Borneo, and the wider Pacific.
    NewZealand, //Deployed ground, air, and naval units in the Pacific islands alongside Allied forces.
    Canada, //Sent infantry brigades to Hong Kong (1941) and Kiska (1943), plus air and naval detachments.
    India, //Provided the largest volunteer army in history, forming the backbone of Allied ground forces in Burma, Malaya, and Singapore.
    Philippines, //Fielded the Philippine Commonwealth Army and guerrilla forces from 1941 to 1945.
    Netherlands, //Fought with the Royal Netherlands East Indies Army (KNIL), navy, and air force in 1941–1942 and later New Guinea/Borneo operations.
    France, //Fought border battles at Lake Khasan (1938) and Khalkhin Gol (1939), then launched the massive invasion of Manchuria, Korea, and South Sakhalin in August 1945.
    Mongolia, //Fought alongside the USSR at Khalkhin Gol (1939) and deployed an ~80,000-strong army into Inner Mongolia and Manchuria in August 1945.
    Mexico, //Deployed the 201st Fighter Squadron (Aztec Eagles) to fly combat missions in the Philippines and Formosa in 1945.


    //both or independant----

    Italy //After Italy's armistice, Italian garrison units in China clashed with Japanese forces, and the destroyer Carabiniere served with the Allies in 1945.
          //Maintained small naval and concession garrison units in China and the Indian Ocean before switching sides in 1943.

}

[CreateAssetMenu(fileName = "Other Unit", menuName = "Units/OtherUnit", order = 1)]
public class Unit : ScriptableObject
{
    public string unitName;
    [TextArea(2,5)] public string unitDesc;

    [Header("--Unit Stats--")]
    public nationality nationality;
    public SpecialCapabilities[] specialCapabilities;

    [Header("")]

    [Tooltip("A capability point is used for any action that requires effort, eg walking, combat or construction")] 
    public int capabilityPointAllowance;



    [Header("")]

    [Tooltip("The Combat power of a unit before having tried combat")]
    public int UntrainedRating;

    [Tooltip("The Combat power of a unit after being combat hardened")]
    public int ExperiencedRating;

    [Tooltip("(for targeting Air targets) The Combat power of a unit before having tried combat")]
    public int AAUntrainedRating;

    [Tooltip("(for targeting Air targets) The Combat power of a unit after being combat hardened")]
    public int AAExperiencedRating;

    [Tooltip("(for targeting Tank targets) The Combat power of a unit before having tried combat")]
    public int ATUntrainedRating;

    [Tooltip("(for targeting Tank targets) The Combat power of a unit after being combat hardened")]
    public int ATExperiencedRating;

    [Header("--Consumption--")]

    public int waterConsumption;
    public int foodconsumption;
    public int AmmunitionConsumption;

    [Tooltip("put at 0 for no effect")]
    public int fuelConsumption;


    [Header("--For some units only--")]

    [Tooltip("How likely a vehicle is to breakdown during movement, put at 0 for no effect")]
    public int reliabilityRating;






}
