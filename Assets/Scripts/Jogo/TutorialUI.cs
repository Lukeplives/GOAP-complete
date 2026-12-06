using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private GameObject painelTutorial;
    [SerializeField] private GameObject painelJogo;

    public void IniciarJogo()
    {
        painelTutorial.SetActive(false);
        painelJogo.SetActive(true);
    }
}