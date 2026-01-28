using UnityEngine;
using UnityEngine.UI;

public class LifeBar : MonoBehaviour
{
    public Image rellenoBarra;

    private Movement playerController;
    private float vidaMaxima;

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<Movement>();
        vidaMaxima = playerController.vida;
    }

    void Update()
    {
        rellenoBarra.fillAmount = (float)playerController.vida / vidaMaxima;
    }
}
