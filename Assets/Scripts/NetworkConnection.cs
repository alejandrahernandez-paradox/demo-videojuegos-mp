using Unity.Netcode;
using UnityEngine;

public class NetworkConnection : MonoBehaviour
{
    public void StartHost()
    {
       NetworkManager.Singleton.StartHost();
    }
    
    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
    }
}
