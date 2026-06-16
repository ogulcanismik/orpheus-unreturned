using UnityEngine;

[CreateAssetMenu(fileName = "EntitySO", menuName = "Scriptable Objects/Entity")]
public class EntitySO : ScriptableObject
{
    public float health;
    public float maxHealth;
    public float attackPower;
    public float moveSpeed;

    void OnEnable()
    {
        health = maxHealth;
    }


}
