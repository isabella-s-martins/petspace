using UnityEngine;
using TMPro;
public class TempoGame : MonoBehaviour

{


    [SerializeField] TextMeshProUGUI textoTimer;
    [SerializeField] float tempoRestante;

public string telaOculta ="Painel";



public string filho

    public bool acabou = false;


   void Start(){
    
        Transform filho=transform.Find("telaOculta");
        filho.gameObject.SetActive(false);












    
    Time.timeScale=1;
    acabou=false;
 int minuntos= Mathf.FloorToInt(tempoRestante/60);
         int segundos= Mathf.FloorToInt(tempoRestante%60);
            textoTimer.text= string.Format("{0:00}:{1:00}",minuntos,segundos);







   }




    // Update is called once per frame
    void Update()
    {
     if(tempoRestante>0)   {
       tempoRestante -= Time.deltaTime;

     }
     else{
        tempoRestante=0;
        //Chamando função 
        //GamerOver(); 
        textoTimer.color = Color.red;
        Time.timeScale=0;   
         filho.gameObject.SetActive(true);

     }
       int minuntos= Mathf.FloorToInt(tempoRestante/60);
        int segundos= Mathf.FloorToInt(tempoRestante%60);
           textoTimer.text= string.Format("{0:00}:{1:00}",minuntos,segundos);

    }
}
