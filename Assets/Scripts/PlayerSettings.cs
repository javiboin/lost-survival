using UnityEngine;

public class PlayerSettings : MonoBehaviour
{
    [SerializeField] private Color _playerColor = Color.blue;
    private MeshRenderer _meshRenderer;

    void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _meshRenderer.material.color = _playerColor;
    }

}
