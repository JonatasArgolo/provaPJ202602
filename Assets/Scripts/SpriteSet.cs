using UnityEngine;


[CreateAssetMenu(fileName = "SpriteSet", menuName = "Zombie/Sprite Set")]
public class SpriteSet : ScriptableObject
{
    [System.Serializable]
    public class Direction
    {
        public Sprite[] frames;
    }

    [System.Serializable]
    public class Clip
    {
        public string name;
        public float fps = 12f;
        public Direction[] directions;
    }

    [Header("Mapeamento de direções (ajuste uma vez por SpriteSet)")]
    [Tooltip("Número da linha (1º número do nome, ex.: Idle_6_0) que mostra o personagem virado para a DIREITA")]
    public int rowFacingRight = 6;
    [Tooltip("Marque se, girando no sentido anti-horário (direita > cima > esquerda), o número da linha AUMENTA")]
    public bool rowsIncreaseCounterClockwise = false;

    [Tooltip("MODO SIMPLES: -1 = usa as várias direções. Um número (ex.: 0) = usa sempre essa linha e só espelha para esquerda/direita")]
    public int fixedRow = -1;

    public Clip[] clips;

    public Clip Get(string clipName)
    {
        if (clips == null) return null;
        foreach (Clip c in clips)
            if (c.name == clipName) return c;
        return null;
    }
}