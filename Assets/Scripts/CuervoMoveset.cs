using UnityEngine;

public class CuervoMoveset : MonoBehaviour
{
    public Animator ani;
    public int combo;
    public bool atacando;
    public AudioSource audio_s;
    public AudioClip[] sonido;

    void Start()
    {
        ani = GetComponent<Animator>();
        audio_s = GetComponent<AudioSource>();
    }

    public void Start_Combo()
    {
        atacando = false;
        if (combo < 3)
        {
            combo++;
        }
    }

    public void Finish_Ani()
    {
        atacando = false;
        combo = 0;
    }

    public void Combos()
    {
        if (Input.GetKeyDown(KeyCode.C) && !atacando)
        {
            atacando = true;
            ani.SetTrigger("" + combo);
            audio_s.clip = sonido[combo];
            audio_s.Play();
        }
    }

    void Update()
    {
        Combos();
    }
}
