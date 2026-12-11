using UnityEngine;
using System.Threading;

public class helloWorld : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("Se viene el Terror!");
        System.Threading.Thread.Sleep(1000);
        Debug.Log("Se viene el Survival!");
    }
}
