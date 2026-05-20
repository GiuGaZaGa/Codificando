using UnityEngine;

public class NPCs : MonoBehaviour
{
    public string nome;
    public bool sono;
    
    void Start()
    {
        NPCs mordomo = new NPCs();
        mordomo.nome = "Jordão";
        mordomo.sono = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
